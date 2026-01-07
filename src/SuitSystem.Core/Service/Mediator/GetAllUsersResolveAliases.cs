using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllUsersResolveAliases : RequestHandler<GetAllUsersResolveAliases.Request, List<User>>
	{

		private readonly IRepository _repository;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllUsersResolveAliases(
			IRepository repository, 
			IMediator mediator)
		{
			_repository = repository;
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<User>>
		{
			public Func<User, object> OrderBy { get; }
			public bool ResolveAliases { get; }
			public bool IgnoreCache { get; }

			public Request(Func<User, object> orderBy = null, bool resolveAliases = true, bool ignoreCache=false)
			{
				OrderBy = orderBy;
				ResolveAliases = resolveAliases;
				IgnoreCache = ignoreCache;
			}
		}

		protected override List<User> Handle(Request request)
		{
			var enumerable = GetUsers(request.IgnoreCache||!request.ResolveAliases);
			if (request.ResolveAliases)
			{
				enumerable = enumerable.Select(ResolveAlias).Distinct();
			}
			if (!(request.OrderBy is null))
			{
				enumerable = enumerable.OrderBy(request.OrderBy);
			}
			return enumerable.ToList();
		}

		private IEnumerable<User> GetUsers(bool ignoreCache)
		{
			if (ignoreCache)
			{
				return _repository.GetAll<User>()
						.Where(x => string.IsNullOrEmpty(x.Alias)) // don't show aliased users
					;
			}
			var userCache = nameof(UserCache)
				.TryGetFromSessionStorage(() => new UserCache(_repository.GetAll<User>(), null, hasAll: true));
			return userCache.ToList()
					.Where(x => string.IsNullOrEmpty(x.Alias)) // don't show aliased users
				;
		}

		private User ResolveAlias(User user)
		{
			if (user.Alias.IsNullOrEmpty(true))
			{
				return user;
			}

			return _mediator.Send(new ResolveUserAlias.Request(user)).Result;
		}
	}
}