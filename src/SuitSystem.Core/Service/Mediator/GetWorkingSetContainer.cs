using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetWorkingSetContainer : RequestHandler<GetWorkingSetContainer.Request, IWorkingSetContainer>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetWorkingSetContainer(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		protected override IWorkingSetContainer Handle(Request request)
		{
			return Exec(
				request.WorkingSetType,
				request.WorkingSetId);
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IWorkingSetContainer>
		{
			public Request(WorkingSetType workingSetType, int workingSetId)
			{
				WorkingSetType = workingSetType;
				WorkingSetId = workingSetId;
			}

			public WorkingSetType WorkingSetType { get; }
			public int WorkingSetId { get; }
		}

		public IWorkingSetContainer Exec(WorkingSetType workingSetType, int workingSetId)
		{
            return workingSetType?.GetWorkingSetContainer(_mediator, workingSetId);
		}

	}
}