using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCaseDefendantCitationById : RequestHandler<TryGetSuitCaseDefendantCitationById.Request, Citation>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCaseDefendantCitationById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override Citation Handle(Request request)
        {
            if (request.CitationId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<Citation>(request.CitationId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Citation>
        {
            public Request(int citationId)
            {
                CitationId = citationId;
            }

            public int CitationId { get; }
        }
    }
}