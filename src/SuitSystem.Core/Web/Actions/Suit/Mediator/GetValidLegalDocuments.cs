using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetValidLegalDocuments : RequestHandler<GetValidLegalDocuments.Request, IEnumerable<LegalDocument>>
    {
        public static IEnumerable<LegalDocument> Get(Case @case, string eFileTexasDocumentTypeCode)
        {
            var isSuitCaseType = @case.SuitType == SuitType.Suit || @case.SuitType == SuitType.Intervention;
            var isTaxWarrantCaseType = @case.SuitType == SuitType.TaxWarrant;
            IEnumerable<EFileTexasFilingCodeConfiguration> eFileTexasFilingCodeConfigurations;
            if (@case.IsInitialFiling && !(@case.FilingCounty is null))
            {
                eFileTexasFilingCodeConfigurations = @case.FilingCounty.EFileTexasFilingCodeConfigurations
                    .Where(x => x.LegalDocument.FilingType == EFileTexasFilingType.Initial || x.LegalDocument.FilingType == EFileTexasFilingType.Both);
            }
            else if (!@case.IsInitialFiling && !(@case.FilingCourt is null))
            {
                eFileTexasFilingCodeConfigurations = @case.FilingCourt.EFileTexasFilingCodeConfigurations
                    .Where(x => x.County == @case.FilingCounty)
                    .Where(x => x.LegalDocument.FilingType == EFileTexasFilingType.Subsequent || x.LegalDocument.FilingType == EFileTexasFilingType.Both);
            }
            else
            {
                eFileTexasFilingCodeConfigurations = new List<EFileTexasFilingCodeConfiguration>();
            }

            var legalDocuments = eFileTexasFilingCodeConfigurations
                .Where(x => x.EFileTexasFilingComponents.Any(y => y.Code == eFileTexasDocumentTypeCode))
                .Select(x => x.LegalDocument)
                .Where(x => x.ShouldBeDisplayed(isSuitCaseType, isTaxWarrantCaseType))
                .Distinct()
                .ToList();
            return legalDocuments;
        }

        protected override IEnumerable<LegalDocument> Handle(Request request)
        {
            return Get(request.Case, request.DocumentTypeCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<LegalDocument>>
        {
            public Request(Case @case, string documentTypeCode)
            {
                Case = @case;
                DocumentTypeCode = documentTypeCode;
            }

            public Case Case { get; }
            public string DocumentTypeCode { get; }
        }
    }
}