using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class TractChangedFromSoldOrBidInTrustToSalePendingEvent : NotificationHandler<CreateSaleTractTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TractChangedFromSoldOrBidInTrustToSalePendingEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SaleEvent Execute(SaleTract saleTract, SaleTractModel2 saleTractSnapShotBeforeAction, User user, DateTime currentDate)
        {
            var tract = saleTract.Tract;
            var @case = tract.Case;

            var saleEvent = new SaleEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = saleTract.Status.SaleEventType,
                ReferenceId = tract.Id,
                Details = $"Tract {tract.AccountNumber} changed from {TractSaleStatus.GetFor(saleTractSnapShotBeforeAction.Status.SelectedValue?.Key).OrDefault().Description} to {saleTract.Status.Description}",
                Document = DocumentType.None,
                Sale = saleTract.Sale,
                LastActionMessage = $"Tract {tract.AccountNumber} changed from {TractSaleStatus.GetFor(saleTractSnapShotBeforeAction.Status.SelectedValue?.Key).OrDefault().Description} to {saleTract.Status.Description} in sale {saleTract.Sale.SearchName}",
                Tract = tract
            };
            saleTract.Sale.SaleHistory.Add(saleEvent);
            _mediator.SaveToSqlServer(saleEvent);

            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SuitCaseEventType.TractSalePending,
                ReferenceId = saleTract.Id,
                Details = saleTract.Sale.SearchName,
                Document = DocumentType.None,
                Case = @case
            };

            _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();

            return saleEvent;
        }

        private static bool ShouldExecuteEvent(SaleTract saleTract, SaleTractModel2 saleTractSnapShotBeforeAction)
        {
            return saleTract.Status == TractSaleStatus.SalePending && (saleTractSnapShotBeforeAction.Status.SelectedValue?.Key == TractSaleStatus.Sold.Key || saleTractSnapShotBeforeAction.Status.SelectedValue?.Key == TractSaleStatus.BidInTrust.Key) && saleTractSnapShotBeforeAction.Id > 0;
        }

        protected override void Handle(CreateSaleTractTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.SaleTract, notification.SaleTractSnapShotBeforeAction))
            {
                return;
            }

            var saleEvent = Execute(notification.SaleTract, notification.SaleTractSnapShotBeforeAction, notification.User, notification.CurrentDate);
            notification.SaleEvents.Add(saleEvent);
        }
    }
}