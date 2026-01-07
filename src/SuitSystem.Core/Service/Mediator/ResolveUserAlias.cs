using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class ResolveUserAlias : RequestHandler<ResolveUserAlias.Request, User>
	{
		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public ResolveUserAlias(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<User>
		{
			public User User { get; }

			public Request([CanBeNull] User user)
			{
				User = user;
			}
		}
		private User ResolveAlias(User user)
		{
			Dictionary<string, User> usersByLoginName = null;

			var seen = new HashSet<string>(); // prevents infinite loop
			// ReSharper disable once PossibleNullReferenceException
			while (!(user?.Alias is null) && !seen.Contains(user.Alias))
			{
				if (usersByLoginName is null)
				{
					usersByLoginName = _cachingRepository.GetAll<User>().ToDictionary(x => x.LoginName, x => x);
				}
				seen.Add(user.LoginName);
				user = usersByLoginName[user.Alias];
			}

			return user;
		}

		protected override User Handle(Request request)
		{
			return ResolveAlias(request.User);
		}
	}
}