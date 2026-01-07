using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetWorkingSetById : RequestHandler<TryGetWorkingSetById.Request, WorkingSet>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetWorkingSetById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<WorkingSet>
		{
			public Request(int workingSetId)
			{
				WorkingSetId = workingSetId;
			}

			public int WorkingSetId { get; }
		}

        [CanBeNull]
        protected override WorkingSet Handle(Request request)
		{
			if (request.WorkingSetId <= 0)
			{
				return null;
			}
			return _repository
				.TryGet<WorkingSet>(request.WorkingSetId);
		}
	}
}