using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class GetCitationAngular : RequestHandler<GetCitationAngular.Request, CitationModel>
    {
        private readonly IMediator _mediator;

        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCitationAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private CitationModel Convert(Citation citation)
        {
            var suitCase = _mediator.ToRavenSuitCase(citation.Defendant.Case);
            var defendant = citation.Defendant;
            var historyCitation = defendant.CitationHistory.First(x => x.Id == citation.Id);

            var serviceOutcomeType = historyCitation.Outcome;
            var isDeactivated = defendant.Inactive || suitCase.Inactive;
            var citationModel = new CitationModel
            {
                Id = historyCitation.Id,
                CaseDetails = suitCase.GetCaseDetails(),
                ServiceParty = historyCitation.ServiceParty,
                ServicePartyType = historyCitation.ServicePartyType.GetDescription(),
                ServiceType = historyCitation.ServiceType.GetDescription(),
                SecretaryOfStateType = historyCitation.SecretaryOfStateType.GetDescription(),
                ServiceAddress = historyCitation.ServiceAddress,
                Comments = historyCitation.Comments,
                CitationDate = historyCitation.CitationDate,
                ReturnDate = historyCitation.ReturnDate,
                FirstPublicationDate = historyCitation.FirstPublicationDate,
                SecondPublicationDate = historyCitation.SecondPublicationDate,
                Outcome = _mediator.Send(new GetServiceOutcomeTypesDropDownList.Request(serviceOutcomeType)).Result,
                OutcomeDate = historyCitation.OutcomeDate,
                IssueDate = historyCitation.IssueDate,
                DefendantId = defendant.Id,
                DefendantName = defendant.Name,
                HasPublicationDates = historyCitation.ServiceType == ServiceType.CitationByPublication,
                HasServiceParties = defendant.DefendantType != SuitDefendantType.Individual,
                HasSecretaryOfState = historyCitation.ServiceType == ServiceType.SecretaryOfState,
                IsDeactivated = isDeactivated,
                CanBeDeleted = !isDeactivated && !historyCitation.HasBeenServed,
                CaseId = suitCase.CaseId
            };

            var validations = _validationService.For<Citation, CitationModel>().GetValidations(citationModel);
            citationModel.Validation = new ValidationModel(validations);

            return citationModel;
        }

        protected override CitationModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CitationModel
                {
                    Alert = alert
                };
            }

            var citation = _mediator.GetCitation(request.CitationId); // checked

            return Convert(citation);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CitationModel>
        {
            public Request([NotNull] string citationId)
            {
                CitationId = citationId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(Citation))]
            public string CitationId { get; }
        }
    }
}