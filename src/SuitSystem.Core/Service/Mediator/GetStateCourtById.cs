using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetStateCourtById : RequestHandler<GetStateCourtById.Request, StateCourt>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetStateCourtById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        protected override StateCourt Handle(Request request)
        {
            return _cachingRepository
                .GetById<StateCourt>(request.StateCourtId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<StateCourt>
        {
            public Request(int stateCourtId)
            {
                StateCourtId = stateCourtId;
            }

            public int StateCourtId { get; }
        }
    }
}