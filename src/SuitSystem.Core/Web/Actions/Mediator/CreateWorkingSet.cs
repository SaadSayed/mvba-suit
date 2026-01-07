using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{

	[UsedImplicitly]
	public sealed class CreateWorkingSet : RequestHandler<CreateWorkingSet.Request, WorkingSet>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CreateWorkingSet(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<WorkingSet>
		{
			public Request(IWorkingSetContainer container, string name)
			{
				Container = container;
				Name = name;
			}

			public IWorkingSetContainer Container { get; }
			public string Name { get; }
		}

		protected override WorkingSet Handle(Request request)
		{
			return Exec(
				request.Container,
				request.Name);
		}

		private WorkingSet Exec(IWorkingSetContainer container, string name)
		{
			var workingSet = new WorkingSet
			{
				WorkingSetType = container.WorkingSetType,
				ReferenceId = container.Id,
				Name = name,
				Owner = _mediator.CurrentUser()
			};
			return workingSet;
		}

	}
}