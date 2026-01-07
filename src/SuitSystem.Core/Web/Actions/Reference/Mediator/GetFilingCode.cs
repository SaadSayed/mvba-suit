using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetFilingCode : RequestHandler<GetFilingCode.Request, EFileTexasFilingCodeConfiguration>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetFilingCode(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFileTexasFilingCodeConfiguration Get(CodeWithTypeModel codeModel, EFileTexasFilingType filingType, EFileTexasConfigurationType eFileTexasConfigurationType)
        {
            return new EFileTexasFilingCodeConfiguration
            {
                Code = codeModel.Code.Key,
                Name = codeModel.Code.Value,
                FilingType = filingType,
                CaseType = eFileTexasConfigurationType,
                LegalDocument = _mediator.GetLegalDocument(codeModel.LegalDocumentId),
                EFileTexasDocumentTypeCode = codeModel.DocumentType.Code.Key,
                EFileTexasDocumentTypeName = codeModel.DocumentType.Code.Value
            };
        }

        protected override EFileTexasFilingCodeConfiguration Handle(Request request)
        {
            return Get(request.CodeModel, request.FilingType, request.EFileTexasConfigurationType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasFilingCodeConfiguration>
        {
            public Request(CodeWithTypeModel codeModel, EFileTexasFilingType filingType, EFileTexasConfigurationType eFileTexasConfigurationType)
            {
                CodeModel = codeModel;
                FilingType = filingType;
                EFileTexasConfigurationType = eFileTexasConfigurationType;
            }

            public CodeWithTypeModel CodeModel { get; }
            public EFileTexasFilingType FilingType { get; }
            public EFileTexasConfigurationType EFileTexasConfigurationType { get; }
        }
    }
}