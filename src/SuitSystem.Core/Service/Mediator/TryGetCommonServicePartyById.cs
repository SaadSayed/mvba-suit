using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetCommonServicePartyById : RequestHandler<TryGetCommonServicePartyById.Request, CommonServiceParty>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCommonServicePartyById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override CommonServiceParty Handle(Request request)
        {
            if (request.CommonServicePartyId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<CommonServiceParty>(request.CommonServicePartyId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonServiceParty>
        {
            public Request(int commonServicePartyId)
            {
                CommonServicePartyId = commonServicePartyId;
            }

            public int CommonServicePartyId { get; }
        }
    }
}