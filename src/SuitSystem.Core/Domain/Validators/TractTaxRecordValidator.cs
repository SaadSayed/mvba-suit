using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;

namespace SuitSystem.Core.Domain.Validators
{
	public sealed class ValidateTractTaxRecordRequest : INotification
	{
		public TractTaxRecord TractTaxRecord { get; }
		public Notification Notification { get; }

		public ValidateTractTaxRecordRequest(TractTaxRecord tractTaxRecord, Notification notification)
		{
			TractTaxRecord = tractTaxRecord;
			Notification = notification;
		}
	}

	[UsedImplicitly]
	public sealed class TractTaxRecordDelinquencyDateValidator : NotificationHandler<ValidateTractTaxRecordRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public TractTaxRecordDelinquencyDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public Notification Validate(TractTaxRecord tractTaxRecord)
		{
			return _mediator.Send(new ValidateNullableDate.Request(tractTaxRecord.DelinquencyDate, "Delinquency Date")).Result;
		}

		protected override void Handle(ValidateTractTaxRecordRequest notification)
		{
			notification.Notification.Add(Validate(notification.TractTaxRecord));
		}
	}

	[UsedImplicitly]
	public sealed class TractTaxRecordValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public TractTaxRecordValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void Validate(DomainEntity entity, Notification notification)
		{
			if (!(entity is TractTaxRecord tractTaxRecord))
			{
				return;
			}

			_mediator.Publish(new ValidateTractTaxRecordRequest(tractTaxRecord, notification)).Wait();
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity, notification.Notification);
		}
	}
}