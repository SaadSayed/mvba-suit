using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UpdateEFileTexasFilingEnvelopeServiceContactAngular : RequestHandler<UpdateEFileTexasFilingEnvelopeServiceContactAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateEFileTexasFilingEnvelopeServiceContactAngular(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private Alert Update(Request attorneyModel, EFileTexasCaseFilingEnvelope envelope)
        {
            if (envelope.Status != EFileTexasEnvelopeStatus.Draft)
            {
                return Alert.Failure("Service can only be changed on Draft filings.");
            }

            return attorneyModel.Selected
                ? AddServiceContact(attorneyModel, envelope)
                : RemoveServiceContact(attorneyModel, envelope);
        }

        private Alert AddServiceContact(Request attorneyModel, EFileTexasCaseFilingEnvelope envelope)
        {
            var serviceContact = new EFileTexasCaseFilingEnvelopeServiceContact
            {
                ServiceContactGuid = attorneyModel.EFileTexasServiceContactGuid,
                Email = attorneyModel.EFileTexasServiceContactEmail,
            };
            if (!attorneyModel.Name.IsNullOrEmpty(true))
            {
                var parts = ParseDefendantNameAngular.Parse(attorneyModel.Name);
                serviceContact.FirstName = parts.GivenName;
                serviceContact.LastName = parts.Surname;
            }
            envelope.ServiceContacts.Add(serviceContact);
            var result = _mediator.SaveToSqlServer(envelope);
            return result.IsSuccess() ? Alert.Success("Contact will be served.") : Alert.Failure(result.Text);
        }

        private Alert RemoveServiceContact(Request attorneyModel, EFileTexasCaseFilingEnvelope envelope)
        {
            var matches = envelope.ServiceContacts
                .Where(x => !string.IsNullOrEmpty(attorneyModel.EFileTexasServiceContactGuid) && x.ServiceContactGuid == attorneyModel.EFileTexasServiceContactGuid || !(attorneyModel.EFileTexasServiceContactEmail is null) && attorneyModel.EFileTexasServiceContactEmail.Equals(x.Email, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
            if (matches.Count > 1)
            {
                var temp = matches
                    .Where(x => ((x.FirstName ?? "") + " " + (x.LastName ?? "")).Trim() == attorneyModel.Name)
                    .ToList();
                if (temp.Count == 1)
                {
                    matches = temp;
                }
            }
            foreach (var serviceContact in matches.Take(1))
            {
                _saveService.Delete<EFileTexasCaseFilingEnvelopeServiceContact>(serviceContact.Id);
                envelope.ServiceContacts.Remove(serviceContact);
            }

            var result = _mediator.SaveToSqlServer(envelope);
            return result.IsSuccess() ? Alert.Success("Contact will not be served.") : Alert.Failure(result.Text);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var envelope = _mediator.GetEFileTexasCaseFilingEnvelope(request.EnvelopeId); // checked

            return Update(request, envelope);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNull, CanBeNull]
            public string Name { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Email)]
            public string EFileTexasServiceContactEmail { get; set; }
            [TsNull, CanBeNull]
            public string EFileTexasServiceContactGuid { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasCaseFilingEnvelope))]
            public string EnvelopeId { get; set; } = "";
            public bool Selected { get; set; }
        }
    }
}