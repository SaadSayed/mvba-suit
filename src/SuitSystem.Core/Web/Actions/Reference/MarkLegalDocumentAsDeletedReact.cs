using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class MarkLegalDocumentAsDeletedReact : RequestHandler<MarkLegalDocumentAsDeletedReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MarkLegalDocumentAsDeletedReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(LegalDocument legalDocument)
        {
            legalDocument.Inactive = true;
            var notification = _mediator.SaveToSqlServer(legalDocument);
            var alert = notification.BuildAlert<LegalDocument>(Operation.Delete);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var legalDocument = _mediator.GetLegalDocument(request.LegalDocumentId); // checked

            return Delete(legalDocument);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string legalDocumentId)
            {
                LegalDocumentId = legalDocumentId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(LegalDocument), FieldValidationType.DomainTypeId)]
            public string LegalDocumentId { get; }
        }
    }
}