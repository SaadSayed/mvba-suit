using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetLegalDocumentFilingCodesForCounty : RequestHandler<GetLegalDocumentFilingCodesForCounty.Request, List<FilingCodeModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetLegalDocumentFilingCodesForCounty(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private List<FilingCodeModel> GetCodes(LegalDocument legalDocument, EFileTexasConfigurationType eFileTexasConfigurationType)
        {
            var counties = _mediator.GetAllCounties();
            var filingCodes = new List<FilingCodeModel>();
            var eFileTexasFilingType = EFileTexasFilingType.Initial;
            foreach (var county in counties)
            {
                var selectedEFilingCodes = new SelectedEFilingCodes
                {
                    CountyId = county.Id,
                    LegalDocumentId = legalDocument.Id,
                    FilingType = eFileTexasFilingType.Key,
                    EFileTexasConfigurationType = eFileTexasConfigurationType.Key,
                    CourtCode = county.EFileTexasCourt.Code,
                    CaseCategoryCode = county.EFileTexasCaseCategory.Code
                };
                var caseType = county.EFileTexasConfigurations.FirstOrDefault(x => x.FilingType == eFileTexasFilingType && x.StateCourt is null && x.ConfigurationType == eFileTexasConfigurationType);
                if (caseType is null)
                {
                    continue;
                }

                selectedEFilingCodes.CaseTypeCode = eFileTexasConfigurationType == EFileTexasConfigurationType.TaxWarrantCaseType ? county.EFileTexasTaxWarrantCaseType.Code : county.EFileTexasSuitCaseType.Code;
                filingCodes.Add(_mediator.Send(new GetEFileTexasFilingCode.Request(selectedEFilingCodes)).Result);
            }

            return filingCodes;
        }

        protected override List<FilingCodeModel> Handle(Request request)
        {
            return GetCodes(request.LegalDocument, request.EFileTexasConfigurationType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<FilingCodeModel>>
        {
            public Request(LegalDocument legalDocument, EFileTexasConfigurationType eFileTexasConfigurationType)
            {
                LegalDocument = legalDocument;
                EFileTexasConfigurationType = eFileTexasConfigurationType;
            }

            public LegalDocument LegalDocument { get; }
            public EFileTexasConfigurationType EFileTexasConfigurationType { get; }
        }
    }
}