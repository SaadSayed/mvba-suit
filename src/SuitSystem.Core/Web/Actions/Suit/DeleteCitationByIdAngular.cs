using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteCitationByIdAngular : RequestHandler<DeleteCitationByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteCitationByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(Citation citation)
        {
            var defendant = citation.Defendant;

            var notification = _saveService.Delete<Citation>(citation.Id);
            if (notification.IsSuccess())
            {
                defendant.CitationHistory.Remove(citation);
                _mediator.SaveToSqlServer(defendant);
            }
            var alert = notification.BuildAlert<Citation>(Operation.Delete);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var citation = _mediator.GetCitation(request.CitationId); // checked

            return Delete(citation);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string citationId)
            {
                CitationId = citationId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Citation))]
            public string CitationId { get; }
        }
    }
}