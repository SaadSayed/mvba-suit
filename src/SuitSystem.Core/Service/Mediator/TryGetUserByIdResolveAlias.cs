using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetUserByIdResolveAlias : RequestHandler<TryGetUserByIdResolveAlias.Request, User>
    {

        private readonly ICachingRepository _cachingRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetUserByIdResolveAlias(
            ICachingRepository cachingRepository, 
            IMediator mediator)
        {
            _cachingRepository = cachingRepository;
            _mediator = mediator;
        }
        [System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<User>
        {
            public int UserId { get; }
            public bool ResolveAlias { get; }

            public Request(int userId, bool resolveAlias = true)
            {
                UserId = userId;
                ResolveAlias = resolveAlias;
            }
        }

        protected override User Handle(Request request)
        {
            var user = _cachingRepository.TryGetById<User>(request.UserId);
            if (request.ResolveAlias)
            {
                user = _mediator.Send(new ResolveUserAlias.Request(user)).Result;
            }
            return user;
        }
    }
}