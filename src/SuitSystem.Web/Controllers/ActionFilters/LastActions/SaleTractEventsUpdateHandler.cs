using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Events;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    [UsedImplicitly]
    public class SaleTractEventsUpdateHandler : ISaleTractEventsUpdateHandler
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaleTractEventsUpdateHandler(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert AfterAction(int saleTractId, SaleTractUpdateTrackerModel saleTractUpdateTrackerModel, DomainEntityOperation operation)
        {
            var sale = saleTractUpdateTrackerModel.Sale;
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (sale is null)
            {
                return Alert.Empty();
            }

            var user = GetUser();
            if (operation == DomainEntityOperation.Delete)
            {
                saleTractUpdateTrackerModel.SaleEvents.ForEach(sale.SaleHistory.Add);
                saleTractUpdateTrackerModel.CaseEvents.ForEach(x =>
                {
                    var @case = _mediator.GetSuitCase(x.Case.Id); // force re-fetch so we have a consistent transaction
                    _mediator.Send(new AddEventToCaseHistory.Request(@case, x)).Wait();
                });
            }
            else
            {
                var saleTract = _mediator.TryGetSaleTract(saleTractId); // force re-fetch so we have a consistent transaction
                if (saleTract is null)
                {
                    return Alert.Empty();
                }
                var currentDate = GetCurrentDateTime();
                var saleTractSnapShot = saleTractUpdateTrackerModel.SaleTractModels.FirstOrDefault(x => x.Id == saleTractId).ToNonNull();

                var saleEvents = new List<SaleEvent>();
                _mediator.Publish(new CreateSaleTractTrackingEventRequest(saleTract, saleTractSnapShot, user, currentDate, saleEvents)).Wait();
                saleTractUpdateTrackerModel.SaleEvents.AddRange(saleEvents);
            }

            try
            {
                var alert = _mediator.SaveToSqlServer(sale);
                if (saleTractUpdateTrackerModel.SaleEvents.Any() && alert.IsSuccess())
                {
                    var suitLastActions = saleTractUpdateTrackerModel.SaleEvents
                        .SelectMany(x => _mediator.Send(new GetSuitLastActionsForSaleEvent.Request(x)).Result)
                        .ToList();
                    if (suitLastActions.Any())
                    {
                        _mediator.Send(new QueueSuitCaseLastActionUpdate.Request(user.LoginName, suitLastActions)).Wait();
                    }
                }
            }
            catch (Exception exception)
            {
                return Alert.Failure(exception.Message, 500);
            }

            return Alert.Empty();
        }

        [CanBeNull]
        public SaleTractUpdateTrackerModel BeforeAction(int saleTractId, int saleId, DomainEntityOperation operation)
        {

            var saleTract = _mediator.TryGetSaleTract(saleTractId);
            if (saleTract is null)
            {
                return null;
            }

            Sale sale = null;
            if (saleId != 0)
            {
                sale = _mediator.TryGetSale(saleId);
            }
            if (sale is null)
            {
                sale = saleTract.Sale;
            }

            var saleTractUpdateTrackerModel = new SaleTractUpdateTrackerModel(sale,
                new List<SaleTractModel2>
                {
                    GetSaleTractSnapShot(saleTract, saleTract.Tract.Id)
                });
            if (operation == DomainEntityOperation.Delete)
            {
                var currentDate = GetCurrentDateTime();
                var user = GetUser();
                saleTractUpdateTrackerModel.SaleEvents.Add(GetSaleEvent(saleTract, currentDate, user));
                saleTractUpdateTrackerModel.CaseEvents.Add(GetCaseEvent(saleTract, currentDate, user));
            }

            return saleTractUpdateTrackerModel;
        }

        private DateTime GetCurrentDateTime()
        {
            return _mediator.CurrentDateTime();
        }

        public static SaleEvent GetSaleEvent(SaleTract saleTract, DateTime currentDate, User user)
        {
            return new SaleEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SaleEventType.TractRemoved,
                ReferenceId = saleTract.Tract.Id,
                Details = saleTract.Tract.AccountNumber,
                Document = DocumentType.None,
                Tract = saleTract.Tract,
                LastActionMessage = $"Tract {saleTract.Tract.AccountNumber} is removed from sale {saleTract.Sale.SearchName}",
                Sale = saleTract.Sale
            };
        }

        public static CaseEvent GetCaseEvent(SaleTract saleTract, DateTime currentDate, User user)
        {
            return new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SuitCaseEventType.TractRemovedFromSale,
                ReferenceId = saleTract.Sale.Id,
                Details = $"Tract {saleTract.Tract.AccountNumber} removed from sale {saleTract.Sale.SearchName}",
                Document = DocumentType.None,
                Case = saleTract.Tract.Case
            };
        }

        public static SaleTractModel2 GetSaleTractSnapShot(SaleTract saleTract, int tractId)
        {
            return new SaleTractModel2
            {
                Id = saleTract.Id,
                Status = new SemanticDropDownListModel
                {
                    SelectedValue = GetTractSaleStatusesDropDownList.GetItem(saleTract.Status)
                },
                TractId = tractId
            };
        }

        private User GetUser()
        {
            return _mediator.CurrentUser();
        }
    }
}