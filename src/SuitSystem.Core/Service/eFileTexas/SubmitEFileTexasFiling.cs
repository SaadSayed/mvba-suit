using System;
using System.IO;
using System.Linq;
using System.Threading;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.eFileTexas.Model;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities.Json;

using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class SubmitEFileTexasFiling : RequestHandler<SubmitEFileTexasFiling.Request, bool>
    {
        public const string FilerIdentification = "http://mvbalaw.com";

        private readonly IEFMClient _efmClient;
        private readonly IUsLegalProClient _usLegalProClient;
        private readonly FilingMessageBuilder _filingMessageBuilder;
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public SubmitEFileTexasFiling(
            IRepository repository,
            IMediator mediator,
            ICourtCodeService courtCodeService,
            IEFMClient efmClient,
            IRavenDbMessageRepository ravenDbMessageRepository,
            IUsLegalProClient usLegalProClient)
        {
            _repository = repository;
            _mediator = mediator;
            _filingMessageBuilder = new FilingMessageBuilder(new CoreFilingMessageTypeBuilder(courtCodeService));
            _efmClient = efmClient;
            _ravenDbMessageRepository = ravenDbMessageRepository;
            _usLegalProClient = usLegalProClient;
        }

        private bool Submit(EFileTexasCase messageCaseInfo, string createdBy)
        {
            var numEnvelopesWithIdInSqlServer = _repository.ExecuteScalar(new CountNumEnvelopesWithIdScalarQuery(messageCaseInfo.CaseFilingId));
            if (numEnvelopesWithIdInSqlServer == 0)
            {
                return true; // user deleted the envelope that was queued
            }

            var dbEnvelope = _mediator.GetEFileTexasCaseFilingEnvelope(messageCaseInfo.CaseFilingId);

            if (!IsProgrammerBoxPointedToProd())
            {
                if (AlreadyHasFilingEnvelopeId(dbEnvelope))
                {
                    return true;
                }

                if (!FilingHas_Queued_Status(dbEnvelope, createdBy))
                {
                    return true;
                }
            }

            try
            {
                SubmitFiling(messageCaseInfo, dbEnvelope);
            }
            catch (Exception ex)
            {
                dbEnvelope.ErrorMessage = ex.Message;
// ReSharper disable once InconsistentNaming
                var successOn2ndTry = false;
                if (ex.Message.Contains("due to an internal error"))
                {
                    // try a 2nd time
                    try
                    {
                        efileErrorsLogger.Warn("caught exception submitting case " + dbEnvelope.Case.GetCaseNumber() + " trying again...");
                        SubmitFiling(messageCaseInfo, dbEnvelope);
                        successOn2ndTry = true;
                    }
                    // ReSharper disable once EmptyGeneralCatchClause
                    catch
                    {
                    }
                }

                if (!successOn2ndTry)
                {
                    try
                    {
                        _mediator.SaveToSqlServer(dbEnvelope);
                    }
                    catch (Exception dbException)
                    {
                        // in case DB is in bad state
                        var message = "Caught exception saving error related to creating the filing request for case " + dbEnvelope.Case.GetCaseNumber() + " - " + dbException.Message;
                        efileErrorsLogger.Error(message);
                        // continue so we can report the original problem
                    }

                    try // this try catch is for message content causing null reference exception, not for Notify()
                    {
                        // ReSharper disable once PossibleNullReferenceException
                        var message = "caught exception submitting eFiling for case " + dbEnvelope.Case.GetCaseNumber() + " in " + dbEnvelope.Case.FilingCounty.Name + " -- " + ex.Message;
                        efileErrorsLogger.Error(message);
                    }
                    // ReSharper disable once EmptyGeneralCatchClause
                    catch
                    {
                    }
                }
            }

            _mediator.Send(new ClearCachedEFileTexasItemsForThisCase.Request(dbEnvelope.Case, true)).Wait();
            return true;
        }

        private static bool AlreadyHasFilingEnvelopeId([NotNull] EFileTexasCaseFilingEnvelope dbEnvelope)
        {
            if (string.IsNullOrEmpty(dbEnvelope.FilingEnvelopeId))
            {
                return false; // continue
            }

            // already submitted, we're done here
            eFileActivityLogger.Warn("not re-submitting filing for case " + dbEnvelope.Case.GetCaseNumber() + " as it already has an envelope id - " + dbEnvelope.FilingEnvelopeId);
            return true; // bail
        }

        private bool FilingHas_Queued_Status([NotNull] EFileTexasCaseFilingEnvelope dbEnvelope, [NotNull] string createdBy)
        {
            var queuedCount = _repository.ExecuteScalar(new CountEnvelopeQueuedButNotSentScalarQuery(dbEnvelope.Id));
            if (queuedCount == 1)
            {
                return true; // continue
            }

            new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(30)); // resolve rare nHibernate race condition BUGZ 43007
            queuedCount = _repository.ExecuteScalar(new CountEnvelopeQueuedButNotSentScalarQuery(dbEnvelope.Id));

            if (queuedCount == 1)
            {
                // make sure it is cleared
                dbEnvelope.ErrorMessage = null;
                foreach (var filing in dbEnvelope.EFileTexasDocumentFilings)
                {
                    filing.Reason = null;
                    filing.ReviewComments = null;
                    filing.Status = EFileTexasFilingStatus.Submitting;
                    filing.DateCompleted = null;
                }

                dbEnvelope.DateSent = null;
                dbEnvelope.DocumentFiledDate = null;
                dbEnvelope.FilingGuid = null;
                dbEnvelope.DocketId = null;
                dbEnvelope.Submitter = _mediator.TryGetUserAndResolveAlias(createdBy);
                dbEnvelope.DateQueued = _mediator.CurrentDateTime();

                return true; // continue
            }

            efileErrorsLogger.Warn("Not submitting filing for case " + dbEnvelope.Case.GetCaseNumber() + " due to race condition.");
            return false; // bail
        }

        private void SubmitFiling([NotNull] EFileTexasCase messageCaseInfo, [NotNull] EFileTexasCaseFilingEnvelope dbEnvelope)
        {
            var efilingApi = dbEnvelope.ServiceType == EFileTexasEnvelopeServiceType.ServiceOnly 
                ? EFilingApi.USLegalPro 
                : _mediator.GetEFilingApi(dbEnvelope.Case.FilingCounty);

            if (!(dbEnvelope.Case.FilingCounty is null))
            {
                var countyName = dbEnvelope.Case.FilingCounty.Name;
                // ReSharper disable once PossibleNullReferenceException
                eFileActivityLogger.Info("submitting "+dbEnvelope.ServiceType.Description+ " filing for " + dbEnvelope.Submitter.LoginName + " for case " + dbEnvelope.Case.GetCaseNumber() + " in " + countyName + " api: "+efilingApi.Key);
                messageProcessorLogger.Info("submitting "+dbEnvelope.ServiceType.Description+ " filing for " + dbEnvelope.Submitter.LoginName + " for case " + dbEnvelope.Case.GetCaseNumber() + " in " + countyName + " api: " + efilingApi.Key);
            }
            if (efilingApi == EFilingApi.EFileTexas)
            {
                var policy = _mediator.GetCourtPolicy(messageCaseInfo.CourtCode);
                var result = _mediator.Send(new IsEfilingEnabledByCourt.Request(messageCaseInfo.CourtCode, policy, dbEnvelope)).Result;
                if (!result.Item1)
                {
                    return;
                }
            }

            var submitter = _mediator.GetUserAndResolveAlias(messageCaseInfo.SubmittedBy);
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (submitter is null)
                // ReSharper disable HeuristicUnreachableCode
            {
                if (!SubmitterInfoWasSavedWithTheEnvelope(dbEnvelope))
                {
                    return;
                }

                submitter = dbEnvelope.Submitter;
            }
            // ReSharper restore HeuristicUnreachableCode

            var authenticateUserResponse = _mediator.Send(new AuthenticateEFileTexasUser.Request(submitter, efilingApi)).Result;
            if (!UserIsRecognizedByEFileTexas(authenticateUserResponse.Item2, dbEnvelope, submitter))
            {
                return;
            }

#if DEBUG
            if (IsProgrammerBoxPointedToProd())
            {
                _mediator.Send(new LookupCaseInEfileTexas.Request(dbEnvelope.Case)).Wait();
            }
#endif

            if (dbEnvelope.Submitter is null)
            {
                dbEnvelope.DateSent = null;
                dbEnvelope.DocumentFiledDate = null;
                dbEnvelope.FilingGuid = null;
                dbEnvelope.DocketId = null;
                dbEnvelope.Submitter = submitter;
                dbEnvelope.DateQueued = messageCaseInfo.DateQueued;

                foreach (var filing in dbEnvelope.EFileTexasDocumentFilings)
                {
                    filing.Reason = null;
                    filing.ReviewComments = null;
                    filing.Status = EFileTexasFilingStatus.Submitting;
                    filing.DateCompleted = null;
                    _mediator.SaveToSqlServer(filing);
                }
                _mediator.SaveToSqlServer(dbEnvelope);
            }

            var fileCaseRequest = new FileCaseRequest
            {
                Case = messageCaseInfo,
                WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(authenticateUserResponse.Item1)).Result
            };
            if (efilingApi == EFilingApi.EFileTexas)
            {
                var policy = _mediator.GetCourtPolicy(messageCaseInfo.CourtCode);
                fileCaseRequest.Policy = policy.Item1;
                if (!CanCreateValidFiling(fileCaseRequest, dbEnvelope))
                {
                    return;
                }
            }

            if (efilingApi == EFilingApi.USLegalPro)
            {
                fileCaseRequest.IsServiceOnly = dbEnvelope.ServiceType == EFileTexasEnvelopeServiceType.ServiceOnly;
            }

            if (!SuccessfullyFiledCase(fileCaseRequest, dbEnvelope, efilingApi, out var filingResult))
            {
                return;
            }

            dbEnvelope.EFilingApi = efilingApi;
            _mediator.SaveToSqlServer(dbEnvelope);

            var message = new UpdateEFilingStatusAsync.Request(filingResult, dbEnvelope.Id, submitter.LoginName);
            _ravenDbMessageRepository.Save(message, submitter.LoginName);
        }

        private bool SubmitterInfoWasSavedWithTheEnvelope([NotNull] EFileTexasCaseFilingEnvelope dbEnvelope)
        {
            if (!(dbEnvelope.Submitter is null))
            {
                return true; // continue
            }

            dbEnvelope.ErrorMessage = "Can't submit the filing, the submitter wasn't saved. Cancel and try again.";
            try
            {
                _mediator.SaveToSqlServer(dbEnvelope);
            }
            catch (Exception dbException)
            {
                // in case DB is in bad state
                var message = "Caught exception saving error related to missing submitter on filing for case " + dbEnvelope.Case.GetCaseNumber() + " - " + dbException.Message;
                efileErrorsLogger.Error(message);
                // continue so we can report the original problem
            }

            efileErrorsLogger.Error("can't submit filing - the submitter wasn't saved, case " + dbEnvelope.Case.GetCaseNumber() + " error: " + dbEnvelope.ErrorMessage);
            return false; // bail
        }

        private bool UserIsRecognizedByEFileTexas([NotNull] NotificationBase authenticateUserResponse, [NotNull] EFileTexasCaseFilingEnvelope dbEnvelope, [NotNull] User submitter)
        {
            if (authenticateUserResponse.IsValid)
            {
                return true; //continue
            }

            dbEnvelope.ErrorMessage = authenticateUserResponse.ToString();
            try
            {
                _mediator.SaveToSqlServer(dbEnvelope);
            }
            catch (Exception dbException)
            {
                // in case DB is in bad state
                var message = "Caught exception saving error related to failure to authenticate user " + submitter.LoginName + " for case " + dbEnvelope.Case.GetCaseNumber() + " - " + dbException.Message;
                efileErrorsLogger.Error(message);
                // continue so we can report the original problem
            }

            // ReSharper disable once PossibleNullReferenceException
            efileErrorsLogger.Error("can't log in user " + dbEnvelope.Submitter.LoginName + " error: " + dbEnvelope.ErrorMessage);
            return false; // bail
        }

        private bool CanCreateValidFiling([NotNull] FileCaseRequest fileCaseRequest, [NotNull] EFileTexasCaseFilingEnvelope dbEnvelope)
        {
            try
            {
                _filingMessageBuilder.CreateFilingRequest(fileCaseRequest);
                return true; // continue
            }
            catch (Exception exception)
            {
                dbEnvelope.ErrorMessage = exception.Message;
                try
                {
                    _mediator.SaveToSqlServer(dbEnvelope);
                }
                catch (Exception)
                {
                    // in case DB is in bad state
                    var message = "Caught exception saving error related to creating the filing request for case " + dbEnvelope.Case.GetCaseNumber() + " - " + exception.Message;
                    efileErrorsLogger.Error(message);
                    // continue so we can report the original problem
                }

                try // this try catch is for message content causing null reference exception, not for Notify()
                {
                    foreach (var filing in dbEnvelope.EFileTexasDocumentFilings.Take(1))
                    {
                        // ReSharper disable once PossibleNullReferenceException
                        efileErrorsLogger.Error("error submitting filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + dbEnvelope.Submitter.LoginName 
                                                // ReSharper disable once PossibleNullReferenceException
                                                + " for " + dbEnvelope.Case.GetCaseNumber() + " in " + dbEnvelope.Case.FilingCounty.Name 
                                                + " -- " + (dbEnvelope.ErrorMessage.Length > 100 ? dbEnvelope.ErrorMessage.Substring(0, 100) + "..." : dbEnvelope.ErrorMessage));
                    }
                }
                // ReSharper disable once EmptyGeneralCatchClause
                catch
                {
                }

                return false; // bail
            }
        }

        private bool SuccessfullyFiledCase([NotNull] FileCaseRequest fileCaseRequest, [NotNull] EFileTexasCaseFilingEnvelope dbEnvelope, EFilingApi eFilingApi, out FileCaseResponse filingResult)
        {
            filingResult = SubmitToEfileTexasOrFakeIt(fileCaseRequest, eFilingApi);

            try
            {
                var suitMessageDirectory = PathUtility.SuitMessages;
                var archiveDir = Path.Combine(suitMessageDirectory, "Archive");
                var currentDateTime = _mediator.CurrentDateTime();
                var fileName = currentDateTime.DisplayAs_19760923_UNDERSCORE_211532() + currentDateTime.Millisecond.ToString().PadLeft(3, '0') + ".filingresult." + dbEnvelope.Case.GetCaseNumber() + ".json";
                var filePath = Path.Combine(archiveDir, fileName);
                JsonReaderWriter.SerializeToFile(filingResult, filePath);
            }
            // ReSharper disable once EmptyGeneralCatchClause
            catch // if saving a copy in the archive fails, keep going
            {
            }

            var notification = HandleFilingResponse(filingResult, fileCaseRequest.Case.CaseTitle);
            if (notification.IsValid)
            {
                return true; // continue
            }

            if (notification.ToString().Contains("Unknown error"))
            {
                // try again
                eFileActivityLogger.Error(notification + " - trying again");
                filingResult = SubmitToEfileTexasOrFakeIt(fileCaseRequest, eFilingApi);
                notification = HandleFilingResponse(filingResult, fileCaseRequest.Case.CaseTitle);
                if (notification.IsValid)
                {
                    return true; // continue
                }
            }

            dbEnvelope.ErrorMessage = notification.ToString();

            try
            {
                _mediator.SaveToSqlServer(dbEnvelope);
            }
            catch (Exception dbException)
            {
                // in case DB is in bad state
                var message = "Caught exception saving error related to the filing submission result for case " + dbEnvelope.Case.GetCaseNumber() + " api ("+eFilingApi.Key+") - " + dbException.Message;
                efileErrorsLogger.Error(message);
                // continue so we can report he original problem
            }

            try // this try catch is for message content causing null reference exception, not for Notify()
            {
                foreach (var filing in dbEnvelope.EFileTexasDocumentFilings)
                {
                    // ReSharper disable once PossibleNullReferenceException
                    efileErrorsLogger.Error("error submitting filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + dbEnvelope.Submitter.LoginName + " for " + dbEnvelope.Case.GetCaseNumber() 
                                            // ReSharper disable once PossibleNullReferenceException
                                            + " in " + dbEnvelope.Case.FilingCounty.Name + " api ("+eFilingApi.Key+") -- " + (dbEnvelope.ErrorMessage.Length > 100 ? dbEnvelope.ErrorMessage.Substring(0, 100) + "..." : dbEnvelope.ErrorMessage));
                }
            }
            // ReSharper disable once EmptyGeneralCatchClause
            catch
            {
            }

            return false; // bail
        }

        private FileCaseResponse SubmitToEfileTexasOrFakeIt(FileCaseRequest fileCaseRequest, EFilingApi efilingApi)
        {
            if (IsProgrammerBoxPointedToProd())
            {
                return new FileCaseResponse();
            }

            var filingResult = efilingApi == EFilingApi.EFileTexas 
                ? _efmClient.FileCase(fileCaseRequest) 
                : _usLegalProClient.FileCase(fileCaseRequest);

            return filingResult;
        }

        public static bool IsProgrammerBoxPointedToProd()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return false;
            }

            var applicationConfigurationSetting = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting(ConfigFileBaseUrlSource.ServiceBaseUrlConfigKey);
            if (applicationConfigurationSetting == "https://efsp.efiletexas.gov/efm")
            {
                return true;
            }

            if (applicationConfigurationSetting == "https://texas.tylertech.cloud/efm")
            {
                return true;
            }
            var clientToken = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting("USLegalPro.ClientToken");
            if (clientToken == "MVBAPT11")
            {
                return true;
            }
            var baseUrl = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting("USLegalPro.BaseUrl");
            if (baseUrl == "https://api-mvbalaw.uslegalpro.com/v2/tx/")
            {
                return true;
            }

            return false;
        }

        [NotNull]
        private static Notification HandleFilingResponse([NotNull] IHaveErrors response, [NotNull] string caseIdentifier)
        {
            if (response.Errors?.Any(x => x.ErrorCode != "0") == true)
            {
                var message = string.Format("Filing for {1} was not submitted because:\n{0}", string.Join(Environment.NewLine, response.Errors.Select(x => x.ErrorText).Distinct()), caseIdentifier);
                efileErrorsLogger.Error(message);
                return Notification.ErrorFor(message);
            }

            return Notification.Empty;
        }

        protected override bool Handle(Request request)
        {
            return Submit(request.MessageCaseInfo, request.CreatedBy);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(EFileTexasCase messageCaseInfo, string createdBy)
            {
                MessageCaseInfo = messageCaseInfo;
                CreatedBy = createdBy;
            }

            public EFileTexasCase MessageCaseInfo { get; }
            public string CreatedBy { get; }
        }

        // ReSharper disable InconsistentNaming
        private static readonly ILog messageProcessorLogger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);
        private static readonly ILog eFileActivityLogger = LogManager.GetLogger(ChatEFileActivityAppender.ConfigLabel);
        // ReSharper restore InconsistentNaming
    }
}