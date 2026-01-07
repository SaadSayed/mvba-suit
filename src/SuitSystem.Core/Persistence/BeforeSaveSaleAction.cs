using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Persistence
{
	public sealed class BeforeSaveSaleActionRequest : INotification
	{
		public Sale Sale { get; }
		public User User { get; }
		public DateTime CurrentDate { get; }

		public BeforeSaveSaleActionRequest(Sale sale, User user, DateTime currentDate)
		{
			Sale = sale;
			User = user;
			CurrentDate = currentDate;
		}
	}

	[UsedImplicitly]
	public sealed class AddSaleCreatedEvent : NotificationHandler<BeforeSaveSaleActionRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public AddSaleCreatedEvent(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public void Execute(Sale sale, User user, DateTime currentDate)
		{
			var saleEvent = new SaleEvent
			{
				CreateDate = currentDate,
				EventDate = currentDate,
				CreatedBy = user,
				Event = SaleEventType.SaleCreated,
				Document = DocumentType.None,
				Sale = sale
			};
			sale.SaleHistory.Add(saleEvent);
			_mediator.SaveToSqlServer(saleEvent);
		}

		// ReSharper disable once SuggestBaseTypeForParameter
		public bool IsMatch(Sale sale)
		{
			return sale.Id == 0;
		}

		protected override void Handle(BeforeSaveSaleActionRequest notification)
		{
			if (!IsMatch(notification.Sale))
			{
				return;
			}
			Execute(notification.Sale, notification.User, notification.CurrentDate);
		}
	}
}