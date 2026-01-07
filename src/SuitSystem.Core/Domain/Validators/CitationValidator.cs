using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;

namespace SuitSystem.Core.Domain.Validators
{
	public sealed class ValidateCitationRequest : INotification
	{
		public Citation Citation { get; }
		public Notification Notification { get; }

		public ValidateCitationRequest(Citation citation, Notification notification)
		{
			Citation = citation;
			Notification = notification;
		}
	}

	[UsedImplicitly]
	public sealed class CitationIssueDateValidator : NotificationHandler<ValidateCitationRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CitationIssueDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public Notification Validate(Citation citation)
		{
			return _mediator.Send(new ValidateNullableDate.Request(citation.IssueDate, "Issue Date")).Result;
		}

		protected override void Handle(ValidateCitationRequest notification)
		{
			notification.Notification.Add(Validate(notification.Citation));
		}
	}

	[UsedImplicitly]
	public sealed class CitationOutcomeDateValidator : NotificationHandler<ValidateCitationRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CitationOutcomeDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public Notification Validate(Citation citation)
		{
			return _mediator.Send(new ValidateNullableDate.Request(citation.OutcomeDate, "Outcome Date")).Result;
		}

		protected override void Handle(ValidateCitationRequest notification)
		{
			notification.Notification.Add(Validate(notification.Citation));
		}
	}

	[UsedImplicitly]
	public sealed class CitationReturnDateValidator : NotificationHandler<ValidateCitationRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CitationReturnDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public Notification Validate(Citation citation)
		{
			return _mediator.Send(new ValidateNullableDate.Request(citation.ReturnDate, "Return Date")).Result;
		}

		protected override void Handle(ValidateCitationRequest notification)
		{
			notification.Notification.Add(Validate(notification.Citation));
		}
	}

	[UsedImplicitly]
	public sealed class CitationFirstPublicationDateValidator : NotificationHandler<ValidateCitationRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CitationFirstPublicationDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public Notification Validate(Citation citation)
		{
			return _mediator.Send(new ValidateNullableDate.Request(citation.FirstPublicationDate, "1st Pub Date")).Result;
		}

		protected override void Handle(ValidateCitationRequest notification)
		{
			notification.Notification.Add(Validate(notification.Citation));
		}
	}

	[UsedImplicitly]
	public sealed class CitationSecondPublicationDateValidator : NotificationHandler<ValidateCitationRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CitationSecondPublicationDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public Notification Validate(Citation citation)
		{
			return _mediator.Send(new ValidateNullableDate.Request(citation.SecondPublicationDate, "2nd Pub Date")).Result;
		}

		protected override void Handle(ValidateCitationRequest notification)
		{
			notification.Notification.Add(Validate(notification.Citation));
		}
	}

	[UsedImplicitly]
	public sealed class CitationValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CitationValidator(IMediator mediator)
		{
			_mediator = mediator;
		}

        private void Validate(DomainEntity entity, Notification notification)
		{
			if (!(entity is Citation citation))
			{
				return;
			}

			_mediator.Publish(new ValidateCitationRequest(citation, notification)).Wait();
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity, notification.Notification);
		}
	}
}