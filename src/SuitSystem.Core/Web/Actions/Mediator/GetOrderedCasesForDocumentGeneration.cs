using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetOrderedCasesForDocumentGeneration : RequestHandler<GetOrderedCasesForDocumentGeneration.Request, List<OrderedCaseModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetOrderedCasesForDocumentGeneration(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<OrderedCaseModel> Get(IEnumerable<Case> orderedCases, ICollection<DocumentType> documentTypes)
        {
            var militaryServiceRequested = documentTypes.Any(y => y == DocumentType.MilitaryServiceAffidavit);
            return orderedCases.Select(x => GetOrderedCaseModel(documentTypes, x, militaryServiceRequested)).ToList();
        }

        private OrderedCaseModel GetOrderedCaseModel(ICollection<DocumentType> documentTypes, Case x, bool militaryServiceRequested)
        {
            var defendants = x.ActiveDefendants.OrderBy(y => y.DisplayOrderNumber).ToList();
            var @case = new OrderedCaseModel
            {
                Id = x.Id,
                CaseDetails = x.GetCaseDetails(),
                AdLitemAttorney = _mediator.Send(new GetAdLitemAttorney.Request(x)).Result?.Name,
                CtaTracts = INeedForDocumentType<INeedSelectedTractsForCTASchedule>(documentTypes) ? x.ActiveTracts.Select(tract => tract.AccountNumber).Join("; ") : "None",
                Defendants = INeedForDocumentType<INeedDefendantsToDismissOrRelease>(documentTypes) ? x.ActiveDefendants.Select(defendant => defendant.Name).Join("; ") : "None",
                DefendantAttorneys = INeedForDocumentType<INeedDefendantAttorneys>(documentTypes) ? _mediator.Send(new GetDefendantAttorneys.Request(x)).Result.Select(attorney => attorney.Name).Join("; ") : "None",
                Tracts = INeedForDocumentType<INeedTractsToDismissOrRelease>(documentTypes) ? x.ActiveTracts.Select(tract => tract.AccountNumber).Join("; ") : "None",
                CitationsFor = INeedForDocumentType<INeedSelectedDefendantsForCitation>(documentTypes) ? GetDefendantText(DocumentType.GetDefendantsForCitationsFrom, defendants) : "None",
                CitationsByPostingFor = INeedForDocumentType<INeedSelectedDefendantsForCitationByPosting>(documentTypes) ? GetDefendantText(DocumentType.GetDefendantsForCitationsByPostingFrom, defendants) : "None",
                CitationsByPublicationFor = INeedForDocumentType<INeedSelectedDefendantsForCitationByPublication>(documentTypes) ? GetDefendantText(DocumentType.GetDefendantsForCitationsByPublicationFrom, defendants) : "None",
                NonMvbaClientAttorneys = INeedForDocumentType<INeedNonMvbaClientAttorneys>(documentTypes) ? _mediator.Send(new GetNonMvbaClientAttorneys.Request(x)).Result.Select(attorney => attorney.Name).Join("; ") : "None",
                LisPendensFor = documentTypes.Contains(DocumentType.LisPendens) && DocumentTypeTractsForTemplateType.GetTractsForLisPendensFrom(x.ActiveTracts).Any()
                    ? DocumentTypeTractsForTemplateType.GetTractsForLisPendensFrom(x.ActiveTracts).Select(tract => $"{tract.AccountNumber}: {tract.LegalDescription}").Join("; ")
                    : "None",
                Rule106Defendants = INeedForDocumentType<INeedSelectedDefendantsForRule106MotionAndOrder>(documentTypes) ? GetDefendantText(DocumentType.GetDefendantsForRule106From, defendants) : "None",
                MilitaryServiceAffidavitDefendants = GetDefendantList(militaryServiceRequested ? DocumentType.GetDefendantsForMilitaryServiceAffidavit(x.ActiveDefendants) : Array.Empty<Defendant>(), ""),
                PetitionAmendNumber = x.PetitionAmendNumber,
                InterventionAmendNumber = x.InterventionAmendNumber,
                HasPetitionAmendNumber = false,
                HasInterventionAmendNumber = false
            };
            return @case;
        }

        public static bool INeedForDocumentType<TNeedInterface>(IEnumerable<DocumentType> documentTypes)
            where TNeedInterface : ITemplateDataMappingStep
        {
            var types = documentTypes.Where(x => x.TemplateDataMappingSteps.Any(y => typeof(TNeedInterface) == y)).ToList();
            return types.Any();
        }

        private static string GetDefendantText(Func<IEnumerable<Defendant>, IEnumerable<Defendant>> func, IList<Defendant> defendants)
        {
            return defendants.Any() ? func(defendants).Select(y => y.Name).Join("; ") : "None";
        }

        private static string GetDefendantList(IEnumerable<Defendant> defendants, string message)
        {
            var localDefendants = defendants.ToList();
            return localDefendants.Any()
                ? localDefendants.OrderBy(y => y.DisplayOrderNumber).Select(defendant => defendant.Name).Join("; ")
                : message;
        }

        protected override List<OrderedCaseModel> Handle(Request request)
        {
            return Get(request.OrderedCases, request.DocumentTypes);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<OrderedCaseModel>>
        {
            public Request(List<Case> orderedCases, List<DocumentType> documentTypes)
            {
                OrderedCases = orderedCases;
                DocumentTypes = documentTypes;
            }

            public List<Case> OrderedCases { get; }
            public List<DocumentType> DocumentTypes { get; }
        }
    }
}