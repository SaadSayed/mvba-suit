using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;

namespace SuitSystem.Core.Domain.Validators
{
	public sealed class ValidateTractPropertyAccountRequest : INotification
	{
		public TractPropertyAccount TractPropertyAccount { get; }
		public Notification Notification { get; }

		public ValidateTractPropertyAccountRequest(TractPropertyAccount tractPropertyAccount, Notification notification)
		{
			TractPropertyAccount = tractPropertyAccount;
			Notification = notification;
		}
	}

	[UsedImplicitly]
	public sealed class AccountTypeCannotBeNullValidator : NotificationHandler<ValidateTractPropertyAccountRequest>
	{
		private static Notification Validate(TractPropertyAccount tractPropertyAccount)
		{
			if (tractPropertyAccount.AccountType is null)
			{
				return Notification.ErrorFor("Please select a Property Type");
			}
			return Notification.Empty;
		}

		protected override void Handle(ValidateTractPropertyAccountRequest notification)
		{
			notification.Notification.Add(Validate(notification.TractPropertyAccount));
		}
	}

	[UsedImplicitly]
	public sealed class PropertyAccountValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public PropertyAccountValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void Validate(DomainEntity entity, Notification notification)
		{
			if (!(entity is TractPropertyAccount propertyAccount))
			{
				return;
			}

			_mediator.Publish(new ValidateTractPropertyAccountRequest(propertyAccount, notification)).Wait();
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity, notification.Notification);
		}
	}
}