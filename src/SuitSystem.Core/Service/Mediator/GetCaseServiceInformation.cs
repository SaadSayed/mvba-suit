using System;
using System.Collections.Generic;

using JetBrains.Annotations;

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
    public sealed class GetCaseServiceInformation : RequestHandler<GetCaseServiceInformation.Request, Tuple<IList<CaseParticipant>, Notification>>
    {
        private readonly IEFileTexasCachedInfoCommon _common;
        private readonly IEFMClient _efmClient;

        private readonly IMediator _mediator;
        private readonly IUsLegalProClient _usLegalProClient;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCaseServiceInformation(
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

        // ReSharper disable once SuggestBaseTypeForParameter
        [NotNull]
        private Notification<bool> HandleGetCaseServiceInformationResponse([NotNull] ServiceInformationResponse response, [NotNull] string caseControlNumber)
        {
            return _common.HandleQueryResponseMessageType(response, "Case Service Information lookup for " + caseControlNumber);
        }

        private void WriteToDisk(string filePath, Tuple<IList<CaseParticipant>, Notification> item)
        {
            if (!item.Item2.IsValid)
            {
                if (item.Item2.ToString().Contains("Exception"))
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

        private Tuple<IList<CaseParticipant>, Notification> Fetch(Case @case, IHaveUserCredentials userCredentials, EFilingApi efilingApi)
        {
            var serviceInformationQuery = new ServiceInformationRequest
            {
                CaseTrackingID = @case.CaseTrackingId
            };

            ServiceInformationResponse response;

            try
            {
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    // ReSharper disable once PossibleNullReferenceException
                    var policy = _mediator.GetCourtPolicy(@case.FilingCourt.EFileTexasCourt(@case.FilingCounty)?.Code);
                    _common.AddHeader(serviceInformationQuery, @case, policy.Item1, userCredentials);
                    if (!policy.Item2.IsValid)
                    {
                        return new Tuple<IList<CaseParticipant>, Notification>(null, policy.Item2);
                    }
                    response = _efmClient.GetCaseServiceInformation(serviceInformationQuery);
                }
                else
                {
                    _common.AddHeader(serviceInformationQuery, @case, null, userCredentials);
                    response = _usLegalProClient.GetCaseServiceInformation(serviceInformationQuery);
                }
            }
            catch (Exception exception)
            {
                var reportException = _common.ReportException<IList<CaseParticipant>>("get case service information for " + @case.ControlNumber, exception);
                return new Tuple<IList<CaseParticipant>, Notification>(null, reportException);
            }

            var notification = HandleGetCaseServiceInformationResponse(response, @case.ControlNumber);
            if (!notification.IsValid)
            {
                return new Tuple<IList<CaseParticipant>, Notification>(null, notification);
            }

            if (!notification.Item && (response.ServiceRecipients is null || response.ServiceRecipients.Count == 0))
            {
                return new Tuple<IList<CaseParticipant>, Notification>(null, Notification.ErrorFor("Failed to find service information for case with cause number " + @case.CauseNumber + (@case.FilingCourt is null ? "" : " in " + @case.FilingCourt.CourtNumber) + "."));
            }

            return new Tuple<IList<CaseParticipant>, Notification>(response.ServiceRecipients, Notification.Empty);
        }

        private Tuple<IList<CaseParticipant>, Notification> ReadFromDisk(string filePath)
        {
            if (_mediator.FileExists(filePath + CachedEfiletexasCaseFileType.ErrorFileSuffix))
            {
                var messages = _common.LoadErrorMessages<IList<CaseParticipant>>(filePath);
                return new Tuple<IList<CaseParticipant>, Notification>(messages.Item, messages);
            }

            IList<CaseParticipant> result;
            try
            {
                result = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = true }.DeserializeFromFile<IList<CaseParticipant>>(filePath);
            }
            catch
            {
                result = null;
                _mediator.DeleteFile(filePath);
            }

            return new Tuple<IList<CaseParticipant>, Notification>(result, Notification.Empty);
        }

        protected override Tuple<IList<CaseParticipant>, Notification> Handle(Request request)
        {
            var @case = request.Case;
            if (@case.FilingCourt is null)
            {
                return new Tuple<IList<CaseParticipant>, Notification>(null, Notification.WarningFor("Please set the Filing Court for this Case."));
            }

            if (@case.CauseNumber is null)
            {
                return new Tuple<IList<CaseParticipant>, Notification>(null, Notification.WarningFor("Please set the Cause Number for this Case."));
            }

            var efilingApi = _mediator.GetEFilingApi();
            var authenticationResponse = _mediator.AuthenticateEFileTexasUser(_common.ServiceUserEmail, _common.ServiceUserPassword, "looking up Case " + @case.CaseTrackingId, efilingApi);
            if (!authenticationResponse.Item2.IsValid)
            {
                return new Tuple<IList<CaseParticipant>, Notification>(null, authenticationResponse.Item2);
            }

            return _common.CacheService.GetOrUpdate(CachedEfiletexasCaseFileType.CaseServiceInformation.GetFileName(@case) + efilingApi.SourceSuffix,
                () => Fetch(@case, authenticationResponse.Item1, efilingApi),
                WriteToDisk,
                ReadFromDisk, 
                retryErrors:true);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<CaseParticipant>, Notification>>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}