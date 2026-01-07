using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupSaleAngular : RequestHandler<SetupSaleAngular.Request, SaleIndexModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSaleAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SaleIndexModel Get(string query)
        {
            var model = _mediator.Send(new SetupSalesAngular.Request()).Result;
            var searchTerms = query.Split(' ').ToList();
            var searchSaleList = new SearchSaleList(_mediator.Send(new ParseSaleOrSettingSearchTerms.Request(searchTerms)).Result);
            if (searchSaleList.County is null && searchSaleList.Year is null && searchSaleList.Month is null)
            {
                model.Alert = Alert.Failure("No results found for the search term " + query);
            }

            // ReSharper disable once PossibleNullReferenceException
            if (searchSaleList.County.Id > 0)
            {
                model.Filter.County.SelectedValue = GetCountiesDropDownList.GetItem(searchSaleList.County);
            }

            if (searchSaleList.Month.HasValue)
            {
                model.Filter.Month.SelectedValue = GetMonthsDropDownList.GetItem(searchSaleList.Month);
            }

            if (searchSaleList.Year.HasValue)
            {
                model.Filter.Year.SelectedValue = model.Filter.Year.Values.FirstOrDefault(x => x.Id == searchSaleList.Year);
            }

            return model;
        }

        protected override SaleIndexModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SaleIndexModel
                {
                    Alert = alert
                };
            }
            return Get(request.Query);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleIndexModel>
        {
            public Request(string query)
            {
                Query = query;
            }

            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Query { get; }
        }
    }
}