using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetCoPlaintiffTypeById : RequestHandler<TryGetCoPlaintiffTypeById.Request, CoPlaintiffType>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCoPlaintiffTypeById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override CoPlaintiffType Handle(Request request)
        {
            if (request.CoPlaintiffTypeId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<CoPlaintiffType>(request.CoPlaintiffTypeId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CoPlaintiffType>
        {
            public Request(int coPlaintiffTypeId)
            {
                CoPlaintiffTypeId = coPlaintiffTypeId;
            }

            public int CoPlaintiffTypeId { get; }
        }
    }
}