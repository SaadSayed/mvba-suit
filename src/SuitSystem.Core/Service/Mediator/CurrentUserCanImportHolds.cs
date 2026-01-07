

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class CurrentUserCanImportHolds : RequestHandler<CurrentUserCanImportHolds.Request, bool>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CurrentUserCanImportHolds(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<bool>
		{
		}

		protected override bool Handle(Request request)
		{
			return Verify();
		}

		private bool Verify()
		{
			var canImportHolds = _mediator.CurrentUserPermissions().ToImportHolds;
			return canImportHolds;
		}
	}
}