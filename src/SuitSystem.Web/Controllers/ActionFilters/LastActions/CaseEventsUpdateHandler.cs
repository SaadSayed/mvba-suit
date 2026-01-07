using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Events;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    [UsedImplicitly]
    public class CaseEventsUpdateHandler : ICaseEventsUpdateHandler
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CaseEventsUpdateHandler(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert AfterAction(int caseId, CaseUpdateTrackerModel caseUpdateTrackerModel, DomainEntityOperation operation)
        {
            var user = GetUser();
            if (operation == DomainEntityOperation.Save || operation == DomainEntityOperation.Update || operation == DomainEntityOperation.CreateFromBatch || operation == DomainEntityOperation.Reactivate)
            {
                var alert = AfterCaseSave(caseId, caseUpdateTrackerModel, user);
                if (alert.IsError())
                {
                    return alert;
                }
            }

            if (caseUpdateTrackerModel.SuitLastActions.Any())
            {
                _mediator.Send(new QueueSuitCaseLastActionUpdate.Request(user.LoginName, caseUpdateTrackerModel.SuitLastActions)).Wait();
            }

            return Alert.Empty();
        }

        public CaseUpdateTrackerModel BeforeAction(int id, DomainEntityOperation operation, bool sendLastAction = true)
        {
            var @case = TryGetCase(id);
            if (operation == DomainEntityOperation.Delete)
            {
                return GetCaseUpdateTrackerModelForDelete(@case, sendLastAction);
            }

            return @case is null
                ? new CaseUpdateTrackerModel(new SuitCaseModel
                {
                    JudgmentType = ""
                })
                : new CaseUpdateTrackerModel(GetCaseSnapShot(@case));
        }

        private CaseUpdateTrackerModel GetCaseUpdateTrackerModelForDelete(Case @case, bool sendLastAction)
        {
            var currentDate = GetCurrentDateTime();
            var user = GetUser();

            var suitLastActions = new List<SuitLastAction>();
            if (sendLastAction)
            {
                suitLastActions = _mediator.Send(new GetSuitLastActionsForCaseTractDeleteEvent.Request(@case.Tracts, user, currentDate, $"Case deleted ({@case.GetCaseNumber()})")).Result
                    .ToList();
            }

            var caseSnapShot = GetCaseSnapShot(@case);
            return new CaseUpdateTrackerModel(caseSnapShot, suitLastActions);
        }

        private Alert AfterCaseSave(int caseId, CaseUpdateTrackerModel caseUpdateTrackerModel, User user)
        {
            var @case = TryGetCase(caseId); // force re-fetch so we have a consistent transaction

            if (@case is null)
            {
                return Alert.Empty();
            }

            var currentDate = GetCurrentDateTime();

            Alert alert;
            var caseEvents = new List<CaseEvent>();

            try
            {
                var actionsToPerformOnSaveSuccess = new List<Action>();
                _mediator.Publish(new CreateCaseTrackingEventRequest(@case, caseUpdateTrackerModel.CaseSnapShot, user, currentDate, actionsToPerformOnSaveSuccess, caseEvents)).Wait();
                alert = _mediator.SaveToSqlServer(@case);
                if (alert.IsSuccess() && actionsToPerformOnSaveSuccess.Any())
                {
                    actionsToPerformOnSaveSuccess.ForEach(x => x());
                }
            }
            catch (Exception exception)
            {
                return Alert.Failure(exception.Message, 500);
            }

            if (caseEvents.Any() && alert.IsSuccess())
            {
                foreach (var @event in caseEvents)
                {
                    _mediator.SaveToSqlServer(@event);
                    caseUpdateTrackerModel.SuitLastActions.AddRange(_mediator.Send(new GetSuitCaseLastActionsForCaseEvent.Request(@case, @event)).Result);
                }
            }

            if (!alert.IsSuccess())
            {
                alert = Alert.Failure($"Case {@case.GetCaseNumber()}: {alert.Text}");
            }

            return alert;
        }

        [CanBeNull]
        private Case TryGetCase(int id)
        {
            try
            {
                return _mediator.TryGetSuitCase(id);
            }
            catch (Exception exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);
                return null;
            }
        }

        private static SuitCaseModel GetCaseSnapShot(Case @case)
        {
            return new SuitCaseModel
            {
                Id = @case.Id,
                ControlNumber = @case.ControlNumber,
                CauseNumber = @case.CauseNumber,
                FileDate = @case.FileDate,
                JudgmentDate = @case.JudgmentDate,
                InActive = @case.Inactive,
                JudgmentType = @case.JudgmentType is null ? "" : @case.JudgmentType.Key
            };
        }

        private DateTime GetCurrentDateTime()
        {
            return _mediator.CurrentDateTime();
        }

        private User GetUser()
        {
            return _mediator.CurrentUser();
        }
    }
}