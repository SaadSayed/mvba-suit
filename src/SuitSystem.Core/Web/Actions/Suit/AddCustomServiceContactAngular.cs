using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.Mediator;

using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

using TypeGen.Core.TypeAnnotations;

using USLegalPro;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class AddCustomServiceContactAngular : RequestHandler<AddCustomServiceContactAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IUsLegalProClient _usLegalProClient;
        private readonly IRepository _repository;
        private readonly IEFMClient _efmClient;

        [System.Diagnostics.DebuggerStepThrough]
        public AddCustomServiceContactAngular(
            IMediator mediator,
            IUsLegalProClient usLegalProClient,
            IRepository repository,
            IEFMClient efmClient)
        {
            _mediator = mediator;
            _usLegalProClient = usLegalProClient;
            _repository = repository;
            _efmClient = efmClient;
        }

        private Alert Add(EFileTexasCaseFilingEnvelope envelope, string requestName, string requestEmail)
        {
            if (envelope.Status != EFileTexasEnvelopeStatus.Draft)
            {
                return Alert.Failure("Service can only be changed on Draft filings.");
            }

            if (requestEmail.IsNullOrEmpty(true))
            {
                return Alert.Failure("Please provide an email address for the service contact.");
            }

            var serviceContact = new EFileTexasCaseFilingEnvelopeServiceContact
            {
                EFileTexasCaseFilingEnvelope = envelope,
                Email = requestEmail
            };
            if (!requestName.IsNullOrEmpty(true))
            {
                var parts = ParseDefendantNameAngular.Parse(requestName);
                serviceContact.FirstName = parts.GivenName;
                serviceContact.LastName = parts.Surname;
            }

            // try to reuse an existing service contact guid
            var existing = _repository.GetAll(new GetEFileTexasCaseFilingEnvelopeServiceContactsByEmail(requestEmail));
            if (existing.Any())
            {
                serviceContact.ServiceContactGuid = existing.First().ServiceContactGuid;
            }
            else
            {
                TryCreateServiceContactInEfileTexas(serviceContact);
            }

            envelope.ServiceContacts.Add(serviceContact);
            var result = _mediator.SaveToSqlServer(envelope);

            return result.IsSuccess() ? Alert.Success("Contact will be served.") : Alert.Failure(result.Text);
        }

        private void TryCreateServiceContactInEfileTexas(EFileTexasCaseFilingEnvelopeServiceContact serviceContact)
        {
            var efilingApi = _mediator.GetEFilingApi();
            var submitter = _mediator.CurrentUser();

            if (!string.IsNullOrEmpty(serviceContact.ServiceContactGuid))
            {
                return;
            }

            var authenticateUserResponse = _mediator.Send(new AuthenticateEFileTexasUser.Request(submitter, efilingApi)).Result;

            if (!authenticateUserResponse.Item2.IsValid || authenticateUserResponse.Item1 is null)
            {
                var serviceUserEmail = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslServiceUserName);
                var serviceUserPassword = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslServiceUserPassword);
                authenticateUserResponse = _mediator.AuthenticateEFileTexasUser(serviceUserEmail, serviceUserPassword, "adding service contact "+serviceContact.Email, efilingApi);
                if (!authenticateUserResponse.Item2.IsValid || authenticateUserResponse.Item1 is null)
                {
                    return;
                }
            }
            var createServiceContactRequestType = new CreateServiceContactRequest
            {
                EmailAddress = serviceContact.Email,
                GivenName = serviceContact.FirstName ?? "",
                Surname = serviceContact.LastName ?? "",
                IsPublic = false,
                WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(authenticateUserResponse.Item1)).Result
            };
            CreateServiceContactResponse response;
            try
            {
                response = efilingApi == EFilingApi.EFileTexas
                    ? _efmClient.CreateServiceContact(createServiceContactRequestType)
                    : _usLegalProClient.CreateServiceContact(createServiceContactRequestType);
            }
#pragma warning disable CS0168 // Variable is declared but never used
            catch (Exception _)
#pragma warning restore CS0168 // Variable is declared but never used
            {
                return;
            }

            if (response?.ServiceContactID is null)
            {
                return;
            }

            serviceContact.ServiceContactGuid = response.ServiceContactID;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var envelope = _mediator.GetEFileTexasCaseFilingEnvelope(request.EnvelopeId); // checked

            return Add(envelope, request.Name, request.Email);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNull, CanBeNull]
            public string Name { get; set; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Email)]
            public string Email { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasCaseFilingEnvelope))]
            public string EnvelopeId { get; set; } = "";
        }
    }
}