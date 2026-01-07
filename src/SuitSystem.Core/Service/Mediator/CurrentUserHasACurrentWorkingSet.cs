using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class CurrentUserHasACurrentWorkingSet : RequestHandler<CurrentUserHasACurrentWorkingSet.Request, Notification>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CurrentUserHasACurrentWorkingSet(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Notification>
		{

		}

		protected override Notification Handle(Request request)
		{
			return HasACurrentWorkingSet();
		}

		private Notification HasACurrentWorkingSet()
		{
			var hasAnyActiveWorkingSet = !(_mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber().FirstOrDefault(x => x.IsCurrent) is null);
			if (hasAnyActiveWorkingSet)
			{
				return Notification.Empty;
			}
			var message = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber().Any()
				? "You don't have an Active (green) working set, please choose an Active working set before trying to add this case to the working set"
				: "Please create a working set before adding this case to the working set";

			return Notification.ErrorFor(message);
		}

	}
}