using System;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.eFileTexas.Model;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class QueueRequestToSubmitEFileTexasFiling : RequestHandler<QueueRequestToSubmitEFileTexasFiling.Request, Notification>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        private readonly IRavenDbMessageRepository _messageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public QueueRequestToSubmitEFileTexasFiling(
            IRavenDbMessageRepository messageRepository,
            IMediator mediator)
        {
            _messageRepository = messageRepository;
            _mediator = mediator;
        }

        private Notification File(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope, string baseDirectoryKey)
        {
            Tuple<EFileTexasCase, Notification> message;
            try
            {
                var @case = eFileTexasCaseFilingEnvelope.Case;
                var filingCourt = _mediator.Send(new GetEFileTexasFilingCourt.Request(@case)).Result;
                if (filingCourt.Item2.HasErrors || filingCourt.Item1 is null)
                {
                    if (!@case.IsSubsequentFiling && !(@case.FilingCourt is null))
                    {
                        return filingCourt.Item2;
                    }
                    // filing into an existing case that we didn't create
                    // ReSharper disable once PossibleNullReferenceException
                    // ReSharper disable once AssignNullToNotNullAttribute
                    filingCourt = new Tuple<EFileTexasConfiguration, Notification>(new EFileTexasConfiguration{Code = @case.FilingCourt.EFileTexasCourt(@case.FilingCounty)?.Code },null);
                }

                var caseCategoryCode = _mediator.Send(new GetEFileTexasCaseCategoryCode.Request(@case)).Result;
                var caseTypeCode = _mediator.Send(new GetEFileTexasCaseTypeCode.Request(@case)).Result;

                message = _mediator.Send(new ConvertCaseToCivilCaseFiling.Request(eFileTexasCaseFilingEnvelope, filingCourt.Item1.Code, caseCategoryCode.Item1, caseTypeCode.Item1, baseDirectoryKey)).Result;
                if (!message.Item2.IsValid)
                {
                    return message.Item2;
                }

                var submitter = _mediator.CurrentUser();
                foreach (var filing in eFileTexasCaseFilingEnvelope.EFileTexasDocumentFilings)
                {
                    filing.Reason = null;
                    filing.ReviewComments = null;
                    filing.Status = EFileTexasFilingStatus.Submitting;
                    filing.DateCompleted = null;
                }

                eFileTexasCaseFilingEnvelope.DateSent = null;
                eFileTexasCaseFilingEnvelope.DocumentFiledDate = null;
                eFileTexasCaseFilingEnvelope.FilingGuid = null;
                eFileTexasCaseFilingEnvelope.DocketId = null;
                eFileTexasCaseFilingEnvelope.Submitter = submitter;
                eFileTexasCaseFilingEnvelope.DateQueued = _mediator.CurrentDateTime();

                message.Item1.SubmittedBy = eFileTexasCaseFilingEnvelope.Submitter.Id;
// ReSharper disable once PossibleInvalidOperationException
                message.Item1.DateQueued = eFileTexasCaseFilingEnvelope.DateQueued.Value;
                message.Item1.CaseFilingId = eFileTexasCaseFilingEnvelope.Id;
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error(exception.Message, exception);
                var error = "Unable to queue the filing due to an error building the civil case filing request: " + exception.Message;
                eFileTexasCaseFilingEnvelope.ErrorMessage = error;
                return Notification.ErrorFor(error);
            }

            // -------- enqueue the message

            var messageDirectory = PathUtility.SuitMessages;
// ReSharper disable once AssignNullToNotNullAttribute
            _mediator.Send(new CreateDirectory.Request(messageDirectory)).Wait();

            var secondsToWait = int.Parse(_mediator.GetApplicationConfigurationSetting(Core.Constants.Messages.EFilingDelayInSeconds));
            try
            {
                var request = new SubmitEFileTexasCaseFilingAsync.Request(message.Item1, eFileTexasCaseFilingEnvelope.Submitter.LoginName);
                var currentDateTime = _mediator.CurrentDateTime();
                var runAfter = GetRunAfter(currentDateTime, secondsToWait);
                var (messagePath, _) = _messageRepository.Save(request, eFileTexasCaseFilingEnvelope.Submitter.LoginName, runAfter);
                eFileTexasCaseFilingEnvelope.MessageId = messagePath;
                _mediator.SaveToSqlServer(eFileTexasCaseFilingEnvelope);
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error(exception.Message, exception);
                var error = "Unable to queue the filing due to an error creating the request file: " + exception.Message;
                eFileTexasCaseFilingEnvelope.ErrorMessage = error;
                try
                {
                    _mediator.SaveToSqlServer(eFileTexasCaseFilingEnvelope);
                }
// ReSharper disable once EmptyGeneralCatchClause
                catch
                {
                }

                return Notification.ErrorFor(error);
            }

            try
            {
                var request = new VerifyThatEndpointServerShareIsReachableAsync.Request();
                var currentDateTime = _mediator.CurrentDateTime();
                var runAfter = GetRunAfter(currentDateTime, secondsToWait);
                _messageRepository.Save(request, eFileTexasCaseFilingEnvelope.Submitter.LoginName, runAfter);
            }
            catch (Exception exception)
            {
                var error = "Unable to queue " + nameof(VerifyThatEndpointServerShareIsReachableAsync) + " due to an error creating the request file: " + exception.Message;
                aeridyAndDevLogger.Error(error, exception);
            }

            return Notification.Empty;
        }

        public static DateTime GetRunAfter(DateTime currentDateTime, int efilingDelayInSeconds)
        {
            // default case (6am - 11:30pm) is to add a short delay to try to prevent NHibernate race condition
            var runAfter = currentDateTime.AddSeconds(efilingDelayInSeconds);
            var currentTime = currentDateTime.TimeOfDay;
            if (currentTime.TotalHours < 6)
            {
                runAfter = currentDateTime.Date.AddHours(6); // if before 6am, wait until 6am
            }

            if (currentTime.TotalHours >= 23.5d)
            {
                runAfter = currentDateTime.Date.AddDays(1).AddHours(6); // if 11:30pm or later, wait until next day at 6am
            }

            return runAfter.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }

        protected override Notification Handle(Request request)
        {
            return File(request.Envelope, request.BaseDirectoryKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(EFileTexasCaseFilingEnvelope envelope, string baseDirectoryKey)
            {
                Envelope = envelope;
                BaseDirectoryKey = baseDirectoryKey;
            }

            public EFileTexasCaseFilingEnvelope Envelope { get; }
            public string BaseDirectoryKey { get; }
        }
    }
}