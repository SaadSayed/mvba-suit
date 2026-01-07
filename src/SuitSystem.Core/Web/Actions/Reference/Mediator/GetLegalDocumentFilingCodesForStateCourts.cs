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
    public sealed class GetLegalDocumentFilingCodesForStateCourts : RequestHandler<GetLegalDocumentFilingCodesForStateCourts.Request, List<FilingCodeModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetLegalDocumentFilingCodesForStateCourts(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private List<FilingCodeModel> GetCodes(LegalDocument legalDocument, EFileTexasConfigurationType eFileTexasConfigurationType)
        {
            var stateCourts = _mediator.GetAllStateCourts();
            var filingCodes = new List<FilingCodeModel>();
            var eFileTexasFilingType = EFileTexasFilingType.Subsequent;
            foreach (var stateCourt in stateCourts)
            {
                foreach (var county in stateCourt.Counties)
                {
                    var selectedEFilingCodes = new SelectedEFilingCodes
                    {
                        StateCourtId = stateCourt.Id,
                        CountyId = county.Id,
                        LegalDocumentId = legalDocument.Id,
                        FilingType = eFileTexasFilingType.Key,
                        EFileTexasConfigurationType = eFileTexasConfigurationType.Key,
                        CourtCode = stateCourt.EFileTexasCourt(county)?.Code,
                        CaseCategoryCode = stateCourt.EFileTexasCaseCategory(county)?.Code
                    };
                    var caseType = stateCourt.EFileTexasConfigurations.FirstOrDefault(x => x.FilingType == eFileTexasFilingType && x.County == county && x.ConfigurationType == eFileTexasConfigurationType);
                    if (caseType is null)
                    {
                        continue;
                    }

                    selectedEFilingCodes.CaseTypeCode = eFileTexasConfigurationType == EFileTexasConfigurationType.TaxWarrantCaseType 
                        ? stateCourt.EFileTexasTaxWarrantCaseType(county)?.Code 
                        : stateCourt.EFileTexasSuitCaseType(county)?.Code;
                    filingCodes.Add(_mediator.Send(new GetEFileTexasFilingCode.Request(selectedEFilingCodes)).Result);
                }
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