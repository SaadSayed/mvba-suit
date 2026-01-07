using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class GetUserAliases : RequestHandler<GetUserAliases.Request, HashSet<string>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetUserAliases(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<HashSet<string>>
		{
			public string LoginName { get; }
			public int? UserId { get; }

			public Request(int userId)
			{
				UserId = userId;
			}

			public Request(string loginName)
			{
				LoginName = loginName;
			}
		}

		protected override HashSet<string> Handle(Request request)
		{
			var user = request.UserId.HasValue
				? _mediator.GetUserAndResolveAlias(request.UserId.Value)
				: _mediator.TryGetUserAndResolveAlias(request.LoginName);

			// we start with the final person in the alias chain, if any
			return GetAliases(user);
		}

		private HashSet<string> GetAliases([CanBeNull] User user)
		{
			if (user is null)
			{
				return new HashSet<string>();
			}

			var allAliasedUsers = _mediator.Send(new GetAllUsersResolveAliases.Request(resolveAliases:false)).Result.Where(x=>!(x.Alias is null)).ToList();
			var seen = new HashSet<string>();
			var queue = new Queue<string>();
			queue.Enqueue(user.Alias);
			// work backward to find everyone that points to the final person directly or indirectly
			while (queue.Any())
			{
				var next = queue.Dequeue();
				if (!seen.Add(next))
				{
					continue;
				}

                var matches = allAliasedUsers.Where(x => x.Alias == next).ToList();
				if (!matches.Any())
				{
					continue;
				}

				foreach (var person in matches)
				{
					queue.Enqueue(person.LoginName);
				}
			}

			return seen;
		}
	}
}