using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{

	[UsedImplicitly]
	public sealed class GetCurrentWorkingSet : RequestHandler<GetCurrentWorkingSet.Request, WorkingSet>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCurrentWorkingSet(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<WorkingSet>
		{
			public User User { get; }

			public Request(User user = null)
			{
				User = user;
			}
		}

		protected override WorkingSet Handle(Request request)
		{
			return Exec(request.User);
		}

		private WorkingSet Exec([CanBeNull] User owner)
		{
			return _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber(owner).FirstOrDefault(x => x.IsCurrent) ?? new WorkingSet();
		}
	}
}