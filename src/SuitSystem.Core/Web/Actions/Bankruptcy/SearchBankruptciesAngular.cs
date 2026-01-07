using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class SearchBankruptciesAngular : RequestHandler<SearchBankruptciesAngular.Request, BankruptcyCaseSearchResultsAngularModel>
    {
        private const string MessageNoCasesMatchedTheSearchCriteriaPleaseReviewYourSearchCriteriaAndTryAgain = "No Cases matched the search criteria. Please review your search criteria and try again...";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchBankruptciesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseSearchResultsAngularModel Search(Request request)
        {
            var pageSize = request.PageSize == 0 ? GetMenuModel.PageSize : request.PageSize;
            if (string.IsNullOrEmpty(request.Query))
            {
                return new BankruptcyCaseSearchResultsAngularModel
                {
                    TotalCount = 0,
                    PageSize = pageSize,
                    ReturnResultsMessage = "Search returned 0 results",
                    List = new List<BankruptcyCaseListingAngularModel>(),
                    Alert = Alert.Warning(MessageNoCasesMatchedTheSearchCriteriaPleaseReviewYourSearchCriteriaAndTryAgain, 422)
                };
            }

            var (cases, totalResults) = _mediator.Send(new SearchRavenForBankruptcyCasesByKeywordOrderedByCreateDateDescending.Request(request.Query, request.PageNumber * pageSize, pageSize)).Result;
            var resultsCount = totalResults == 0 ? "0" : totalResults.ToString("###,###,###");
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var result = new BankruptcyCaseSearchResultsAngularModel
            {
                TotalCount = totalResults,
                PageSize = pageSize,
                ReturnResultsMessage = $"Search returned {resultsCount} results",
                List = cases.Select(x => _mediator.Send(new GetBankruptcyCaseListingAngular.Request(x, subjurisdictionCache)).Result).ToList()
            };
            return result;
        }

        protected override BankruptcyCaseSearchResultsAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyCaseSearchResultsAngularModel
                {
                    Alert = alert
                };
            }
            return Search(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseSearchResultsAngularModel>
        {
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [TsNotNull, NotNull]
            public string Query { get; set; } = "";
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
        }
    }
}