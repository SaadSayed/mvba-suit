using System;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class LinkSigningAttorneyToOurClientsInEFileTexas : RequestHandler<LinkSigningAttorneyToOurClientsInEFileTexas.Request, Notification>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly IEFMClient _efmClient;
        private readonly IUsLegalProClient _usLegalProClient;
        private readonly IMediator _mediator;
        private readonly string _serviceUserEmail;
        private readonly string _serviceUserPassword;

        [System.Diagnostics.DebuggerStepThrough]
        public LinkSigningAttorneyToOurClientsInEFileTexas(
            IMediator mediator,
            IEFMClient efmClient,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;

            _serviceUserEmail = mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslServiceUserName);
            _serviceUserPassword = mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslServiceUserPassword);

            _efmClient = efmClient;
            _usLegalProClient = usLegalProClient;
        }

        private Notification Link(Case @case)
        {
            try
            {
                var signingAttorney = @case.SigningAttorney;
                if (!(signingAttorney is null) && !string.IsNullOrEmpty(signingAttorney.EFileTexasServiceContactGuid))
                {
                    var parties = @case.Parties
                        .Where(x => x.ClientType == ClientType.MvbaClient)
                        .Where(x => !x.AttachedServiceParty)
                        .ToList();
                    foreach (var party in parties)
                    {
                        AttachServiceContactToCaseParty(@case, party, signingAttorney);
                    }
                }
            }
            // ReSharper disable once EmptyGeneralCatchClause
            catch (Exception ex)
            {
                return Notification.ErrorFor(ex.ToString());
            }

            return Notification.Empty;
        }

        private Notification AttachServiceContactToCaseParty(Case @case, Party party, Attorney attorney)
        {
            if (attorney.EFileTexasServiceContactGuid.IsNullOrEmpty(true))
            {
                return Notification.ErrorFor("Cannot attach a service contact that isn't linked to eFileTexas.");
            }

            if (@case.CaseTrackingId.IsNullOrEmpty(true))
            {
                var result = _mediator.LookupCaseInEFileTexas(@case); // updates CaseTrackingId
                if (!result.Item2.IsValid)
                {
                    return Notification.ErrorFor("Unable to attach service contact because this case cannot be found in eFileTexas. " + result);
                }

                if (@case.CaseTrackingId.IsNullOrEmpty(true))
                {
                    return Notification.ErrorFor("Unable to attach service contact because this case cannot be found in eFileTexas.");
                }
            }

            if (party.EFileTexasGuid.IsNullOrEmpty(true))
            {
                var caseResult = _mediator.GetCaseFromEFileTexas(@case); // updates Party EFileTexasGuid(s)
                if (!caseResult.Item2.IsValid)
                {
                    return caseResult.Item2;
                }

                if (party.EFileTexasGuid.IsNullOrEmpty(true))
                {
                    return Notification.WarningFor("Unable to automatically map the party to a party on this case in eFileTexas by name.");
                }
            }

            var efilingApi = _mediator.GetEFilingApi();
            var authenticateUserResponse = _mediator.AuthenticateEFileTexasUser(_serviceUserEmail, _serviceUserPassword, "attaching service contact to case " + @case.GetCaseNumber(), efilingApi);
            if (!authenticateUserResponse.Item2.IsValid)
            {
                return authenticateUserResponse.Item2;
            }

            var caseServiceInfo = _mediator.Send(new GetCaseServiceInformation.Request(@case)).Result;
            if (!caseServiceInfo.Item2.HasErrors)
            {
                var matchingParty = caseServiceInfo.Item1.FirstOrDefault(x => x.Guid == attorney.EFileTexasServiceContactGuid);
                if (matchingParty?.LinkedCaseParties?.Any() ?? false)
                {
                    var matchingLinkedParty = matchingParty.LinkedCaseParties.Where(x => x == party.EFileTexasGuid).ToList();
                    if (matchingLinkedParty.Any())
                    {
                        // party.AttachedServiceParty = true;
                        // _mediator.SaveToSqlServer(party);
                        return Notification.Empty;
                    }
                }
            }

            var attachServiceContactRequest = new AttachServiceContactRequest
            {
                CaseID = @case.CaseTrackingId,
                CasePartyID = party.EFileTexasGuid,
                ServiceContactID = attorney.EFileTexasServiceContactGuid,
                WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(authenticateUserResponse.Item1)).Result
            };

            AttachServiceContactResponse response;
            try
            {
                response = efilingApi == EFilingApi.EFileTexas 
                    ? _efmClient.AttachServiceContact(attachServiceContactRequest)
                    : _usLegalProClient.AttachServiceContact(attachServiceContactRequest);
            }
            catch (Exception exception)
            {
                ReportException("attach service contact for " + attorney.Name + " in case " + @case.ControlNumber + " to party " + party.Name, exception);

                return Notification.ErrorFor(exception.Message);
            }

            var notification = _mediator.Send(new HandleFirmServiceResponseWithSinglePossibleErrorText.Request(response, "Attach service contact for attorney " + attorney.Name + " in case " + @case.ControlNumber + " to party " + party.Name)).Result;
            if (!notification.Item2.IsValid)
            {
                if (!notification.Item2.Errors.Contains("Service Contact already attached to party"))
                {
                    return notification.Item2;
                }
            }

            party.AttachedServiceParty = true;
            _mediator.SaveToSqlServer(party);
            return Notification.Empty;
        }

        [NotNull]
        private Notification ReportException([NotNull] string activityDescription, [NotNull] Exception exception)
        {
            efileErrorsLogger.Error("Exception during " + activityDescription + ":" + exception.Message);
            return Notification.ErrorFor("The server was unable to process the request due to an error communicating with eFileTexas.  ref:" + _mediator.CurrentDateTime().TimeOfDay);
        }

        protected override Notification Handle(Request request)
        {
            return Link(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}