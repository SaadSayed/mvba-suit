using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCaseCaseEventById : RequestHandler<TryGetSuitCaseCaseEventById.Request, CaseEvent>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCaseCaseEventById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override CaseEvent Handle(Request request)
        {
            if (request.CaseEventId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<CaseEvent>(request.CaseEventId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CaseEvent>
        {
            public Request(int caseEventId)
            {
                CaseEventId = caseEventId;
            }

            public int CaseEventId { get; }
        }
    }
}