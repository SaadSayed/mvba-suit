using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetCommonDefendantById : RequestHandler<TryGetCommonDefendantById.Request, CommonDefendant>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCommonDefendantById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override CommonDefendant Handle(Request request)
        {
            if (request.CommonDefendantId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<CommonDefendant>(request.CommonDefendantId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonDefendant>
        {
            public Request(int commonDefendantId)
            {
                CommonDefendantId = commonDefendantId;
            }

            public int CommonDefendantId { get; }
        }
    }
}