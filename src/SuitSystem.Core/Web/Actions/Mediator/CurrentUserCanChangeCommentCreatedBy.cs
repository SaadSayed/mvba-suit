using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class CurrentUserCanChangeCommentCreatedBy : RequestHandler<CurrentUserCanChangeCommentCreatedBy.Request, bool>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CurrentUserCanChangeCommentCreatedBy(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<bool>
		{
			[NotNull]
			public User User { get; }

			public Request([NotNull] User user)
			{
				User = user;
			}
		}

		protected override bool Handle(Request request)
		{
			return Verify(request.User);
		}

		private bool Verify(User userWhoWroteTheComment)
		{
			var canChangeOthersComments = _mediator.CurrentUserPermissions().ToChangeOthersComments;
			if (canChangeOthersComments)
			{
				return true;
			}

			var currentUser = _mediator.CurrentUser();
			if (currentUser == userWhoWroteTheComment)
			{
				return true;
			}

			var authorAlias = _mediator.Send(new ResolveUserAlias.Request(userWhoWroteTheComment)).Result;
			return authorAlias == currentUser;
		}
	}
}