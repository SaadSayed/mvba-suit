using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
	public sealed class GetAllActiveUsers : RequestHandler<GetAllActiveUsers.Request, List<User>>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllActiveUsers(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<User>>
		{
			public Func<User, object> OrderBy { get; }

			/// <summary>
			/// </summary>
			/// <param name="orderBy">defaults to DisplayName</param>
			public Request(Func<User, object> orderBy = null)
			{
				OrderBy = orderBy;
			}
		}

		protected override List<User> Handle(Request request)
		{
			var enumerable = GetActiveUsers();
			if (!(request.OrderBy is null))
			{
				enumerable = enumerable.OrderBy(request.OrderBy);
			}
			return enumerable.ToList();
		}

		private IEnumerable<User> GetActiveUsers()
		{
			return _repository
				.GetAll<User>()
				.Where(x=>x.Active)
				.OrderBy(x=>x.DisplayName)
				.Where(x => x.Alias is null);
		}
	}
}