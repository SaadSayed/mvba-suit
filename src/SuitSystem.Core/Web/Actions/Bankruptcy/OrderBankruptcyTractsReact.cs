using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class OrderBankruptcyTractsReact : RequestHandler<OrderBankruptcyTractsReact.Request, ReactResponseListModel<BankruptcyTractReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public OrderBankruptcyTractsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<BankruptcyTractReactModel> Order(BankruptcyCase bankruptcyCase, SortOrder sortOrder, OrderDirection orderDirection)
        {
            var displayOrderModel = new DisplayOrderModel
            {
                Id = bankruptcyCase.Id
            };
            if (sortOrder == SortOrder.AccountNumber)
            {
                displayOrderModel.SortOrder = (orderDirection == OrderDirection.Descending ? bankruptcyCase.ActiveTracts.OrderBy(x => x.GetCountyName()).ThenByDescending(x => x.AccountNumber.TrimStart('0')) : bankruptcyCase.ActiveTracts.OrderBy(x => x.GetCountyName())).ThenBy(x => x.AccountNumber.TrimStart('0')).Select(x => x.Id).ToList();
            }
            else if (sortOrder == SortOrder.AssessedName)
            {
                displayOrderModel.SortOrder = (orderDirection == OrderDirection.Descending ? bankruptcyCase.ActiveTracts.OrderByDescending(x => x.AssessedName).ThenBy(x => x.GetCountyName()) : bankruptcyCase.ActiveTracts.OrderBy(x => x.AssessedName).ThenBy(x => x.GetCountyName())).Select(x => x.Id).ToList();
                displayOrderModel.SortOrder = bankruptcyCase.ActiveTracts.OrderBy(x => x.AssessedName).Select(x => x.Id).ToList();
            }
            else if (sortOrder == SortOrder.TotalDue)
            {
                var groupBySum = bankruptcyCase.ActiveTracts.GroupBy(x => x.Id, (key, g) => new { Id = key, Sum = g.ToList().First().BankruptcyPropertyAccounts.Where(y => !y.Inactive).Sum(y => y.CurrentTotalDue) });
                displayOrderModel.SortOrder = (orderDirection == OrderDirection.Descending ? groupBySum.OrderByDescending(x => x.Sum) : groupBySum.OrderBy(x => x.Sum)).Select(x => x.Id).ToList();
            }

            bankruptcyCase.BankruptcyTracts.NormalizeDisplayOrderNumbers();
            for (var i = 0; i < displayOrderModel.SortOrder.Count; i++)
            {
                var tract = bankruptcyCase.BankruptcyTracts.FirstOrDefault(y => y.Id == displayOrderModel.SortOrder[i]);
                if (!(tract is null))
                {
                    tract.DisplayOrderNumber = i + 1;
                }
            }

            var alert = _mediator.SaveToSqlServer(bankruptcyCase);

            var items = bankruptcyCase.BankruptcyTracts
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => _mediator.Send(new ConvertToBankruptcyTractReactModel.Request(x)).Result)
                .ToList();
            return new ReactResponseListModel<BankruptcyTractReactModel>(items, alert.IsSuccess() ? Alert.Success($"Tracts were successfully ordered by {sortOrder.Description}") : alert);
        }

        protected override ReactResponseListModel<BankruptcyTractReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<BankruptcyTractReactModel>
                {
                    Alert = alert
                };
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked
            var sortOrder = SortOrder.GetFor(request.SortOrder); // checked
            var orderDirection = OrderDirection.GetFor(request.OrderDirection); // checked

            return Order(bankruptcyCase, sortOrder, orderDirection);
        }

        [System.Diagnostics.DebuggerStepThrough, ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyTractReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(SortOrder))]
            public string SortOrder { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(OrderDirection))]
            public string OrderDirection { get; set; } = "";
        }
    }
}