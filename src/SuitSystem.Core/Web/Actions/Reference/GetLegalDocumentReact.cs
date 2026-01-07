using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetLegalDocumentReact : RequestHandler<GetLegalDocumentReact.Request, ReactResponseModel<LegalDocumentReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetLegalDocumentReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private LegalDocumentReactModel Get(LegalDocument legalDocument)
        {
            var legalDocumentModel = _mediator.Send(new ConvertToLegalDocumentReactModel.Request(legalDocument)).Result;
            return legalDocumentModel;
        }

        protected override ReactResponseModel<LegalDocumentReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<LegalDocumentReactModel>
                {
                    Alert = alert
                };
            }

            var legalDocument = _mediator.GetLegalDocument(request.LegalDocumentId); // checked

            return new ReactResponseModel<LegalDocumentReactModel>(Get(legalDocument), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<LegalDocumentReactModel>>
        {
            public Request([NotNull] string legalDocumentId)
            {
                LegalDocumentId = legalDocumentId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(LegalDocument))]
            public string LegalDocumentId { get; }
        }
    }
}