using System;
using System.Collections.Generic;
using System.Diagnostics;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    public sealed class CreateSaleTractTrackingEventRequest : INotification
    {
        [DebuggerStepThrough]
        public CreateSaleTractTrackingEventRequest(SaleTract saleTract, SaleTractModel2 saleTractSnapShotBeforeAction, User user, DateTime currentDate, IList<SaleEvent> saleEvents)
        {
            SaleTract = saleTract;
            SaleTractSnapShotBeforeAction = saleTractSnapShotBeforeAction;
            User = user;
            CurrentDate = currentDate;
            SaleEvents = saleEvents;
        }

        public SaleTract SaleTract { get; }
        public SaleTractModel2 SaleTractSnapShotBeforeAction { get; }
        public User User { get; }
        public DateTime CurrentDate { get; }
        public IList<SaleEvent> SaleEvents { get; }
    }
}