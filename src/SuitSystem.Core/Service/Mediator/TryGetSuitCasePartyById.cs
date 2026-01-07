using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCasePartyById : RequestHandler<TryGetSuitCasePartyById.Request, Party>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCasePartyById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override Party Handle(Request request)
        {
            if (request.PartyId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<Party>(request.PartyId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Party>
        {
            public Request(int partyId)
            {
                PartyId = partyId;
            }

            public int PartyId { get; }
        }
    }
}