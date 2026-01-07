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
    public sealed class SearchBankruptciesReact : RequestHandler<SearchBankruptciesReact.Request, ReactPageableResponseListModel<BankruptcyCaseListingReactModel>>
    {
        private const string MessageNoCasesMatchedTheSearchCriteriaPleaseReviewYourSearchCriteriaAndTryAgain = "No Cases matched the search criteria. Please review your search criteria and try again...";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchBankruptciesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactPageableResponseListModel<BankruptcyCaseListingReactModel> Search(Request request)
        {
            var pageSize = request.PageSize == 0 ? GetMenuModel.PageSize : request.PageSize;
            request.PageNumber = Math.Max(request.PageNumber, 1);
            if (string.IsNullOrEmpty(request.Query))
            {
                var pagination2 = new Pagination
                {
                    CurrentPage = request.PageNumber, // 1-based request page number
                    ItemsPerPage = pageSize,
                    TotalItems = 0
                };
                var alert = Alert.Warning(MessageNoCasesMatchedTheSearchCriteriaPleaseReviewYourSearchCriteriaAndTryAgain, 422);
                return new ReactPageableResponseListModel<BankruptcyCaseListingReactModel>(new List<BankruptcyCaseListingReactModel>(), pagination2, alert);
            }

            var (cases, totalResults) = _mediator.Send(new SearchRavenForBankruptcyCasesByKeywordOrderedByCreateDateDescending.Request(request.Query, (request.PageNumber - 1) * pageSize, pageSize)).Result;
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var list = cases.Select(x => _mediator.Send(new GetBankruptcyCaseListingReact.Request(x, subjurisdictionCache)).Result).ToList();

            var pagination = new Pagination
            {
                CurrentPage = request.PageNumber, // 1-based request page number
                ItemsPerPage = pageSize,
                TotalItems = totalResults
            };
            return new ReactPageableResponseListModel<BankruptcyCaseListingReactModel>(list, pagination, Alert.Empty());
        }

        protected override ReactPageableResponseListModel<BankruptcyCaseListingReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactPageableResponseListModel<BankruptcyCaseListingReactModel>
                {
                    Alert = alert
                };
            }
            return Search(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactPageableResponseListModel<BankruptcyCaseListingReactModel>>
        {
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [TsNotNull, NotNull]
            public string Query { get; set; } = "";
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageNumber { get; set; } 
        }
    }
}