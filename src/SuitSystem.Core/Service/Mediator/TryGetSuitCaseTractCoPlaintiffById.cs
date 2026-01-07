using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCaseTractCoPlaintiffById : RequestHandler<TryGetSuitCaseTractCoPlaintiffById.Request, TractCoPlaintiff>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCaseTractCoPlaintiffById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override TractCoPlaintiff Handle(Request request)
        {
            if (request.TractCoPlaintiffId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<TractCoPlaintiff>(request.TractCoPlaintiffId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TractCoPlaintiff>
        {
            public Request(int tractCoPlaintiffId)
            {
                TractCoPlaintiffId = tractCoPlaintiffId;
            }

            public int TractCoPlaintiffId { get; }
        }
    }
}