using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetCaseSetById : RequestHandler<TryGetCaseSetById.Request, CaseSet>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCaseSetById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override CaseSet Handle(Request request)
        {
            if (request.CaseSetId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<CaseSet>(request.CaseSetId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CaseSet>
        {
            public Request(int caseSetId)
            {
                CaseSetId = caseSetId;
            }

            public int CaseSetId { get; }
        }
    }
}