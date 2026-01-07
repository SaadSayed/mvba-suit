using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCaseTractCoPlaintiffAmountById : RequestHandler<TryGetSuitCaseTractCoPlaintiffAmountById.Request, TractCoPlaintiffAmount>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCaseTractCoPlaintiffAmountById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override TractCoPlaintiffAmount Handle(Request request)
        {
            if (request.TractCoPlaintiffAmountId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<TractCoPlaintiffAmount>(request.TractCoPlaintiffAmountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TractCoPlaintiffAmount>
        {
            public Request(int tractCoPlaintiffAmountId)
            {
                TractCoPlaintiffAmountId = tractCoPlaintiffAmountId;
            }

            public int TractCoPlaintiffAmountId { get; }
        }
    }
}