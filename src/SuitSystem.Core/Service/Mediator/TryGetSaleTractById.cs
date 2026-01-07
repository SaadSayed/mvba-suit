using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSaleTractById : RequestHandler<TryGetSaleTractById.Request, SaleTract>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSaleTractById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override SaleTract Handle(Request request)
        {
            if (request.SaleTractId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<SaleTract>(request.SaleTractId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleTract>
        {
            public Request(int saleTractId)
            {
                SaleTractId = saleTractId;
            }

            public int SaleTractId { get; }
        }
    }
}