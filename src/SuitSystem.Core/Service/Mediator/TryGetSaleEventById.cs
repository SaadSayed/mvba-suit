using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSaleEventById : RequestHandler<TryGetSaleEventById.Request, SaleEvent>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSaleEventById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override SaleEvent Handle(Request request)
        {
            if (request.SaleEventId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<SaleEvent>(request.SaleEventId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleEvent>
        {
            public Request(int saleEventId)
            {
                SaleEventId = saleEventId;
            }

            public int SaleEventId { get; }
        }
    }
}