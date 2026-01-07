using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ConfigureLegalDocumentFilingCodesAngular : RequestHandler<ConfigureLegalDocumentFilingCodesAngular.Request, LegalDocumentConfigureModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConfigureLegalDocumentFilingCodesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private LegalDocumentConfigureModel Configure(LegalDocument legalDocument, EFileTexasFilingType filingType)
        {
            var legalDocumentConfigureModel = new LegalDocumentConfigureModel
            {
                Id = legalDocument.Id,
                Name = legalDocument.Name,
                DocumentType = GetDocumentTypesDropDownList.GetItem(legalDocument.DocumentType).ToKeyValue(),
                FilingType = GetEFileTexasFilingTypesDropDownList.GetItem(filingType).ToKeyValue(),
                IsSubsequent = filingType == EFileTexasFilingType.Subsequent || filingType == EFileTexasFilingType.Both
            };
            if (!legalDocumentConfigureModel.IsSubsequent)
            {
                legalDocumentConfigureModel.SuitFilingCodes = _mediator.Send(new GetLegalDocumentFilingCodesForCounty.Request(legalDocument, EFileTexasConfigurationType.SuitCaseType)).Result;
                legalDocumentConfigureModel.TaxWarrantFilingCodes = _mediator.Send(new GetLegalDocumentFilingCodesForCounty.Request(legalDocument, EFileTexasConfigurationType.TaxWarrantCaseType)).Result;
            }
            else
            {
                legalDocumentConfigureModel.SuitFilingCodes = _mediator.Send(new GetLegalDocumentFilingCodesForStateCourts.Request(legalDocument, EFileTexasConfigurationType.SuitCaseType)).Result;
                legalDocumentConfigureModel.TaxWarrantFilingCodes = _mediator.Send(new GetLegalDocumentFilingCodesForStateCourts.Request(legalDocument, EFileTexasConfigurationType.TaxWarrantCaseType)).Result;
            }

            return legalDocumentConfigureModel;
        }

        protected override LegalDocumentConfigureModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new LegalDocumentConfigureModel
                {
                    Alert = alert
                };
            }

            var legalDocument = _mediator.GetLegalDocument(request.LegalDocumentId); // checked

            EFileTexasFilingType filingType;
            if (!string.IsNullOrEmpty(request.FilingTypeKey))
            {
                filingType = EFileTexasFilingType.GetFor(request.FilingTypeKey); // checked
            }
            else
            {
                filingType = EFileTexasFilingType.GetDefault();
            }

            return Configure(legalDocument, filingType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LegalDocumentConfigureModel>
        {
            public Request([NotNull] string legalDocumentId, [CanBeNull] string filingTypeKey)
            {
                LegalDocumentId = legalDocumentId;
                FilingTypeKey = filingTypeKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(LegalDocument))]
            public string LegalDocumentId { get; }
            [TsNull, CanBeNull, ValidationType(typeof(EFileTexasFilingType))]
            public string FilingTypeKey { get; }
        }
    }
}