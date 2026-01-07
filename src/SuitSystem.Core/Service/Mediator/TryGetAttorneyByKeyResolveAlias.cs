using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetAttorneyByKeyResolveAlias : RequestHandler<TryGetAttorneyByKeyResolveAlias.Request, Attorney>
	{

		private readonly ICachingRepository _cachingRepository;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetAttorneyByKeyResolveAlias(
			ICachingRepository cachingRepository,
			IMediator mediator)
		{
			_cachingRepository = cachingRepository;
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Attorney>
		{
			public bool ResolveAlias { get; }
			public string AttorneyKey { get; }

			public Request(string attorneyKey, bool resolveAlias=true)
			{
				ResolveAlias = resolveAlias;
				AttorneyKey = attorneyKey?.ToLower();
			}
		}

		protected override Attorney Handle(Request request)
		{
			return LoadAttorney(request.AttorneyKey, request.ResolveAlias);
		}

        [CanBeNull]
        private Attorney LoadAttorney(string attorneyKey, bool resolveAlias)
		{
			if (attorneyKey.IsNullOrEmpty(true))
			{
				return null;
			}

			var result = _cachingRepository.TryGetByKey<Attorney>(attorneyKey);
			if (result is null || resolveAlias)
			{
				var user = _cachingRepository.TryGetByKey<User>(attorneyKey);
				if (!(user?.Alias is null))
				{
					user = _mediator.Send(new ResolveUserAlias.Request(user)).Result;
					result = _cachingRepository.TryGetByKey<Attorney>(user.Key);
				}
			}

			return result;
		}
	}

	[UsedImplicitly]
	public sealed class TryGetUserByAlias : RequestHandler<TryGetUserByAlias.Request, User>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetUserByAlias(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<User>
		{
			public Request(string alias)
			{
				Alias = alias?.ToLower();
			}

			public string Alias { get; }
		}

		protected override User Handle(Request request)
		{
			return LoadUser(request.Alias);
		}

        [CanBeNull]
        private User LoadUser(string alias)
		{
			if (alias.IsNullOrEmpty(true))
			{
				return null;
			}

			var result = _repository.TryGet(new GetUserByAlias(alias));
			return result;
		}
	}
}