using System;
using System.Collections.Generic;
using System.Diagnostics;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    public sealed class CreateCaseTrackingEventRequest : INotification
    {
        [DebuggerStepThrough]
        public CreateCaseTrackingEventRequest(Case @case, SuitCaseModel caseSnapShotBeforeAction, User user, DateTime currentDate, IList<Action> actionsToPerformOnSaveSuccess, IList<CaseEvent> caseEvents)
        {
            Case = @case;
            CaseSnapShotBeforeAction = caseSnapShotBeforeAction;
            User = user;
            CurrentDate = currentDate;
            ActionsToPerformOnSaveSuccess = actionsToPerformOnSaveSuccess;
            CaseEvents = caseEvents;
        }

        public Case Case { get; }
        public SuitCaseModel CaseSnapShotBeforeAction { get; }
        public User User { get; }
        public DateTime CurrentDate { get; }
        public IList<Action> ActionsToPerformOnSaveSuccess { get; }
        public IList<CaseEvent> CaseEvents { get; }
    }
}