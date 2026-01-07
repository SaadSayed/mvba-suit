using System;
using System.Diagnostics;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using NameParsing;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

using Address = SuitSystem.Core.Service.eFileTexas.Model.Address;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class CreateEFileTexasServiceContact : RequestHandler<CreateEFileTexasServiceContact.Request, Notification>
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly IEFMClient _efmClient;
        private readonly IUsLegalProClient _usLegalProClient;
        private readonly IMediator _mediator;
        private readonly string _serviceUserEmail;
        private readonly string _serviceUserPassword;

        [DebuggerStepThrough]
        public CreateEFileTexasServiceContact(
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

        private Notification Create(NonMvbaAttorney nonMvbaAttorney)
        {
            if (string.IsNullOrEmpty(nonMvbaAttorney.Name) | string.IsNullOrEmpty(nonMvbaAttorney.EmailAddress))
            {
                return Notification.ErrorFor("Attorney name and email are required to create a service contact");
            }

            var address = nonMvbaAttorney.Address;
            var nameParts = nonMvbaAttorney.Name.ParseName();
            var efilingApi = _mediator.GetEFilingApi();
            var authenticateUserResponse = _mediator.AuthenticateEFileTexasUser(_serviceUserEmail, _serviceUserPassword, "creating service contact for " + nonMvbaAttorney.Name, efilingApi);
            if (!authenticateUserResponse.Item2.IsValid)
            {
                return authenticateUserResponse.Item2;
            }

            var createServiceContactRequestType = new CreateServiceContactRequest
            {
                Address = nonMvbaAttorney.Address is null
                    ? new Address()
                    : new Address
                    {
                        Street = (!string.IsNullOrEmpty(address?.CareOf) ? address.CareOf : address?.Street) ?? "",
                        Street2 = !string.IsNullOrEmpty(address?.CareOf) ? address.Street : null,
                        City = address?.City ?? "",
                        StateCode = address?.State?.StateCode,
                        PostalCode = address?.ZipCode ?? "",
                        CountryCode = "US"
                    },
                EmailAddress = nonMvbaAttorney.EmailAddress,
                FirmName = nonMvbaAttorney.FirmName,
                GivenName = nameParts.GivenName ?? "",
                MiddleName = nameParts.MiddleName ?? "",
                Surname = nameParts.Surname ?? "",
                IsPublic = false,
                Phone = nonMvbaAttorney.Phone?.ToString() ?? "",
                WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(authenticateUserResponse.Item1)).Result
            };

            CreateServiceContactResponse response;
            try
            {
                response = efilingApi == EFilingApi.EFileTexas 
                    ? _efmClient.CreateServiceContact(createServiceContactRequestType)
                    : _usLegalProClient.CreateServiceContact(createServiceContactRequestType);
            }
            catch (Exception exception)
            {
                ReportException("create service contact for " + nonMvbaAttorney.Name, exception);
                return Notification.ErrorFor(exception.Message);
            }

            var notification = HandleCreateServiceContactResponse(response, nonMvbaAttorney.Name);
            if (!notification.Item2.IsValid)
            {
                return notification.Item2;
            }

            if (!notification.Item1 && string.IsNullOrEmpty(response.ServiceContactID))
            {
                return Notification.ErrorFor("Failed to create service contact for " + nonMvbaAttorney.Name + ".");
            }

            Update(nonMvbaAttorney, response);

            return Notification.Empty;
        }

        private void Update(NonMvbaAttorney nonMvbaAttorney, CreateServiceContactResponse source)
        {
            if (nonMvbaAttorney.EFileTexasServiceContactEmail != nonMvbaAttorney.EmailAddress) // changing EFileTexasServiceContactEmail
            {
                var action = string.IsNullOrEmpty(nonMvbaAttorney.EFileTexasServiceContactEmail) && !string.IsNullOrEmpty(nonMvbaAttorney.EmailAddress) ? "Adding" : string.IsNullOrEmpty(nonMvbaAttorney.EmailAddress) ? "Removing" : "Changing";
                developerLogger.Info(action+" attorney EFileTexasServiceContactEmail " + (nonMvbaAttorney.EFileTexasServiceContactEmail??"") + " for attorney " + nonMvbaAttorney.Name + $" in {nameof(CreateEFileTexasServiceContact)} to " + nonMvbaAttorney.EmailAddress);
                nonMvbaAttorney.EFileTexasServiceContactEmail = nonMvbaAttorney.EmailAddress;
                nonMvbaAttorney.EFileTexasServiceContactLastUpdated = _mediator.CurrentDateTime();
            }

            if (nonMvbaAttorney.EFileTexasServiceContactGuid != source.ServiceContactID) // changing EFileTexasServiceContactGuid
            {
                var action = string.IsNullOrEmpty(nonMvbaAttorney.EFileTexasServiceContactGuid) && !string.IsNullOrEmpty(source.ServiceContactID) ? "Adding" : string.IsNullOrEmpty(source.ServiceContactID) ? "Removing" : "Changing";
                developerLogger.Info(action+" attorney EFileTexasServiceContactGuid " + (nonMvbaAttorney.EFileTexasServiceContactGuid??"") + " for attorney " + nonMvbaAttorney.Name + $" in {nameof(CreateEFileTexasServiceContact)} to " + source.ServiceContactID);
                nonMvbaAttorney.EFileTexasServiceContactGuid = source.ServiceContactID;
                nonMvbaAttorney.EFileTexasServiceContactLastUpdated = _mediator.CurrentDateTime();
            }
        }

        [NotNull]
        private Tuple<bool,Notification> HandleCreateServiceContactResponse([NotNull] IHaveErrors response, [NotNull] string attorneyName)
        {
            return _mediator.Send(new HandleFirmServiceResponseWithSinglePossibleErrorText.Request(response, "Create Service Contact for " + attorneyName)).Result;
        }

        [NotNull]
        private Notification ReportException([NotNull] string activityDescription, [NotNull] Exception exception)
        {
            efileErrorsLogger.Error("Exception during " + activityDescription + ":" + exception.Message);
            return Notification.ErrorFor("The server was unable to process the request due to an error communicating with eFileTexas.  ref:" + _mediator.CurrentDateTime().TimeOfDay);
        }

        protected override Notification Handle(Request request)
        {
            return Create(request.NonMvbaAttorney);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(NonMvbaAttorney nonMvbaAttorney)
            {
                NonMvbaAttorney = nonMvbaAttorney;
            }

            public NonMvbaAttorney NonMvbaAttorney { get; }
        }
    }
}