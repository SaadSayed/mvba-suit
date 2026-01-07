using System;
using System.Collections.Generic;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyTractTrackingEventRequest : INotification
    {
        [DebuggerStepThrough]
        public CreateBankruptcyTractTrackingEventRequest(BankruptcyTract tract, BankruptcyTractModel bankruptcyTractSnapShotBeforeAction, User user, DateTime currentDate, IList<BankruptcyCaseEvent> bankruptcyCaseEvents)
        {
            BankruptcyTract = tract;
            BankruptcyTractSnapShotBeforeAction = bankruptcyTractSnapShotBeforeAction;
            User = user;
            CurrentDate = currentDate;
            BankruptcyCaseEvents = bankruptcyCaseEvents;
        }

        public User User { get; }
        public DateTime CurrentDate { get; }
        public IList<BankruptcyCaseEvent> BankruptcyCaseEvents { get; }
        public BankruptcyTract BankruptcyTract { get; }
        public BankruptcyTractModel BankruptcyTractSnapShotBeforeAction { get; }
    }
}