using System;
using System.Collections.Generic;
using System.Diagnostics;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.ActionFilters.LastActions.Events
{
    public sealed class CreateBankruptcyCaseTrackingEventRequest : INotification
    {
        [DebuggerStepThrough]
        public CreateBankruptcyCaseTrackingEventRequest(BankruptcyCase bankruptcyCase, BankruptcyCaseEditAngularModel bankruptcyCaseSnapShotBeforeAction, User user, DateTime currentDate, IList<BankruptcyCaseEvent> bankruptcyCaseEvents)
        {
            BankruptcyCase = bankruptcyCase;
            BankruptcyCaseSnapShotBeforeAction = bankruptcyCaseSnapShotBeforeAction;
            User = user;
            CurrentDate = currentDate;
            BankruptcyCaseEvents = bankruptcyCaseEvents;
        }

        public BankruptcyCase BankruptcyCase { get; }
        public BankruptcyCaseEditAngularModel BankruptcyCaseSnapShotBeforeAction { get; }
        public User User { get; }
        public DateTime CurrentDate { get; }
        public IList<BankruptcyCaseEvent> BankruptcyCaseEvents { get; }
    }
}