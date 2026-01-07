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
    public sealed class CreateBankruptcyPropertyAccountTrackingEventRequest : INotification
    {
        [DebuggerStepThrough]
        public CreateBankruptcyPropertyAccountTrackingEventRequest(BankruptcyPropertyAccount bankruptcyPropertyAccount, PropertyAccountModel bankruptcyPropertyAccountSnapShotBeforeAction, User user, DateTime currentDate, IList<BankruptcyCaseEvent> bankruptcyCaseEvents)
        {
            BankruptcyPropertyAccount = bankruptcyPropertyAccount;
            BankruptcyPropertyAccountSnapShotBeforeAction = bankruptcyPropertyAccountSnapShotBeforeAction;
            User = user;
            CurrentDate = currentDate;
            BankruptcyCaseEvents = bankruptcyCaseEvents;
        }

        public BankruptcyPropertyAccount BankruptcyPropertyAccount { get; }
        public PropertyAccountModel BankruptcyPropertyAccountSnapShotBeforeAction { get; }
        public User User { get; }
        public DateTime CurrentDate { get; }
        public IList<BankruptcyCaseEvent> BankruptcyCaseEvents { get; }
    }
}