using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Events;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    [UsedImplicitly]
    public class TractPropertyAccountEventsUpdateHandler : ITractPropertyAccountEventsUpdateHandler
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TractPropertyAccountEventsUpdateHandler(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert AfterAction(int tractPropertyAccountId, TractPropertyAccountUpdateTrackerModel tractPropertyAccountUpdateTrackerModel, DomainEntityOperation operation)
        {
            var user = GetUser();
            if (operation == DomainEntityOperation.Save || operation == DomainEntityOperation.Reactivate)
            {
                var tractPropertyAccount = TryGetTractPropertyAccount(tractPropertyAccountId);
                var alert = AfterTractPropertyAccountSave(tractPropertyAccount, tractPropertyAccountUpdateTrackerModel, user);
                if (alert.IsError())
                {
                    return alert;
                }
            }

            if (operation == DomainEntityOperation.Delete)
            {
                var @case = _mediator.GetSuitCase(tractPropertyAccountUpdateTrackerModel.CaseEvent.Case.Id); // force re-fetch so we have a consistent transaction

                _mediator.Send(new AddEventToCaseHistory.Request(@case, tractPropertyAccountUpdateTrackerModel.CaseEvent)).Wait();
            }

            if (tractPropertyAccountUpdateTrackerModel.SuitLastActions.Any())
            {
                _mediator.Send(new QueueSuitCaseLastActionUpdate.Request(user.LoginName, tractPropertyAccountUpdateTrackerModel.SuitLastActions)).Wait();
            }

            return Alert.Empty();
        }

        public TractPropertyAccountUpdateTrackerModel BeforeAction(int tractPropertyAccountId, DomainEntityOperation operation)
        {
            var tractPropertyAccount = TryGetTractPropertyAccount(tractPropertyAccountId);
            if (operation == DomainEntityOperation.Delete)
            {
                return GetTractPropertyAccountUpdateTrackerModelForDelete(tractPropertyAccount);
            }

            return tractPropertyAccount is null 
                ? new TractPropertyAccountUpdateTrackerModel(new PropertyAccountModel()) 
                : new TractPropertyAccountUpdateTrackerModel(GetTractPropertyAccountSnapShot(tractPropertyAccount));
        }

        private Alert AfterTractPropertyAccountSave([CanBeNull] TractPropertyAccount tractPropertyAccount, TractPropertyAccountUpdateTrackerModel tractPropertyAccountUpdateTrackerModel, User user)
        {
            if (tractPropertyAccount is null)
            {
                return Alert.Empty();
            }

            var currentDate = GetCurrentDateTime();

            Alert alert;
            var caseEvents = new List<CaseEvent>();

            try
            {
                _mediator.Publish(new CreateTractPropertyAccountTrackingEventRequest(tractPropertyAccount, tractPropertyAccountUpdateTrackerModel.TractPropertyAccountSnapShot, user, currentDate, caseEvents)).Wait();
                alert = _mediator.SaveToSqlServer(tractPropertyAccount);
            }
            catch (Exception exception)
            {
                return Alert.Failure(exception.Message, 500);
            }

            if (caseEvents.Any() && alert.IsSuccess() && !(tractPropertyAccount.EnterprisePropertyAccountId is null))
            {
                foreach (var x in caseEvents)
                {
                    _mediator.SaveToSqlServer(x);
                    var suitLastAction = _mediator.Send(new GetSuitLastActionForTractPropertyAccountEvent.Request(tractPropertyAccount, x)).Result;
                    tractPropertyAccountUpdateTrackerModel.SuitLastActions.Add(suitLastAction);
                }
            }

            return Alert.Empty();
        }

        private DateTime GetCurrentDateTime()
        {
            return _mediator.CurrentDateTime();
        }

        private TractPropertyAccountUpdateTrackerModel GetTractPropertyAccountUpdateTrackerModelForDelete(TractPropertyAccount tractPropertyAccount)
        {
            var currentDate = GetCurrentDateTime();
            var user = GetUser();
            var @case = tractPropertyAccount.Tract.Case;

            var tractPropertyAccountSnapShot = GetTractPropertyAccountSnapShot(tractPropertyAccount);
            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SuitCaseEventType.TractRemovedFromCase,
                LastActionMessage = $"Property Account {tractPropertyAccount.AccountNumber} removed from Case {@case.GetCaseNumber()}",
                Document = DocumentType.None,
                Details = tractPropertyAccount.AccountNumber,
                ReferenceId = tractPropertyAccount.Id,
                Case = @case
            };
            var tractPropertyAccountUpdateTrackerModel = new TractPropertyAccountUpdateTrackerModel(tractPropertyAccountSnapShot)
            {
                CaseEvent = caseEvent
            };
            if (!(tractPropertyAccount.EnterprisePropertyAccountId is null))
            {
                var suitLastAction = _mediator.Send(new GetSuitLastActionForCaseTractPropertyAccountDeleteEvent.Request(tractPropertyAccount, caseEvent.CreatedBy, caseEvent.CreateDate, caseEvent.LastActionMessage)).Result;
                tractPropertyAccountUpdateTrackerModel.SuitLastActions.Add(suitLastAction);
            }

            return tractPropertyAccountUpdateTrackerModel;
        }

        [CanBeNull]
        private TractPropertyAccount TryGetTractPropertyAccount(int id)
        {
            if (id == 0)
            {
                return null;
            }

            try
            {
                return _mediator.TryGetTractPropertyAccount(id);
            }
            catch (Exception exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);
                return null;
            }
        }

        private static PropertyAccountModel GetTractPropertyAccountSnapShot(TractPropertyAccount tractPropertyAccount)
        {
            return new PropertyAccountModel
            {
                Id = tractPropertyAccount.Id,
                AccountNumber = tractPropertyAccount.AccountNumber,
                InActive = tractPropertyAccount.Inactive
            };
        }

        private User GetUser()
        {
            return _mediator.CurrentUser();
        }
    }
}