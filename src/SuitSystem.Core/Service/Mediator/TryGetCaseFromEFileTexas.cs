using System;
using System.Linq;
using System.Threading;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Utilities.Json;

using TexasCourtFiling.Domain.eFileTexas;
using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetCaseFromEFileTexas : RequestHandler<TryGetCaseFromEFileTexas.Request, Tuple<EFileTexasCase, Notification>>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IEFileTexasCachedInfoCommon _common;
        private readonly IEFMClient _efmClient;
        private readonly IUsLegalProClient _usLegalProClient;

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCaseFromEFileTexas(
            IMediator mediator,
            IEFileTexasCachedInfoCommon common,
            IEFMClient efmClient,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;
            _common = common;
            _efmClient = efmClient;
            _usLegalProClient = usLegalProClient;
        }

        [NotNull]
        private Tuple<EFileTexasCase, Notification> Exec([NotNull] Case @case, [CanBeNull] string caseTrackingId)
        {
            if (caseTrackingId is null)
            {
                var result = _mediator.GetCaseFromEFileTexas(@case);
                if (result.Item2.IsValid && !(result.Item1?.CaseTrackingGuid is null))
                {
                    caseTrackingId = result.Item1.CaseTrackingGuid;
                }
                else
                {
                    return result;
                }
            }

            if (@case.FilingCounty is null)
            {
                return new Tuple<EFileTexasCase, Notification>(null, Notification.WarningFor("Please set the Filing County for this Case."));
            }

            var efilingApi = _mediator.GetEFilingApi(); // use default api
            var authenticationResponse = _mediator.AuthenticateEFileTexasUser(_common.ServiceUserEmail, _common.ServiceUserPassword, "getting Case " + caseTrackingId, efilingApi);
            if (!authenticationResponse.Item2.IsValid)
            {
                return new Tuple<EFileTexasCase, Notification>(null, authenticationResponse.Item2);
            }

            var sourceSuffix = efilingApi.SourceSuffix;
            var tuple = _common.CacheService.GetOrUpdate(CachedEfiletexasCaseFileType.Case.GetFileName(@case, caseTrackingId) + sourceSuffix,
                () => Fetch(@case, caseTrackingId, authenticationResponse.Item1, efilingApi),
                WriteToDisk,
                ReadFromDisk, 
                retryErrors:true);
            return tuple;
        }

        private Tuple<EFileTexasCase, Notification> ReadFromDisk(string filePath)
        {
            if (_mediator.FileExists(filePath + CachedEfiletexasCaseFileType.ErrorFileSuffix))
            {
                var notification = _common.LoadErrorMessages<EFileTexasCase>(filePath);
                return new Tuple<EFileTexasCase, Notification>(notification.Item, notification);
            }

            EFileTexasCase response;
            if (!_mediator.FileExists(filePath))
            {
                response = null;
            }
            else
            {
                try
                {
                    response = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = true }.DeserializeFromFile<EFileTexasCase>(filePath);
                }
                catch (Exception exception)
                {
                    new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(30));
                    try
                    {
                        response = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = true }.DeserializeFromFile<EFileTexasCase>(filePath);
                    }
                    catch
                    {
                        aeridyAndDevLogger.Error(nameof(TryGetCaseFromEFileTexas) + " caught exception reading " + filePath + " -- " + exception.Message);
                        response = null;
                        var hadReadErrorFilePath = filePath + ".had_read_error";
                        if (_mediator.FileExists(hadReadErrorFilePath))
                        {
                            _mediator.CopyFile(filePath, hadReadErrorFilePath);
                        }

                        _mediator.DeleteFile(filePath);
                    }
                }
            }

            return new Tuple<EFileTexasCase, Notification>(response, Notification.Empty);
        }

        private void WriteToDisk(string filePath, Tuple<EFileTexasCase, Notification> item)
        {
            if (item.Item2.HasErrors)
            {
                if (item.ToString().Contains("Exception"))
                {
                    return;
                }

                _common.SaveErrorMessages(item.Item2, filePath);
                _mediator.WriteFile(filePath, "error");
                return;
            }

            if (!(item.Item1 is null))
            {
                JsonReaderWriter.SerializeToFile(item.Item1, filePath);
            }
            else
            {
                _mediator.WriteFile(filePath, "null");
            }
        }

        private Tuple<EFileTexasCase, Notification> Fetch(Case @case, string caseTrackingId, IHaveUserCredentials userCredentials, EFilingApi efilingApi)
        {
            var request = new GetCaseRequest
            {
                CaseTrackingID = caseTrackingId
            };

            if (efilingApi == EFilingApi.EFileTexas)
            {
                // ReSharper disable once PossibleNullReferenceException
                var policy = _mediator.GetCourtPolicy(@case.FilingCounty.EFileTexasCourt.Code);
                if (!policy.Item2.IsValid)
                {
                    return new Tuple<EFileTexasCase, Notification>(null, policy.Item2);
                }

                if (policy.Item1.SupportedOperations.All(x => x != "GetCase"))
                {
                    return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor(@case.FilingCounty.Name + " does not support the GetCase operation."));
                }

                _common.AddHeader(request, @case, policy.Item1, userCredentials);
            }
            else
            {
                _common.AddHeader(request, @case, null, userCredentials);
            }

            GetCaseResponse response;
            try
            {
                response = efilingApi == EFilingApi.EFileTexas 
                    ? _efmClient.GetCase(request)
                    : _usLegalProClient.GetCase(request);
                var filePath = _common.CacheService.CreateCachedFilePath("case_" + @case.ControlNumber + ".1.original." + (!(response.Case is null) ? "found" : "not-found") + "." + _mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532() + ".txt");
                JsonReaderWriter.SerializeToFile(response, filePath);
            }
            catch (Exception exception)
            {
                var reportException = _common.ReportException<EFileTexasCase>("get case for " + @case.ControlNumber + " " + caseTrackingId, exception);
                return new Tuple<EFileTexasCase, Notification>(null, reportException);
            }

            if (!(response.Case?.Participants is null) && response.Case.Participants.Count > 0)
            {
                if (response.Case.Participants.Any(x => string.IsNullOrEmpty(x.Guid)))
                {
                    aeridyAndDevLogger.Error("unable to get participant guid from xml for case " + @case.ControlNumber);
                    return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor("You cannot file in this case as we were not able to read all the case info. Please report this problem."));
                }
            }

            var notification = _common.HandleQueryResponseMessageType(response, "Get Case Info for case " + @case.ControlNumber + " " + @case.CaseTrackingId + (caseTrackingId == @case.CaseTrackingId ? "" : " using " + caseTrackingId));
            if (!notification.Item)
            {
                var @fixed = false;
                var notificationMessage = notification.ToString();
                if (notificationMessage.Contains("CaseTrackingID") && notificationMessage.Contains("not found"))
                {
                    @case.CaseTrackingId = null;
                    _mediator.LookupCaseInEFileTexas(@case);
                    if (!(@case.CaseTrackingId is null) && @case.CaseTrackingId != caseTrackingId)
                    {
                        request = new GetCaseRequest
                        {
                            CaseTrackingID = caseTrackingId
                        };
                        if (efilingApi == EFilingApi.EFileTexas)
                        {
                            // ReSharper disable once PossibleNullReferenceException
                            var policy = _mediator.GetCourtPolicy(@case.FilingCounty.EFileTexasCourt.Code);
                            if (!policy.Item2.IsValid)
                            {
                                return new Tuple<EFileTexasCase, Notification>(null, policy.Item2);
                            }

                            if (policy.Item1.SupportedOperations.All(x => x != "GetCase"))
                            {
                                // ReSharper disable once PossibleNullReferenceException
                                return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor(@case.FilingCounty.Name + " does not support the GetCase operation."));
                            }

                            _common.AddHeader(request, @case, policy.Item1, userCredentials);
                        }
                        else
                        {
                            _common.AddHeader(request, @case, null, userCredentials);
                        }

                        try
                        {
                            response = efilingApi == EFilingApi.EFileTexas
                                ? _efmClient.GetCase(request)
                                : _usLegalProClient.GetCase(request);
                            var filePath = _common.CacheService.CreateCachedFilePath("case_" + @case.ControlNumber + ".2.original." + (!(response.Case is null) ? "found" : "not-found") + "." + _mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532() + ".txt");
                            JsonReaderWriter.SerializeToFile(response, filePath);
                        }
                        catch (Exception exception)
                        {
                            var reportException = _common.ReportException<EFileTexasCase>("get case for " + @case.ControlNumber + " " + caseTrackingId, exception);
                            return new Tuple<EFileTexasCase, Notification>(null, reportException);
                        }

                        notification = _common.HandleQueryResponseMessageType(response, "Get Case Info for case " + @case.ControlNumber + " " + @case.CaseTrackingId + (caseTrackingId == @case.CaseTrackingId ? "" : " using " + caseTrackingId));
                        if (notification.IsValid)
                        {
                            @fixed = true;
                        }
                    }
                }

                if (!@fixed)
                {
                    return new Tuple<EFileTexasCase, Notification>(null, notification);
                }
            }

            if (!notification.Item && response.Case is null)
            {
                return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor("Failed to find service information for case with cause number " + @case.GetCaseNumber() + (@case.FilingCounty is null ? "" : " in " + @case.FilingCounty.Name) + "."));
            }

            return new Tuple<EFileTexasCase, Notification>(response.Case, notification);  // pass notification to preserve the "You may still file on this case..." message, if any
        }

        protected override Tuple<EFileTexasCase, Notification> Handle(Request request)
        {
            var @case = request.Case;
            var caseTrackingGuid = request.CaseTrackingGuid ?? @case.CaseTrackingId;
            var response = Exec(@case, caseTrackingGuid);
            return response;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<EFileTexasCase, Notification>>
        {
            public Request(Case @case, string caseTrackingGuid = null)
            {
                Case = @case;
                CaseTrackingGuid = caseTrackingGuid;
            }

            public Case Case { get; }
            public string CaseTrackingGuid { get; }
        }
    }
}