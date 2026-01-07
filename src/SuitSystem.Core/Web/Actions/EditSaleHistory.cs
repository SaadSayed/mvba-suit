using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class EditSaleHistory : RequestHandler<EditSaleHistory.Request, EntityHistoryModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EditSaleHistory(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EntityHistoryModel Edit(Sale sale)
        {
            var filters = new List<EventCategoryType>
            {
                EventCategoryType.All
            };
            var model = new EntityHistoryModel
            {
                Details = sale.SearchName,
                EntityId = sale.Id,
                Filters = new List<EventCategoryType>
                    {
                        EventCategoryType.SaleEvents,
                        EventCategoryType.Documents,
                        EventCategoryType.Comments,
                        EventCategoryType.All
                    }
                    .Select(x => new KeyValue(x.Key, x.Description)
                    {
                        Selected = x.Key != EventCategoryType.All.Key
                    })
                    .ToList(),
                Events = RollUpEvents(sale, filters)
                    .SelectMany(x => _mediator.Send(new GetSaleHistoryEventModel.Request(x)).Result)
                    .ToList()
            };
            return model;
        }

        private static IEnumerable<SaleEvent> RollUpEvents(Sale sale, ICollection<EventCategoryType> filters)
        {
            var saleEvents = filters.Contains(EventCategoryType.All) ? sale.SaleHistory : sale.SaleHistory.Where(saleEvent => filters.Contains(saleEvent.Event.EventCategory)).ToList();
            if (filters.Contains(EventCategoryType.Documents) || filters.Contains(EventCategoryType.All) || filters.Contains(EventCategoryType.SaleEvents))
            {
                var documentEvents = saleEvents.Where(x => x.Event == SaleEventType.DocumentCreated).GroupBy(x => x.Document).Select(x =>
                {
                    if (x.Count() == 1)
                    {
                        return x.First();
                    }

                    var lastDocument = x.OrderByDescending(y => y.EventDate).ThenByDescending(y => y.CreateDate).First();
                    return new SaleEvent
                    {
                        Event = SaleEventType.DocumentCreated,
                        Document = x.Key,
                        Details = CaseEventToEventDescriptionModel.Rollup,
                        EventDate = lastDocument.EventDate,
                        Sale = lastDocument.Sale,
                        CreateDate = lastDocument.CreateDate,
                        CreatedBy = lastDocument.CreatedBy
                    };
                });
                var tractEvents = saleEvents.Where(x => x.Event.IsTractEvent).GroupBy(x => x.Event).Select(x =>
                {
                    if (x.Count() == 1)
                    {
                        return x.First();
                    }

                    var lastEvent = x.OrderByDescending(y => y.EventDate).ThenByDescending(y => y.CreateDate).First();
                    return new SaleEvent
                    {
                        Event = lastEvent.Event,
                        Document = DocumentType.None,
                        Details = CaseEventToEventDescriptionModel.Rollup,
                        EventDate = lastEvent.EventDate,
                        Sale = lastEvent.Sale,
                        CreateDate = lastEvent.CreateDate,
                        CreatedBy = lastEvent.CreatedBy
                    };
                });
                saleEvents = saleEvents.Where(x => x.Event != SaleEventType.DocumentCreated && !x.Event.IsTractEvent).Concat(documentEvents).Concat(tractEvents).OrderByDescending(x => x.EventDate).ThenByDescending(y => y.CreateDate).ToList();
            }

            return saleEvents;
        }

        protected override EntityHistoryModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EntityHistoryModel
                {
                    Alert = alert
                };
            }

            var sale = _mediator.GetSale(request.SaleId); // checked

            return Edit(sale);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EntityHistoryModel>
        {
            public Request([NotNull] string settingId)
            {
                SaleId = settingId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Sale))]
            public string SaleId { get; }
        }
    }
}