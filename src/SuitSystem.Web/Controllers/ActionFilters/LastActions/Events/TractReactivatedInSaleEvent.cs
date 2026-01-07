using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class TractReactivatedInSaleEvent : NotificationHandler<CreateSaleTractTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TractReactivatedInSaleEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SaleEvent Execute(SaleTract saleTract, User user, DateTime currentDate)
        {
            var tract = saleTract.Tract;
            var @case = tract.Case;

            var saleEvent = new SaleEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SaleEventType.TractReactivated,
                ReferenceId = tract.Id,
                Details = tract.AccountNumber,
                Document = DocumentType.None,
                Sale = saleTract.Sale,
                LastActionMessage = $"Tract {tract.AccountNumber} reactivated in sale {saleTract.Sale.SearchName}",
                Tract = tract
            };
            saleTract.Sale.SaleHistory.Add(saleEvent);
            _mediator.SaveToSqlServer(saleEvent);

            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SuitCaseEventType.TractReactivatedInSale,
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
            return saleTract.Status == TractSaleStatus.SalePending && saleTractSnapShotBeforeAction.Status.SelectedValue?.Key == TractSaleStatus.Withdrawn.Key && saleTractSnapShotBeforeAction.Id > 0;
        }

        protected override void Handle(CreateSaleTractTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.SaleTract, notification.SaleTractSnapShotBeforeAction))
            {
                return;
            }

            var saleEvent = Execute(notification.SaleTract, notification.User, notification.CurrentDate);
            notification.SaleEvents.Add(saleEvent);
        }
    }
}