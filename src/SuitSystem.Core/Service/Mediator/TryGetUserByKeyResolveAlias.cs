using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetUserByKeyResolveAlias : RequestHandler<TryGetUserByKeyResolveAlias.Request, User>
	{

		private readonly ICachingRepository _cachingRepository;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetUserByKeyResolveAlias(
			ICachingRepository cachingRepository, 
			IMediator mediator)
		{
			_cachingRepository = cachingRepository;
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<User>
		{
			public string UserKey { get; }
			public bool ResolveAlias { get; }

			public Request(string userKey, bool resolveAlias = true)
			{
				UserKey = userKey;
				ResolveAlias = resolveAlias;
			}
		}

		protected override User Handle(Request request)
		{
			var user = request.ResolveAlias 
				? _mediator.Send(new ResolveUserAlias.Request(_cachingRepository.TryGetByKey<User>(request.UserKey))).Result 
				: _cachingRepository.TryGetByKey<User>(request.UserKey);

			return user;
		}
	}
}