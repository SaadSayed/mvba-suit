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
    public sealed class GetLegalDocumentAngular : RequestHandler<GetLegalDocumentAngular.Request, LegalDocumentAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetLegalDocumentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private LegalDocumentAngularModel Edit(LegalDocument legalDocument)
        {
            var legalDocumentModel = _mediator.Send(new ConvertToLegalDocumentAngularModel.Request(legalDocument)).Result;
            return legalDocumentModel;
        }

        protected override LegalDocumentAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new LegalDocumentAngularModel
                {
                    Alert = alert
                };
            }

            var legalDocument = _mediator.GetLegalDocument(request.LegalDocumentId); // checked

            return Edit(legalDocument);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LegalDocumentAngularModel>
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