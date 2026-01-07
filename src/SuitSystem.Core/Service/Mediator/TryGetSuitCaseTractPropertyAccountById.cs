using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCaseTractPropertyAccountById : RequestHandler<TryGetSuitCaseTractPropertyAccountById.Request, TractPropertyAccount>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCaseTractPropertyAccountById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override TractPropertyAccount Handle(Request request)
        {
            if (request.TractPropertyAccountId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<TractPropertyAccount>(request.TractPropertyAccountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TractPropertyAccount>
        {
            public Request(int tractPropertyAccountId)
            {
                TractPropertyAccountId = tractPropertyAccountId;
            }

            public int TractPropertyAccountId { get; }
        }
    }
}