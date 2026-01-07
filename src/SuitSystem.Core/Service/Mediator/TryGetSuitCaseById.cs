using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCaseById : RequestHandler<TryGetSuitCaseById.Request, Case>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCaseById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override Case Handle(Request request)
        {
            if (request.CaseId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<Case>(request.CaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Case>
        {
            public Request(int caseId)
            {
                CaseId = caseId;
            }

            public int CaseId { get; }
        }
    }
}