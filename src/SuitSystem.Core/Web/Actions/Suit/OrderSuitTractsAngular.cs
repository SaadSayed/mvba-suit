using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class OrderSuitTractsAngular : RequestHandler<OrderSuitTractsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public OrderSuitTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Order(Case @case, SortOrder sortOrder, OrderDirection orderDirection)
        {
            var displayOrderModel = new DisplayOrderModel
            {
                Id = @case.Id
            };
            if (sortOrder == SortOrder.AccountNumber)
            {
                displayOrderModel.SortOrder = (orderDirection == OrderDirection.Descending ? @case.ActiveTracts.OrderByDescending(x => x.AccountNumber.TrimStart('0')) : @case.ActiveTracts.OrderBy(x => x.AccountNumber.TrimStart('0'))).Select(x => x.Id).ToList();
            }
            else if (sortOrder == SortOrder.AssessedName)
            {
                displayOrderModel.SortOrder = (orderDirection == OrderDirection.Descending ? @case.ActiveTracts.OrderByDescending(x => x.AssessedName) : @case.ActiveTracts.OrderBy(x => x.AssessedName)).Select(x => x.Id).ToList();
            }
            else if (sortOrder == SortOrder.TotalDue)
            {
                var groupBySum = @case.ActiveTracts.GroupBy(x => x.Id, (key, g) => new { Id = key, Sum = TractPropertyAccountFilter.Active.GetFrom(g.ToList().First()).Sum(y => y.CurrentTotalDue) });
                displayOrderModel.SortOrder = (orderDirection == OrderDirection.Descending ? groupBySum.OrderByDescending(x => x.Sum) : groupBySum.OrderBy(x => x.Sum)).Select(x => x.Id).ToList();
            }

            @case.Tracts.NormalizeDisplayOrderNumbers();
            for (var i = 0; i < displayOrderModel.SortOrder.Count; i++)
            {
                var tract = @case.Tracts.FirstOrDefault(y => y.Id == displayOrderModel.SortOrder[i]);
                if (!(tract is null))
                {
                    tract.DisplayOrderNumber = i + 1;
                }
            }

            var alert = _mediator.SaveToSqlServer(@case);
            return alert.IsSuccess() ? Alert.Success($"Tracts were successfully ordered by {sortOrder.Description}") : alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked
            var sortOrder = SortOrder.GetFor(request.SortOrder); // checked
            var orderDirection = OrderDirection.GetFor(request.OrderDirection); // checked

            return Order(@case, sortOrder, orderDirection);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(SortOrder))]
            public string SortOrder { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(OrderDirection))]
            public string OrderDirection { get; set; } = "";
        }
    }
}