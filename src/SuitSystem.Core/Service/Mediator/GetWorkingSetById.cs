using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetWorkingSetById : RequestHandler<GetWorkingSetById.Request, WorkingSet>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetWorkingSetById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<WorkingSet>
		{
			public int WorkingSetId { get; }

			public Request(int workingSetId)
			{
				WorkingSetId = workingSetId;
			}
		}

		protected override WorkingSet Handle(Request request)
		{
			return _repository.Get<WorkingSet>(request.WorkingSetId);
		}
	}
}