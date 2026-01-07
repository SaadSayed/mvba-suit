using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ParseSaleOrSettingSearchTerms : RequestHandler<ParseSaleOrSettingSearchTerms.Request, SearchList>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ParseSaleOrSettingSearchTerms(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public SearchList Parse(IEnumerable<string> searchTerms)
        {
            var searchTermsModel = new SearchList();

            foreach (var searchTerm in searchTerms)
            {
                var year = GetYear(searchTerm);
                if (!(year is null))
                {
                    searchTermsModel.Year = year;
                    continue;
                }

                var month = GetMonth(searchTerm);
                if (!(month is null))
                {
                    searchTermsModel.Month = month;
                    continue;
                }

                var county = GetCounty(searchTerm);
                if (!(county is null))
                {
                    searchTermsModel.County = county;
                }
            }

            return searchTermsModel;
        }

        private County GetCounty(string countyName)
        {
            var county = _mediator.Send(new TryGetCountyByName.Request(countyName)).Result;
            return county;
        }

        private int? GetMonth(string searchMonth)
        {
            var month = _mediator.Send(new GetMonth.Request(searchMonth)).Result;

            return month?.MonthNumber;
        }

        private static int? GetYear(string searchYear)
        {
            if (int.TryParse(searchYear, out var year))
            {
                return year;
            }

            return null;
        }

        protected override SearchList Handle(Request request)
        {
            return Parse(request.SearchTerms);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SearchList>
        {
            public Request(IEnumerable<string> searchTerms)
            {
                SearchTerms = searchTerms;
            }

            public IEnumerable<string> SearchTerms { get; }
        }
    }
}