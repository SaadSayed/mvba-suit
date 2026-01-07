using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetUserByEnterpriseId : RequestHandler<TryGetUserByEnterpriseId.Request, User>
	{
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetUserByEnterpriseId(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<User>
		{
			public Request(int userEnterpriseId)
			{
				UserEnterpriseId = userEnterpriseId;
			}

			public int UserEnterpriseId { get; }
		}

		protected override User Handle(Request request)
		{
			return _repository.TryGet(new Domain.Query.GetUserByEnterpriseId(request.UserEnterpriseId));
		}
	}
}