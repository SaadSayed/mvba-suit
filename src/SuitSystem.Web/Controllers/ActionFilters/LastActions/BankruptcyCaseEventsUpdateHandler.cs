using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Events;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    [UsedImplicitly]
    public class BankruptcyCaseEventsUpdateHandler : IBankruptcyCaseEventsUpdateHandler
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyCaseEventsUpdateHandler(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert AfterAction(int bankruptcyCaseId, BankruptcyCaseUpdateTrackerModel bankruptcyCaseUpdateTrackerModel, DomainEntityOperation operation)
        {
            var bankruptcyCase = _mediator.TryGetBankruptcyCase(bankruptcyCaseId);

            if (bankruptcyCase is null)
            {
                return Alert.Empty();
            }

            var user = GetUser();
            if (operation == DomainEntityOperation.Save || operation == DomainEntityOperation.Update)
            {
                var alert = AfterBankruptcyCaseSave(bankruptcyCase, bankruptcyCaseUpdateTrackerModel, user);
                if (alert.IsError())
                {
                    return alert;
                }
            }

            if (bankruptcyCaseUpdateTrackerModel.BankruptcyLastActions.Any())
            {
                _mediator.Send(new QueueBankruptcyLastActionUpdate.Request(user.LoginName, bankruptcyCaseUpdateTrackerModel.BankruptcyLastActions)).Wait();
            }

            return Alert.Empty();
        }

        public BankruptcyCaseUpdateTrackerModel BeforeAction(int bankruptcyCaseId, DomainEntityOperation operation)
        {
            var bankruptcyCase = _mediator.TryGetBankruptcyCase(bankruptcyCaseId);
            return bankruptcyCase is null
                ? new BankruptcyCaseUpdateTrackerModel(new BankruptcyCaseEditAngularModel())
                : new BankruptcyCaseUpdateTrackerModel(GetBankruptcyCaseSnapShot(bankruptcyCase));
        }

        private Alert AfterBankruptcyCaseSave(BankruptcyCase bankruptcyCase, BankruptcyCaseUpdateTrackerModel bankruptcyCaseUpdateTrackerModel, User user)
        {
            var currentDate = GetCurrentDateTime();

            Alert alert;
            var bankruptcyCaseEvents = new List<BankruptcyCaseEvent>();

            try
            {
                _mediator.Publish(new CreateBankruptcyCaseTrackingEventRequest(bankruptcyCase, bankruptcyCaseUpdateTrackerModel.BankruptcyCaseSnapShot, user, currentDate, bankruptcyCaseEvents)).Wait();
                alert = _mediator.SaveToSqlServer(bankruptcyCase);
            }
            catch (Exception exception)
            {
                return Alert.Failure(exception.Message, 500);
            }

            if (bankruptcyCaseEvents.Any() && alert.IsSuccess())
            {
                foreach (var x in bankruptcyCaseEvents)
                {
                    _mediator.SaveToSqlServer(x);
                    bankruptcyCaseUpdateTrackerModel.BankruptcyLastActions.AddRange(_mediator.Send(new ConvertBankruptcyCaseEventToBankruptcyLastAction.Request(bankruptcyCase, x)).Result);
                }
            }

            return Alert.Empty();
        }

        private static BankruptcyCaseEditAngularModel GetBankruptcyCaseSnapShot(BankruptcyCase bankruptcyCase)
        {
            var model = new BankruptcyCaseEditAngularModel
            {
                Id = bankruptcyCase.Id.ToString(),
                StatusDate = bankruptcyCase.StatusDate,
                DateFiled = bankruptcyCase.DateFiled,
                Status = new SemanticDropDownListModel
                {
                    SelectedValue = GetBankruptcyStatusTypesDropDownList.GetItem(bankruptcyCase.Status)
                }
            };
            return model;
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