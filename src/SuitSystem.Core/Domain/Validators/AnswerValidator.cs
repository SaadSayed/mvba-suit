using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;

namespace SuitSystem.Core.Domain.Validators
{
	public sealed class ValidateAnswerRequest : INotification
	{
		public Answer Answer { get; }
		public Notification Notification { get; }

		public ValidateAnswerRequest(Answer answer, Notification notification)
		{
			Answer = answer;
			Notification = notification;
		}
	}

	[UsedImplicitly]
	public sealed class AnswerDateValidator : NotificationHandler<ValidateAnswerRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public AnswerDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private Notification Validate(Answer answer)
		{
			return _mediator.Send(new ValidateNullableDate.Request(answer.AnswerDate, "Answer Date")).Result;
		}

		protected override void Handle(ValidateAnswerRequest notification)
		{
			notification.Notification.Add(Validate(notification.Answer));
		}
	}

	[UsedImplicitly]
	public sealed class AnswerValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public AnswerValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void Validate(DomainEntity entity, Notification notification)
		{
			if (!(entity is Answer answer))
			{
				return;
			}

			_mediator.Publish(new ValidateAnswerRequest(answer, notification)).Wait();
		}

		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity, notification.Notification);
		}
	}
}