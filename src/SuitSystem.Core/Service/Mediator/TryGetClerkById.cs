using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetClerkById : RequestHandler<TryGetClerkById.Request, Clerk>
    {

        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetClerkById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        protected override Clerk Handle(Request request)
        {
            return _cachingRepository
                .TryGetById<Clerk>(request.ClerkId);
        }
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Clerk>
        {
            public Request(int clerkId)
            {
                ClerkId = clerkId;
            }

            public int ClerkId { get; }
        }
    }
}