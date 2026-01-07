using System;
using System.Collections.Generic;
using System.Diagnostics;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.ActionFilters.LastActions.Events
{
    public sealed class CreateSuitCaseTractTrackingEventRequest : INotification
    {
        [DebuggerStepThrough]
        public CreateSuitCaseTractTrackingEventRequest(Tract tract, TractModel tractSnapShotBeforeAction, User user, DateTime currentDate, IList<CaseEvent> caseEvents)
        {
            Tract = tract;
            TractSnapShotBeforeAction = tractSnapShotBeforeAction;
            User = user;
            CurrentDate = currentDate;
            CaseEvents = caseEvents;
        }

        public Tract Tract { get; }
        public TractModel TractSnapShotBeforeAction { get; }
        public User User { get; }
        public DateTime CurrentDate { get; }
        public IList<CaseEvent> CaseEvents { get; }
    }
}