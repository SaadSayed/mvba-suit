using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetSaleSearchHelpStringListModel : RequestHandler<GetSaleSearchHelpStringListModel.Request, StringListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSaleSearchHelpStringListModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private StringListModel Get()
        {
            var sales = _mediator.GetAllSales().ToList();
            var saleCounties = sales.Select(x => x.County.Name).Distinct();
            var saleYears = sales.Select(x => x.SaleDate.Year.ToString()).Distinct();
            var saleMonthsAndYears = sales.Select(x => $"{x.SaleDate:MMMM} {x.SaleDate.Year}").Distinct();
            var saleSearchTermsWithMonthAndYear = sales.Select(x => x.SearchTermWithYearAndMonth).Distinct();
            var saleSearchTermsWithYear = sales.Select(x => x.SearchTermWithYear).Distinct();
            var searchTerms = saleCounties.Concat(saleYears).Concat(saleMonthsAndYears).Concat(saleSearchTermsWithYear).Concat(saleSearchTermsWithMonthAndYear);
            return new StringListModel(searchTerms);
        }

        protected override StringListModel Handle(Request request)
        {
            return Get();
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<StringListModel>
        {
        }
    }
}