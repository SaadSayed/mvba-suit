using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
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
    public class SaleTractListEventsUpdateHandler : ISaleTractListEventsUpdateHandler
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaleTractListEventsUpdateHandler(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert AfterAction(IEnumerable<int> tractIds, SaleTractUpdateTrackerModel saleTractUpdateTrackerModel, DomainEntityOperation operation)
        {
            var sale = _mediator.TryGetSale(saleTractUpdateTrackerModel.Sale.Id); // force re-fetch so we have a consistent transaction
            if (sale is null)
            {
                return Alert.Empty();
            }

            var user = GetUser();

            if (operation == DomainEntityOperation.Delete)
            {
                var saleEvents = saleTractUpdateTrackerModel.SaleEvents.ToList();
                foreach (var saleEvent in saleEvents)
                {
                    var undeletedSaleTract = sale.Tracts.FirstOrDefault(x => x.Tract == saleEvent.Tract);
                    if (!(undeletedSaleTract is null))
                    {
                        saleTractUpdateTrackerModel.SaleEvents.Remove(saleEvent);
                    }
                }

                foreach (var saleEvent in saleEvents)
                {
                    sale.SaleHistory.Add(saleEvent);
                }

                foreach (var caseEvent in saleTractUpdateTrackerModel.CaseEvents)
                {
                    var @case = _mediator.GetSuitCase(caseEvent.Case.Id); // force re-fetch so we have a consistent transaction

                    _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();
                }
            }
            else
            {
                var currentDate = GetCurrentDateTime();
                foreach (var tractId in tractIds)
                {
                    var saleTractSnapShot = saleTractUpdateTrackerModel.SaleTractModels.FirstOrDefault(x => x.TractId == tractId).ToNonNull();
                    var saleTract = sale.Tracts.FirstOrDefault(x => x.Tract.Id == saleTractSnapShot.TractId);
                    if (saleTract is null)
                    {
                        continue;
                    }

                    var saleEvents = new List<SaleEvent>();
                    _mediator.Publish(new CreateSaleTractTrackingEventRequest(saleTract, saleTractSnapShot, user, currentDate, saleEvents)).Wait();
                    saleTractUpdateTrackerModel.SaleEvents.AddRange(saleEvents);
                }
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

        public SaleTractUpdateTrackerModel BeforeAction(int saleId, IEnumerable<int> tractIds, DomainEntityOperation operation)
        {
            var sale = _mediator.GetSale(saleId);
            var saleTractSnapShots = tractIds.Select(x => GetSaleTractSnapShot(sale, x)).ToList();

            var saleTractUpdateTrackerModel = new SaleTractUpdateTrackerModel(sale, saleTractSnapShots.Select(x => x.SaleTractModel).ToList());
            if (operation == DomainEntityOperation.Delete)
            {
                var currentDate = GetCurrentDateTime();
                var user = GetUser();
                foreach (var saleTractSnapShot in saleTractSnapShots)
                {
                    if (saleTractSnapShot.SaleTract is null)
                    {
                        aeridyAndDevLogger.Warn("Sale " + saleId + " has a link to a tract that no longer exists on the Case.");
                        continue;
                    }

                    // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                    if (saleTractSnapShot.SaleTract.Tract is null)
                    {
                        aeridyAndDevLogger.Warn("Sale Tract " + saleTractSnapShot.SaleTract.Id + " has null Tract.");
                        continue;
                    }

                    // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                    if (saleTractSnapShot.SaleTract.Sale is null)
                    {
                        aeridyAndDevLogger.Warn("Sale Tract " + saleTractSnapShot.SaleTract.Id + " has a null Sale.");
                        continue;
                    }

                    saleTractUpdateTrackerModel.SaleEvents.Add(SaleTractEventsUpdateHandler.GetSaleEvent(saleTractSnapShot.SaleTract, currentDate, user));
                    saleTractUpdateTrackerModel.CaseEvents.Add(SaleTractEventsUpdateHandler.GetCaseEvent(saleTractSnapShot.SaleTract, currentDate, user));
                }
            }

            return saleTractUpdateTrackerModel;
        }

        private static SaleTractSnapShot GetSaleTractSnapShot(Sale sale, int tractId)
        {
            var saleTract = sale.Tracts.FirstOrDefault(x => x.Tract.Id == tractId).ToNonNull();
            return new SaleTractSnapShot
            {
                SaleTractModel = SaleTractEventsUpdateHandler.GetSaleTractSnapShot(saleTract, tractId),
                SaleTract = saleTract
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

    public class SaleTractSnapShot
    {
        public SaleTractModel2 SaleTractModel { get; set; }
        [CanBeNull]
        public SaleTract SaleTract { get; set; }
    }
}