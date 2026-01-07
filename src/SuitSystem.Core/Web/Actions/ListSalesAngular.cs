using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ListSalesAngular : RequestHandler<ListSalesAngular.Request, SaleListModel2>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public ListSalesAngular(
            IRepository repository)
        {
            _repository = repository;
        }

        private SaleListModel2 List(Request request)
        {
            var pageSize = request.PageSize == 0 ? GetMenuModel.PageSize : request.PageSize;

            var filter = request.Filter;
            IEnumerable<Sale> sales = _repository.GetAll<Sale>();
            if (!(filter?.County?.SelectedValue is null) && filter.County.SelectedValue.Id > 0)
            {
                sales = sales.Where(x => x.County.Id == filter.County.SelectedValue.Id);
            }

            if (!(filter?.Year?.SelectedValue is null) && filter.Year.SelectedValue.Id > 0)
            {
                sales = sales.Where(x => x.SaleDate.Year == filter.Year.SelectedValue.Id);
            }

            if (!(filter?.Month?.SelectedValue?.Key is null))
            {
                var selectedMonthNumber = GetMonthsDropDownList.TryGetSelectedMonth(filter.Month)?.MonthNumber;
                sales = sales.Where(x => x.SaleDate.Month == selectedMonthNumber);
            }

            if (!string.IsNullOrEmpty(request.SortBy))
            {
                if (request.SortBy == nameof(Sale.County))
                {
                    sales = request.OrderByDescending ? sales.OrderByDescending(x => x.County.Name) : sales.OrderBy(x => x.County.Name);
                }

                if (request.SortBy == nameof(Sale.SaleType))
                {
                    sales = request.OrderByDescending ? sales.OrderByDescending(x => x.SaleType.Key) : sales.OrderBy(x => x.SaleType.Key);
                }

                if (request.SortBy == nameof(Sale.SaleDate))
                {
                    sales = request.OrderByDescending ? sales.OrderByDescending(x => x.SaleDate) : sales.OrderBy(x => x.SaleDate);
                }
            }
            else
            {
                sales = sales.OrderByDescending(x => x.SaleDate);
            }

            var list = sales.ToList();

            var saleListModel = new SaleListModel2
            {
                List = list.Skip(request.PageNumber * pageSize).Take(pageSize)
                    .Select(GetSaleListItemModel)
                    .ToList(),
                TotalCount = list.Count,
                PageSize = pageSize,
                PageNumber = request.PageNumber
            };
            return saleListModel;
        }

        private static SaleListItemModel GetSaleListItemModel(Sale x)
        {
            return new SaleListItemModel
            {
                Id = x.Id.ToString(),
                County = x.County.Name,
                SaleDate = x.SaleDate
            };
        }

        protected override SaleListModel2 Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SaleListModel2
                {
                    Alert = alert
                };
            }

            if (!(request.Filter is null) && !request.Filter.IsValidRequestComponent(out var componentAlert))
            {
                return new SaleListModel2
                {
                    Alert = componentAlert
                };
            }
            return List(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleListModel2>
        {
            [TsNull, CanBeNull]
            public SaleFilterComponentModel Filter { get; set; } = new SaleFilterComponentModel();
            [TsNull, CanBeNull]
            public string SortBy { get; set; }
            public bool OrderByDescending { get; set; }
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
        }
    }
}