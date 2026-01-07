using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSaleById : RequestHandler<TryGetSaleById.Request, Sale>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSaleById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override Sale Handle(Request request)
        {
            if (request.SaleId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<Sale>(request.SaleId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Sale>
        {
            public Request(int saleId)
            {
                SaleId = saleId;
            }

            public int SaleId { get; }
        }
    }
}