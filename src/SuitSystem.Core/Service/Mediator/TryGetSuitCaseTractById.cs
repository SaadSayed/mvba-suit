using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCaseTractById : RequestHandler<TryGetSuitCaseTractById.Request, Tract>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCaseTractById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override Tract Handle(Request request)
        {
            if (request.TractId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<Tract>(request.TractId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tract>
        {
            public Request(int tractId)
            {
                TractId = tractId;
            }

            public int TractId { get; }
        }
    }
}