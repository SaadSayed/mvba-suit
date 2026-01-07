using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCaseDefendantById : RequestHandler<TryGetSuitCaseDefendantById.Request, Defendant>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCaseDefendantById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override Defendant Handle(Request request)
        {
            if (request.DefendantId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<Defendant>(request.DefendantId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Defendant>
        {
            public Request(int defendantId)
            {
                DefendantId = defendantId;
            }

            public int DefendantId { get; }
        }
    }
}