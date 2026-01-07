using System;
using System.Collections.Generic;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class CreateTractPropertyAccountTrackingEventRequest : INotification
    {
        [DebuggerStepThrough]
        public CreateTractPropertyAccountTrackingEventRequest(TractPropertyAccount tractPropertyAccount, PropertyAccountModel tractPropertyAccountSnapShotBeforeAction, User user, DateTime currentDate, IList<CaseEvent> caseEvents)
        {
            TractPropertyAccount = tractPropertyAccount;
            TractPropertyAccountSnapShotBeforeAction = tractPropertyAccountSnapShotBeforeAction;
            User = user;
            CurrentDate = currentDate;
            CaseEvents = caseEvents;
        }

        public TractPropertyAccount TractPropertyAccount { get; }
        public PropertyAccountModel TractPropertyAccountSnapShotBeforeAction { get; }
        public User User { get; }
        public DateTime CurrentDate { get; }
        public IList<CaseEvent> CaseEvents { get; }
    }
}