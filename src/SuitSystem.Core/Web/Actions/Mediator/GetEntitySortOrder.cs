using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetEntitySortOrder : RequestHandler<GetEntitySortOrder.Request, EntitySortModel>
    {
        private static IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEntitySortOrder(IMediator mediator)
        {
            _mediator = mediator;
        }

        private static EntitySortModel GetSortOrder(string entity)
        {
            var order = new EntitySortModel
            {
                SortOrder = _mediator.Send(new GetSortOrdersRadioButtonList.Request(entity)).Result
            };
            if (OrderDirection.HasOrderDirection(entity))
            {
                order.OrderDirection = _mediator.Send(new GetOrderDirectionsRadioButtonList.Request(OrderDirection.GetDefault())).Result;
            }

            return order;
        }

        protected override EntitySortModel Handle(Request request)
        {
            return GetSortOrder(request.Entity);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EntitySortModel>
        {
            public Request(string entity)
            {
                Entity = entity;
            }

            public string Entity { get; }
        }
    }
}