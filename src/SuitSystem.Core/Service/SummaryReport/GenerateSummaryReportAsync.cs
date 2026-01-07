using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using NHibernate.Exceptions;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.SummaryReport
{

	[UsedImplicitly]
	public sealed class GenerateSummaryReportAsync : RequestHandler<GenerateSummaryReportAsync.Request, Notification<ResultType>>
    {
        private static readonly ILog messageProcessorLogger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);

		private readonly IRavenDbMessageRepository _messageRepository;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GenerateSummaryReportAsync(
			IUnitOfWork unitOfWork,
			IRavenDbMessageRepository messageRepository,
			IMediator mediator)
		{
			_messageRepository = messageRepository;
			_mediator = mediator;
			_unitOfWork = unitOfWork;
		}

		private Notification EnqueueMessages()
		{
			var jurisdictionsToMail = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().Where(x => x.SummaryReportRecipients.Any()).ToArray();
			var emailSettings = _mediator.Send(new LoadEmailSettings.Request()).Result;
			if (!emailSettings.Item2.IsValid)
			{
				return emailSettings.Item2;
			}

			var currentDateTime = _mediator.CurrentDateTime();
			var endOfPrevMonth = new DateTime(currentDateTime.Year, currentDateTime.Month, 1).AddMinutes(-1);

			var message = new Request
			              {
				              EventDateFrom = new DateTime(currentDateTime.Month == 1 ? currentDateTime.Year - 1 : currentDateTime.Year, 1, 1), 
							  EventDateTo = endOfPrevMonth
			              };
			var minutesToDelayToPreventEmailRateLimiting = 0;
			var random = new Random();
			foreach (var jurisdiction in jurisdictionsToMail)
			{
				if (!WeShouldSendIt(jurisdiction, currentDateTime))
				{
					// we send on the 1st of the following month, 1st quarter would be sent Apr 1st
					continue;
				}
				var recipients = jurisdiction.SummaryReportRecipients.Where(x => x.Active).Select(x => x.Email).Where(x => !string.IsNullOrEmpty(x)).ToArray();
				if (!recipients.Any())
				{
					continue;
				}
				message.JurisdictionIds = new[] { jurisdiction.Id };
				message.Recipients = recipients;
                message.EmailSubject = "Summary Report " + jurisdiction.ContractSortName + " " + currentDateTime.ToString("MM-dd-yyyy");
				var fileName = _mediator.Send(new GetValidFileName.Request("Summary Report " + jurisdiction.ContractSortName + " " + currentDateTime.ToString("MM-dd-yyyy.HHmmss"), "docx", appendDateTime:false)).Result;
				var tempFilePath = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, fileName);
				message.OutputFileName = tempFilePath;

                _messageRepository.Save(message,
					"system",
					currentDateTime.AddMinutes(minutesToDelayToPreventEmailRateLimiting));
				minutesToDelayToPreventEmailRateLimiting += random.Next(1, 3);
			}
			return Notification.Empty;
		}

		private static bool WeShouldSendIt(Jurisdiction jurisdiction, DateTime currentDateTime)
		{
			if (jurisdiction.Inactive)
			{
				return false;
			}
			if (!jurisdiction.SendSummaryReportQuarterly)
			{
				// always send the monthly ones
				return true;
			}
			return currentDateTime.Month % 3 == 1;
		}

		private Notification Execute(Request request)
		{
			var jurisdictions = _mediator.GetAllJurisdictions().ToDictionary(x=>x.Id, x=>x.GetContractSortNameWithOfflineStatus());
			if (request.Recipients is null || request.Recipients.Length == 0)
			{
				messageProcessorLogger.Info("Generating summary report for: "+string.Join(", ", request.JurisdictionIds.Select(x=>jurisdictions[x])));
			}

			var statisticRequest = new StatisticRequest
			{
				StatisticReportGranularityType = StatisticReportGranularityType.JurisdictionStatistics,
				StatisticReportSystemType = StatisticReportSystemType.Suit,
				BankruptcyDocumentTypes = Array.Empty<DocumentType>(),
				BankruptcyStatusDescriptions = new List<string>(),
				EventDateFrom = request.EventDateFrom,
				EventDateTo = request.EventDateTo,
				IncludeDetails = false,
				IncludeHistory = false,
				StatisticReportTypeGranularity = StatisticReportTypeGranularity.SpecificReportTypes,
				StatisticReportTypes = new[] { StatisticReportType.SuitStatus, StatisticReportType.SuitSales, StatisticReportType.SuitResales },
				SuitStatusTypes = new[] { SuitCaseEventType.SuitFiled, SuitCaseEventType.JudgmentTaken }
			};
			_mediator.Send(new GenerateSummaryReport.Request(statisticRequest, request.JurisdictionIds, request.OutputFileName)).Wait();
			if (request.Recipients?.Any() == true)
			{
				// ReSharper disable once AssignNullToNotNullAttribute
				_mediator.Send(new SendEmail.Request(request.Recipients, request.EmailSubject, "see attached." + Environment.NewLine, NotificationSeverity.Info, null, request.OutputFileName)).Wait();
			}
			return Notification.Empty;
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            try
            {
                var result = request.Automatic ? EnqueueMessages() : Execute(request);
                _unitOfWork.Rollback();
                return new Notification<ResultType>(result)
                {
                    Item = ResultType.Processed
                };
            }
            catch (SmtpException exception)
            {
                _unitOfWork.Reinitialize();
                return new Notification<ResultType>(Notification.ErrorFor(exception.Message))
                {
                    Item = ResultType.DelayProcessing
                };
            }
            catch (GenericADOException exception)
            {
                _unitOfWork.Reinitialize();
                return new Notification<ResultType>(Notification.ErrorFor(exception.Message))
                {
                    Item = ResultType.ProcessAgain
                };
            }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.GenerateSummaryReportAsync;
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public bool Automatic { get; set; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public DateTime? EventDateFrom { get; set; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public DateTime? EventDateTo { get; set; }
            public IReadOnlyCollection<int> JurisdictionIds { get; set; }
            public string[] Recipients { get; set; }
            public string OutputFileName { get; set; }
            public string EmailSubject { get; set; }
        }
    }
}