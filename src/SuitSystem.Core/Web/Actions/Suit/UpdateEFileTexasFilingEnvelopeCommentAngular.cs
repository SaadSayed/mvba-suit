using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UpdateEFileTexasFilingEnvelopeCommentAngular : RequestHandler<UpdateEFileTexasFilingEnvelopeCommentAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateEFileTexasFilingEnvelopeCommentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(EFileTexasDocumentFiling filing, string requestReason)
        {
            filing.FilingSubmissionComment = requestReason;
            var result = _mediator.SaveToSqlServer(filing);
            return result.ToAlert("Comment was saved");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var eFileTexasDocumentFiling = _mediator.GetEFileTexasDocumentFiling(request.Id); // checked

            return Update(eFileTexasDocumentFiling, request.Reason);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasDocumentFiling))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Reason { get; set; } = "";
        }
    }
}