using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAttorneyByEnterpriseId : RequestHandler<GetAttorneyByEnterpriseId.Request, Attorney>
	{
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAttorneyByEnterpriseId(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Attorney>
		{
			public Request(int attorneyEnterpriseId)
			{
				AttorneyEnterpriseId = attorneyEnterpriseId;
			}

			public int AttorneyEnterpriseId { get; }
		}

		protected override Attorney Handle(Request request)
		{
			return _repository.TryGet(new SuitSystem.Core.Domain.Query.GetAttorneyByEnterpriseId(request.AttorneyEnterpriseId));
		}
	}
}