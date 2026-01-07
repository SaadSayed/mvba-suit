using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetCommonCoPlaintiffById : RequestHandler<TryGetCommonCoPlaintiffById.Request, CommonCoPlaintiff>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCommonCoPlaintiffById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override CommonCoPlaintiff Handle(Request request)
        {
            if (request.CommonCoPlaintiffId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<CommonCoPlaintiff>(request.CommonCoPlaintiffId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonCoPlaintiff>
        {
            public Request(int commonCoPlaintiffId)
            {
                CommonCoPlaintiffId = commonCoPlaintiffId;
            }

            public int CommonCoPlaintiffId { get; }
        }
    }
}