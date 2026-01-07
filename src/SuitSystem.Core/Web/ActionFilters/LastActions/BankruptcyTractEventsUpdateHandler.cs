using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.ActionFilters.LastActions.Events;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.ActionFilters.LastActions
{
    public interface IBankruptcyTractEventsUpdateHandler
    {
        Alert AfterAction(int bankruptcyTractId, BankruptcyTractUpdateTrackerModel bankruptcyTractUpdateTrackerModel, DomainEntityOperation operation);
        BankruptcyTractUpdateTrackerModel BeforeAction(int bankruptcyTractId, DomainEntityOperation operation);
    }


    [UsedImplicitly]
    public class BankruptcyTractEventsUpdateHandler : IBankruptcyTractEventsUpdateHandler
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyTractEventsUpdateHandler(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert AfterAction(int bankruptcyTractId, BankruptcyTractUpdateTrackerModel bankruptcyTractUpdateTrackerModel, DomainEntityOperation operation)
        {
            var user = GetUser();
            if (operation == DomainEntityOperation.Save || operation == DomainEntityOperation.Deactivate || operation == DomainEntityOperation.Reactivate)
            {
                var bankruptcyTract = TryGetBankruptcyTract(bankruptcyTractId);
                var alert = AfterBankruptcyTractSave(bankruptcyTract, bankruptcyTractUpdateTrackerModel, user);
                if (alert.IsError())
                {
                    return alert;
                }
            }

            if (operation == DomainEntityOperation.Delete)
            {
                var @case = _mediator.GetBankruptcyCase(bankruptcyTractUpdateTrackerModel.BankruptcyCaseEvent.BankruptcyCase.Id); // force re-fetch so we have a consistent transaction

                @case.BankruptcyCaseHistory.Add(bankruptcyTractUpdateTrackerModel.BankruptcyCaseEvent);
                _mediator.SaveToSqlServer(@case);
            }

            if (bankruptcyTractUpdateTrackerModel.BankruptcyLastActions.Any())
            {
                _mediator.Send(new QueueBankruptcyLastActionUpdate.Request(user.LoginName, bankruptcyTractUpdateTrackerModel.BankruptcyLastActions)).Wait();
            }

            return Alert.Empty();
        }

        public BankruptcyTractUpdateTrackerModel BeforeAction(int bankruptcyTractId, DomainEntityOperation operation)
        {
            var tract = TryGetBankruptcyTract(bankruptcyTractId);
            if (!(tract is null) && operation == DomainEntityOperation.Delete)
            {
                return GetBankruptcyTractUpdateTrackerModelForDelete(tract);
            }

            return tract is null 
                ? new BankruptcyTractUpdateTrackerModel(new BankruptcyTractModel()) 
                : new BankruptcyTractUpdateTrackerModel(GetBankruptcyTractSnapShot(tract));
        }

        private BankruptcyTractUpdateTrackerModel GetBankruptcyTractUpdateTrackerModelForDelete(BankruptcyTract bankruptcyTract)
        {
            var currentDate = GetCurrentDateTime();
            var user = GetUser();
            var bankruptcyTractSnapShot = GetBankruptcyTractSnapShot(bankruptcyTract);
            var bankruptcyCaseEvent = new BankruptcyCaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = BankruptcyCaseEventType.TractRemoved,
                LastActionMessage = $"Tract {bankruptcyTract.AccountNumber} removed from Bankruptcy Case {bankruptcyTract.BankruptcyCase.CaseNumber}",
                Document = DocumentType.None,
                Details = bankruptcyTract.AccountNumber,
                ReferenceId = bankruptcyTract.Id,
                BankruptcyCase = bankruptcyTract.BankruptcyCase
            };
            var bankruptcyTractUpdateTrackerModel = new BankruptcyTractUpdateTrackerModel(bankruptcyTractSnapShot)
            {
                BankruptcyCaseEvent = bankruptcyCaseEvent,
                BankruptcyLastActions = _mediator
                    .Send(new CreateDeleteBankruptcyTractsLastActions.Request(new[] { bankruptcyTract }, bankruptcyCaseEvent.CreatedBy, bankruptcyCaseEvent.CreateDate, bankruptcyCaseEvent.LastActionMessage)).Result
                    .ToList()
            };
            return bankruptcyTractUpdateTrackerModel;
        }

        private Alert AfterBankruptcyTractSave([CanBeNull] BankruptcyTract bankruptcyTract, BankruptcyTractUpdateTrackerModel bankruptcyTractUpdateTrackerModel, User user)
        {
            if (bankruptcyTract is null)
            {
                return Alert.Empty();
            }

            var currentDate = GetCurrentDateTime();

            Alert alert;
            var bankruptcyCaseEvents = new List<BankruptcyCaseEvent>();

            try
            {
                _mediator.Publish(new CreateBankruptcyTractTrackingEventRequest(bankruptcyTract, bankruptcyTractUpdateTrackerModel.BankruptcyTractSnapShot, user, currentDate, bankruptcyCaseEvents)).Wait();
                alert = _mediator.SaveToSqlServer(bankruptcyTract);
            }
            catch (Exception exception)
            {
                return Alert.Failure(exception.Message, 500);
            }

            if (bankruptcyCaseEvents.Any() && alert.IsSuccess())
            {
                bankruptcyCaseEvents.ForEach(x => { bankruptcyTractUpdateTrackerModel.BankruptcyLastActions.AddRange(_mediator.Send(new ConvertBankruptcyTractEventToBankruptcyLastAction.Request(bankruptcyTract, x)).Result); });
            }

            return Alert.Empty();
        }

        [CanBeNull]
        private BankruptcyTract TryGetBankruptcyTract(int id)
        {
            if (id == 0)
            {
                return null;
            }

            try
            {
                return _mediator.GetBankruptcyTract(id);
            }
            catch (Exception exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);
                return null;
            }
        }

        private static BankruptcyTractModel GetBankruptcyTractSnapShot(BankruptcyTract tract)
        {
            return new BankruptcyTractModel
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