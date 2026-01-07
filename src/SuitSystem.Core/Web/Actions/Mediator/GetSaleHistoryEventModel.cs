using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSaleHistoryEventModel : RequestHandler<GetSaleHistoryEventModel.Request, IList<EventListItemAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSaleHistoryEventModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IList<EventListItemAngularModel> Get(SaleEvent saleEvent)
        {
            var createdBy = _mediator.Send(new ResolveUserAlias.Request(saleEvent.CreatedBy)).Result;
            var @event = _mediator.Send(new BuildSaleEventDescription.Request(saleEvent)).Result;
            var saleEventModel = new EventListItemAngularModel
            {
                EventDescription = @event.Description,
                IsComment = @event.IsComment,
                EventUrl = @event.Url,
                Id = saleEvent.Id,
                EventDate = saleEvent.EventDate,
                CreateDate = saleEvent.CreateDate,
                User = createdBy.DisplayName,
                EventCategory = saleEvent.Event.EventCategory.Key,
                RollUp = saleEvent.Details == CaseEventToEventDescriptionModel.Rollup,
                RollUpKey = $"{saleEvent.Event.Key}_{saleEvent.Document.Key}",
                Show = true
            };
            if (@event.IsComment)
            {
                saleEventModel.Comment = saleEvent.Details;
            }

            var list = new List<EventListItemAngularModel>
            {
                saleEventModel
            };
            if (!saleEventModel.RollUp)
            {
                return list;
            }

            list.AddRange(GetRolledUpEvents(saleEvent));
            return list;
        }

        private IEnumerable<EventListItemAngularModel> GetRolledUpEvents(SaleEvent saleEvent)
        {
            return saleEvent.Sale.SaleHistory
                .Where(x => x.Event == saleEvent.Event && x.Document == saleEvent.Document)
                .OrderByDescending(x => x.EventDate)
                .ThenByDescending(x => x.CreateDate)
                .Select(x =>
                {
                    var createdBy = _mediator.Send(new ResolveUserAlias.Request(x.CreatedBy)).Result;
                    var @event = _mediator.Send(new BuildSaleEventDescription.Request(x)).Result;

                    return new EventListItemAngularModel
                    {
                        EventDescription = @event.Description,
                        EventUrl = @event.Url,
                        EventDate = x.EventDate,
                        EventCategory = x.Event.EventCategory.Key,
                        CreateDate = x.CreateDate,
                        User = createdBy.DisplayName,
                        ParentKey = $"{saleEvent.Event.Key}_{saleEvent.Document.Key}"
                    };
                })
                .ToList();
        }

        protected override IList<EventListItemAngularModel> Handle(Request request)
        {
            return Get(request.SaleEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<EventListItemAngularModel>>

        {
            public Request(SaleEvent saleEvent)
            {
                SaleEvent = saleEvent;
            }

            public SaleEvent SaleEvent { get; }
        }
    }
}