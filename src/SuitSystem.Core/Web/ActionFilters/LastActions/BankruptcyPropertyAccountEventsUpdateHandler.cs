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
    public interface IBankruptcyPropertyAccountEventsUpdateHandler
    {
        Alert AfterAction(int bankruptcyPropertyAccountId, BankruptcyPropertyAccountUpdateTrackerModel bankruptcyPropertyAccountUpdateTrackerModel, DomainEntityOperation operation);
        BankruptcyPropertyAccountUpdateTrackerModel BeforeAction(int bankruptcyPropertyAccountId, DomainEntityOperation operation);
    }

    [UsedImplicitly]
    public class BankruptcyPropertyAccountEventsUpdateHandler : IBankruptcyPropertyAccountEventsUpdateHandler
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyPropertyAccountEventsUpdateHandler(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert AfterAction(int bankruptcyPropertyAccountId, BankruptcyPropertyAccountUpdateTrackerModel bankruptcyPropertyAccountUpdateTrackerModel, DomainEntityOperation operation)
        {
            var user = GetUser();
            if (operation == DomainEntityOperation.Save || operation == DomainEntityOperation.Deactivate || operation == DomainEntityOperation.Reactivate)
            {
                var bankruptcyPropertyAccount = TryGetBankruptcyPropertyAccount(bankruptcyPropertyAccountId);
                var alert = AfterBankruptcyPropertyAccountSave(bankruptcyPropertyAccount, bankruptcyPropertyAccountUpdateTrackerModel, user);
                if (alert.IsError())
                {
                    return alert;
                }
            }

            if (operation == DomainEntityOperation.Delete)
            {
                var @case = _mediator.GetBankruptcyCase(bankruptcyPropertyAccountUpdateTrackerModel.BankruptcyCaseEvent.BankruptcyCase.Id); // force re-fetch so we have a consistent transaction

                @case.BankruptcyCaseHistory.Add(bankruptcyPropertyAccountUpdateTrackerModel.BankruptcyCaseEvent);
                _mediator.SaveToSqlServer(@case);
            }

            if (bankruptcyPropertyAccountUpdateTrackerModel.BankruptcyLastActions.Any())
            {
                _mediator.Send(new QueueBankruptcyLastActionUpdate.Request(user.LoginName, bankruptcyPropertyAccountUpdateTrackerModel.BankruptcyLastActions)).Wait();
            }

            return Alert.Empty();
        }

        public BankruptcyPropertyAccountUpdateTrackerModel BeforeAction(int bankruptcyPropertyAccountId, DomainEntityOperation operation)
        {
            var bankruptcyPropertyAccount = TryGetBankruptcyPropertyAccount(bankruptcyPropertyAccountId);

            if (operation == DomainEntityOperation.Delete)
            {
                return GetBankruptcyPropertyAccountUpdateTrackerModelForDelete(bankruptcyPropertyAccount);
            }

            return bankruptcyPropertyAccount is null 
                ? new BankruptcyPropertyAccountUpdateTrackerModel(new PropertyAccountModel()) 
                : new BankruptcyPropertyAccountUpdateTrackerModel(GetBankruptcyPropertyAccountSnapShot(bankruptcyPropertyAccount));
        }

        private BankruptcyPropertyAccountUpdateTrackerModel GetBankruptcyPropertyAccountUpdateTrackerModelForDelete(BankruptcyPropertyAccount bankruptcyPropertyAccount)
        {
            if (bankruptcyPropertyAccount is null)
            {
                return new BankruptcyPropertyAccountUpdateTrackerModel(new PropertyAccountModel());
            }
            var currentDate = GetCurrentDateTime();
            var user = GetUser();

            var bankruptcyPropertyAccountSnapShot = GetBankruptcyPropertyAccountSnapShot(bankruptcyPropertyAccount);
            var @case = _mediator.GetBankruptcyCase(bankruptcyPropertyAccountSnapShot.CaseDetails);
            var bankruptcyCaseEvent = new BankruptcyCaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = BankruptcyCaseEventType.PropertyRemoved,
                LastActionMessage = $"Property Account {bankruptcyPropertyAccount.AccountNumber} removed from Bankruptcy Case {@case.CaseNumber} ({@case.Status.Description})",
                Document = DocumentType.None,
                Details = bankruptcyPropertyAccount.AccountNumber,
                ReferenceId = bankruptcyPropertyAccount.Id,
                BankruptcyCase = @case
            };
            var bankruptcyPropertyAccountUpdateTrackerModel = new BankruptcyPropertyAccountUpdateTrackerModel(bankruptcyPropertyAccountSnapShot)
            {
                BankruptcyCaseEvent = bankruptcyCaseEvent
            };
            if (!(bankruptcyPropertyAccount.EnterprisePropertyAccountId is null))
            {
                var bankruptcyLastAction = _mediator.Send(new CreateDeleteBankruptcyPropertyAccountLastAction.Request(bankruptcyPropertyAccount, bankruptcyCaseEvent.CreatedBy, bankruptcyCaseEvent.CreateDate, bankruptcyCaseEvent.LastActionMessage)).Result;
                bankruptcyPropertyAccountUpdateTrackerModel.BankruptcyLastActions.Add(bankruptcyLastAction);
            }

            return bankruptcyPropertyAccountUpdateTrackerModel;
        }

        private Alert AfterBankruptcyPropertyAccountSave([CanBeNull] BankruptcyPropertyAccount bankruptcyPropertyAccount, BankruptcyPropertyAccountUpdateTrackerModel bankruptcyPropertyAccountUpdateTrackerModel, User user)
        {
            if (bankruptcyPropertyAccount is null)
            {
                return Alert.Empty();
            }

            var currentDate = GetCurrentDateTime();

            Alert alert;
            var bankruptcyCaseEvents = new List<BankruptcyCaseEvent>();

            try
            {
                _mediator.Publish(new CreateBankruptcyPropertyAccountTrackingEventRequest(bankruptcyPropertyAccount, bankruptcyPropertyAccountUpdateTrackerModel.BankruptcyPropertyAccountSnapShot, user, currentDate, bankruptcyCaseEvents)).Wait();
                alert = _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
            }
            catch (Exception exception)
            {
                return Alert.Failure(exception.Message, 500);
            }

            if (bankruptcyCaseEvents.Any() && alert.IsSuccess() && !(bankruptcyPropertyAccount.EnterprisePropertyAccountId is null))
            {
                bankruptcyCaseEvents.ForEach(x =>
                {
                    var bankruptcyLastAction = _mediator.Send(new ConvertBankruptcyPropertyAccountEventToBankruptcyLastAction.Request(bankruptcyPropertyAccount, x)).Result;
                    bankruptcyPropertyAccountUpdateTrackerModel.BankruptcyLastActions.Add(bankruptcyLastAction);
                });
            }

            return Alert.Empty();
        }

        [CanBeNull]
        private BankruptcyPropertyAccount TryGetBankruptcyPropertyAccount(int id)
        {
            if (id == 0)
            {
                return null;
            }

            try
            {
                return _mediator.GetBankruptcyPropertyAccount(id);
            }
            catch (Exception exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);
                return null;
            }
        }

        private static PropertyAccountModel GetBankruptcyPropertyAccountSnapShot(BankruptcyPropertyAccount bankruptcyPropertyAccount)
        {
            return new PropertyAccountModel
            {
                Id = bankruptcyPropertyAccount.Id,
                AccountNumber = bankruptcyPropertyAccount.AccountNumber,
                InActive = bankruptcyPropertyAccount.Inactive,
                CaseDetails = bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase.Id.ToString()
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