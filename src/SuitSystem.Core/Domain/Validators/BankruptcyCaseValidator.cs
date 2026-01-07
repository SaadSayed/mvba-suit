using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;

namespace SuitSystem.Core.Domain.Validators
{
	public sealed class ValidateBankruptcyCaseRequest : INotification
	{
		public BankruptcyCase BankruptcyCase { get; }
		public Notification Notification { get; }

		public ValidateBankruptcyCaseRequest(BankruptcyCase @case, Notification notification)
		{
			BankruptcyCase = @case;
			Notification = notification;
		}
	}

	[UsedImplicitly]
	public sealed class BankruptcyCaseFileDateValidator : NotificationHandler<ValidateBankruptcyCaseRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public BankruptcyCaseFileDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(BankruptcyCase @case)
		{
			return _mediator.Send(new ValidateNullableDate.Request(@case.DateFiled, "Date Filed")).Result;
		}

		protected override void Handle(ValidateBankruptcyCaseRequest notification)
		{
			notification.Notification.Add(Validate(notification.BankruptcyCase));
		}
	}

	[UsedImplicitly]
	public sealed class BankruptcyCaseConversionDateValidator : NotificationHandler<ValidateBankruptcyCaseRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public BankruptcyCaseConversionDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(BankruptcyCase @case)
		{
			return _mediator.Send(new ValidateNullableDate.Request(@case.ChapterConversionDate, "Conversion Date")).Result;
		}

		protected override void Handle(ValidateBankruptcyCaseRequest notification)
		{
			notification.Notification.Add(Validate(notification.BankruptcyCase));
		}
	}

	[UsedImplicitly]
	public sealed class BankruptcyCaseStatusDateValidator : NotificationHandler<ValidateBankruptcyCaseRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public BankruptcyCaseStatusDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(BankruptcyCase @case)
		{
			return _mediator.Send(new ValidateNullableDate.Request(@case.StatusDate, "Status Date")).Result;
		}

		protected override void Handle(ValidateBankruptcyCaseRequest notification)
		{
			notification.Notification.Add(Validate(notification.BankruptcyCase));
		}
	}

	[UsedImplicitly]
	public sealed class BankruptcyCaseValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public BankruptcyCaseValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void Validate(DomainEntity entity, Notification notification)
		{
			if (!(entity is BankruptcyCase @case))
			{
				return;
			}

			_mediator.Publish(new ValidateBankruptcyCaseRequest(@case, notification)).Wait();
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity, notification.Notification);
		}
	}
}