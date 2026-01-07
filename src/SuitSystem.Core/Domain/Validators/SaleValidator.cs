using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Domain.Validators
{

	public sealed class ValidateSaleRequest : INotification
	{
		public Sale Sale { get; }
		public Notification Notification { get; }

		public ValidateSaleRequest(Sale sale, Notification notification)
		{
			Sale = sale;
			Notification = notification;
		}
	}
	
	[UsedImplicitly]
	public sealed class CasesInSaleShouldBeFromSameCounty : NotificationHandler<ValidateSaleRequest>
	{
		private static Notification Validate(Sale sale)
		{
			if (sale.Cases.Select(x => x.Case.FilingCounty).Any(x => x != sale.County))
			{
				return Notification.ErrorFor("All cases in a sale must be filed in the same county. You can only add {0} county cases to this sale.", sale.County.Name);
			}
			return Notification.Empty;
		}

		protected override void Handle(ValidateSaleRequest notification)
		{
			notification.Notification.Add(Validate(notification.Sale));
		}
	}

	[UsedImplicitly]
	public sealed class SaleFirstPublicationDateValidator : NotificationHandler<ValidateSaleRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SaleFirstPublicationDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(Sale sale)
		{
			return _mediator.Send(new ValidateNullableDate.Request(sale.PublicationDate1, "1st Publication Date")).Result;
		}

		protected override void Handle(ValidateSaleRequest notification)
		{
			notification.Notification.Add(Validate(notification.Sale));
		}
	}

	[UsedImplicitly]
	public sealed class SaleDateValidator : NotificationHandler<ValidateSaleRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SaleDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(Sale sale)
		{
			return _mediator.Send(new ValidateNullableDate.Request(sale.SaleDate, "Sale Date")).Result;
		}

		protected override void Handle(ValidateSaleRequest notification)
		{
			notification.Notification.Add(Validate(notification.Sale));
		}
	}

	[UsedImplicitly]
	public sealed class SaleIssueDateValidator : NotificationHandler<ValidateSaleRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SaleIssueDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(Sale sale)
		{
			return _mediator.Send(new ValidateDate.Request(sale.IssueYear, sale.IssueMonth, sale.IssueDay, "Issue Date")).Result;
		}

		protected override void Handle(ValidateSaleRequest notification)
		{
			notification.Notification.Add(Validate(notification.Sale));
		}
	}

	[UsedImplicitly]
	public sealed class SaleReturnDateValidator : NotificationHandler<ValidateSaleRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SaleReturnDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(Sale sale)
		{
			return _mediator.Send(new ValidateDate.Request(sale.ReturnYear, sale.ReturnMonth, sale.ReturnDay, "Return Date")).Result;
		}

		protected override void Handle(ValidateSaleRequest notification)
		{
			notification.Notification.Add(Validate(notification.Sale));
		}
	}

	[UsedImplicitly]
	public sealed class SaleSecondPublicationDateValidator : NotificationHandler<ValidateSaleRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SaleSecondPublicationDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(Sale sale)
		{
			return _mediator.Send(new ValidateNullableDate.Request(sale.PublicationDate2, "2nd Publication Date")).Result;
		}

		protected override void Handle(ValidateSaleRequest notification)
		{
			notification.Notification.Add(Validate(notification.Sale));
		}
	}

	[UsedImplicitly]
	public sealed class SaleThirdPublicationDateValidator : NotificationHandler<ValidateSaleRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SaleThirdPublicationDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(Sale sale)
		{
			return _mediator.Send(new ValidateNullableDate.Request(sale.PublicationDate3, "3rd Publication Date")).Result;
		}

		protected override void Handle(ValidateSaleRequest notification)
		{
			notification.Notification.Add(Validate(notification.Sale));
		}
	}

	[UsedImplicitly]
	public sealed class SaleValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SaleValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public void Validate(DomainEntity entity, Notification notification)
		{
			if (!(entity is Sale sale))
			{
				return;
			}

			_mediator.Publish(new ValidateSaleRequest(sale, notification)).Wait();
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity, notification.Notification);
		}
	}
}