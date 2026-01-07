using System;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.LastActions;

using TexasCourtFiling.Domain.eFileTexas.Messages;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class UpdateEFilingStatusAsync : RequestHandler<UpdateEFilingStatusAsync.Request, Notification<ResultType>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);
		private static readonly ILog eFileActivityLogger = LogManager.GetLogger(ChatEFileActivityAppender.ConfigLabel);

		private readonly IMediator _mediator;
		private readonly IUnitOfWork _unitOfWork;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public UpdateEFilingStatusAsync(
			IMediator mediator,
			IUnitOfWork unitOfWork,
			IRavenDbMessageRepository ravenDbMessageRepository)
		{
			_mediator = mediator;
			_unitOfWork = unitOfWork;
			_ravenDbMessageRepository = ravenDbMessageRepository;
        }

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.UpdateEFilingStatusAsync;
            public FileCaseResponse FileCaseResponse { get; }
			public int CaseFilingId { get; }
			public string SubmitterLoginName { get; }

			public Request(FileCaseResponse fileCaseResponse, int caseFilingId, string submitterLoginName)
			{
				FileCaseResponse = fileCaseResponse;
				CaseFilingId = caseFilingId;
				SubmitterLoginName = submitterLoginName;
			}
		}

		protected override Notification<ResultType> Handle(Request request)
		{
			return Update(request.FileCaseResponse, request.CaseFilingId, request.SubmitterLoginName);
		}

		private Notification<ResultType> Update(FileCaseResponse filingResult, int caseFilingId, string submitterLogin)
		{
			var dbEnvelope = _mediator.GetEFileTexasCaseFilingEnvelope(caseFilingId);
			var dateSent = filingResult.DocumentReceivedDate;
			dbEnvelope.DateSent = dateSent.ToLocalTime();
			dbEnvelope.FilingGuid = filingResult.FilingGuid;
			dbEnvelope.FilingEnvelopeId = filingResult.FilingEnvelopeId;
			dbEnvelope.ErrorMessage = null;

			var @case = dbEnvelope.Case;
			try // this try catch is for message content causing null reference exception, not for Notify()
            {
                var onlyFiling = dbEnvelope.EFileTexasDocumentFilings.Count == 1 ? dbEnvelope.EFileTexasDocumentFilings.Single() : null;
                if (!(onlyFiling is null) && string.IsNullOrEmpty(onlyFiling.FilingGuid) && !string.IsNullOrEmpty(filingResult.FilingGuid))
                {
                    onlyFiling.FilingGuid = filingResult.FilingGuid;
                }
				foreach (var filing in dbEnvelope.EFileTexasDocumentFilings)
				{
					filing.Status = EFileTexasFilingStatus.Submitted;
// ReSharper disable once PossibleNullReferenceException
					eFileActivityLogger.Info(dbEnvelope.Submitter.LoginName + " submitted envelope "+filingResult.FilingEnvelopeId+" with " + filing.LeadDocument.LegalDocument.Name + " for " + @case.GetCaseNumber() 
                                             // ReSharper disable once PossibleNullReferenceException
                                             + " in " + @case.FilingCounty.Name);
				}
			}
// ReSharper disable once EmptyGeneralCatchClause
			catch (Exception exception)
			{
				eFileActivityLogger.Info("Recovered from a null field while updating efiling status - fix this ", exception);
			}

			// if (@case.CaseTrackingId.IsNullOrEmpty(true))
			{
				var filing = GetCaseFiling(dbEnvelope);
				if (filing.Item2.IsValid && !(filing.Item1?.Case?.CaseTrackingGuid is null))
				{
					@case.CaseTrackingId = filing.Item1.Case.CaseTrackingGuid;
				}
			}

			_ravenDbMessageRepository.Save(new LinkSigningAttorneyToOurClientsInEFileTexasAsync.Request(@case.Id), submitterLogin);

			_mediator.SaveToSqlServer(dbEnvelope);

			try
			{
				_unitOfWork.Commit();
			}
			catch (Exception exception)
			{
				// in case DB is in bad state
				var message = "Caught exception saving eFiling status update for case " + @case.GetCaseNumber() + " - " + exception.Message;
				efileErrorsLogger.Error(message, exception);
				return new Notification<ResultType>(Notification.WarningFor(message)) { Item = ResultType.DelayProcessing };
			}
			return new Notification<ResultType>{Item = ResultType.Processed};
		}

		[NotNull]
		private Tuple<FilingDetailResponse, Notification> GetCaseFiling([NotNull] EFileTexasCaseFilingEnvelope dbEnvelope)
        {

            var result = _mediator.Send(new TryGetEfilingDetail.Request(dbEnvelope.FilingGuid, dbEnvelope.Case)).Result;
            return new Tuple<FilingDetailResponse, Notification>(result, Notification.Empty);
		}

    }
}