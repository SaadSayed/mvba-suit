using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.ActionFilters.LastActions.Events;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    [UsedImplicitly]
    public class TractEventsUpdateHandler : ITractEventsUpdateHandler
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TractEventsUpdateHandler(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert AfterAction(int tractId, TractUpdateTrackerModel tractUpdateTrackerModel, DomainEntityOperation operation)
        {
            var user = GetUser();
            if (operation == DomainEntityOperation.Save || operation == DomainEntityOperation.Reactivate)
            {
                var tract = TryGetTract(tractId);
                var alert = AfterTractSave(tract, tractUpdateTrackerModel, user);
                if (alert.IsError())
                {
                    return alert;
                }
            }

            if (operation == DomainEntityOperation.Delete)
            {
                var @case = _mediator.GetSuitCase(tractUpdateTrackerModel.CaseEvent.Case.Id); // force re-fetch so we have a consistent transaction
                _mediator.Send(new AddEventToCaseHistory.Request(@case, tractUpdateTrackerModel.CaseEvent)).Wait();
            }

            if (tractUpdateTrackerModel.SuitLastActions.Any())
            {
                _mediator.Send(new QueueSuitCaseLastActionUpdate.Request(user.LoginName, tractUpdateTrackerModel.SuitLastActions)).Wait();
            }

            return Alert.Empty();
        }

        public TractUpdateTrackerModel BeforeAction(int tractId, DomainEntityOperation operation)
        {
            var tract = TryGetTract(tractId);
            if (operation == DomainEntityOperation.Delete)
            {
                return GetTractUpdateTrackerModelForDelete(tract);
            }

            return tract is null 
                ? new TractUpdateTrackerModel(new TractModel()) 
                : new TractUpdateTrackerModel(GetTractSnapShot(tract));
        }

        private TractUpdateTrackerModel GetTractUpdateTrackerModelForDelete(Tract tract)
        {
            var currentDate = GetCurrentDateTime();
            var user = GetUser();
            var tractSnapShot = GetTractSnapShot(tract);
            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SuitCaseEventType.TractRemovedFromCase,
                LastActionMessage = $"Tract {tract.AccountNumber} removed from Case {tract.Case.GetCaseNumber()}",
                Document = DocumentType.None,
                Details = tract.AccountNumber,
                ReferenceId = tract.Id,
                Case = tract.Case
            };
            var tractUpdateTrackerModel = new TractUpdateTrackerModel(tractSnapShot)
            {
                CaseEvent = caseEvent,
                SuitLastActions = _mediator.Send(new GetSuitLastActionsForCaseTractDeleteEvent.Request(new[] { tract }, caseEvent.CreatedBy, caseEvent.CreateDate, caseEvent.LastActionMessage)).Result
                    .ToList()
            };

            return tractUpdateTrackerModel;
        }

        private Alert AfterTractSave([CanBeNull] Tract tract, TractUpdateTrackerModel tractUpdateTrackerModel, User user)
        {
            if (tract is null)
            {
                return Alert.Empty();
            }

            var currentDate = GetCurrentDateTime();

            Notification notification;
            var caseEvents = new List<CaseEvent>();

            try
            {
                _mediator.Publish(new CreateSuitCaseTractTrackingEventRequest(tract, tractUpdateTrackerModel.TractSnapShot, user, currentDate, caseEvents)).Wait();
                notification = _mediator.SaveToSqlServer(tract).ToNotification();
            }
            catch (Exception exception)
            {
                return Alert.Failure(exception.Message, 500);
            }

            if (caseEvents.Any() && notification.IsValid)
            {
                foreach (var @event in caseEvents)
                {
                    tract.Case.CaseHistory.Add(@event);
                    // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                    if (@event.Case is null)
                    {
                        continue; // event is duplicate
                    }
                    _mediator.SaveToSqlServer(@event);
                    tractUpdateTrackerModel.SuitLastActions.AddRange(_mediator.Send(new GetSuitLastActionsForCaseTractEvent.Request(tract, @event)).Result);
                }
            }

            return Alert.Empty();
        }

        [CanBeNull]
        private Tract TryGetTract(int id)
        {
            if (id == 0)
            {
                return null;
            }

            try
            {
                return _mediator.TryGetTract(id);
            }
            catch (Exception exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);
                return null;
            }
        }

        private static TractModel GetTractSnapShot(Tract tract)
        {
            return new TractModel
            {
                Id = tract.Id,
                AccountNumber = tract.AccountNumber,
                InActive = tract.Inactive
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