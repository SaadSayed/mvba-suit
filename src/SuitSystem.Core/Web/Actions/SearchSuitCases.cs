using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SearchSuitCases : RequestHandler<SearchSuitCases.Request, SuitCaseSearchResultsModel>
    {
        public const string MessageNoCasesMatchedTheSearchCriteriaPleaseReviewYourSearchCriteriaAndTryAgain = "No Cases matched the search criteria. Please review your search criteria and try again...";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchSuitCases(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCaseSearchResultsModel Search(Request request)
        {
            var pageSize = request.PageSize == 0 ? GetMenuModel.PageSize : request.PageSize;
            if (string.IsNullOrEmpty(request.Query))
            {
                return new SuitCaseSearchResultsModel
                {
                    TotalCount = 0,
                    PageSize = pageSize,
                    ReturnResultsMessage = "Search returned 0 results",
                    List = new List<SuitCaseListing>(),
                    Alert = Alert.Warning(MessageNoCasesMatchedTheSearchCriteriaPleaseReviewYourSearchCriteriaAndTryAgain, 422)
                };
            }

            var (cases, totalResults) = _mediator.Send(new SearchRavenForSuitCasesByKeywordOrderedByCreateDateDescending.Request(request.Query, request.PageNumber * pageSize, pageSize)).Result;

            var resultsCount = totalResults == 0 ? "0" : totalResults.ToString("###,###,###");
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var userCache = _mediator.CreateUserCache();
            var caseSearchResultsModel = new SuitCaseSearchResultsModel
            {
                TotalCount = totalResults,
                PageSize = pageSize,
                ReturnResultsMessage = $"Search returned {resultsCount} results",
                List = cases.Select(x => _mediator.Send(new ConvertToSuitCaseListing.Request(x, true, subjurisdictionCache, userCache)).Result).ToList()
            };

            if (caseSearchResultsModel.List.Any())
            {
                if (request.Query.Length == GetNewControlNumber.ControlNumberLength &&
                    caseSearchResultsModel.List.All(x => x.CauseListControlNumber == request.Query))
                {
                    caseSearchResultsModel.RedirectToCauseList = true;
                }
                else if (caseSearchResultsModel.List.Count == 1)
                {
                    var causeNumberMatches = caseSearchResultsModel.List
                        .Where(x => !(x.CauseNumber is null) && string.Equals(new string(x.CauseNumber.Where(char.IsLetterOrDigit).ToArray()), new string(request.Query.Where(char.IsLetterOrDigit).ToArray()), StringComparison.CurrentCultureIgnoreCase))
                        .ToList();
                    if (causeNumberMatches.Count == 1)
                    {
                        caseSearchResultsModel.List = causeNumberMatches;
                    }
                }
            }

            if (totalResults == 0)
            {
                caseSearchResultsModel.Alert = Alert.Failure(MessageNoCasesMatchedTheSearchCriteriaPleaseReviewYourSearchCriteriaAndTryAgain);
            }

            return caseSearchResultsModel;
        }

        protected override SuitCaseSearchResultsModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCaseSearchResultsModel
                {
                    Alert = alert
                };
            }
            return Search(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseSearchResultsModel>
        {
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
            [TsNotNull, NotNull]
            public string Query { get; set; } = "";
        }
    }
}