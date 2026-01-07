using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class AdvancedSearchBankruptciesAngular : RequestHandler<AdvancedSearchBankruptciesAngular.Request, BankruptcyCaseSearchResultsAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public AdvancedSearchBankruptciesAngular(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private BankruptcyCaseSearchResultsAngularModel Search(IHaveBankruptcyCaseSearchFieldsAngular searchModel)
        {
            var (searchQueryModel,searchQueryModelAlert) = _mediator.Send(new TryGetBankruptcyCaseSearchQueryModelOrAlertAngular.Request(searchModel)).Result;
            if (searchQueryModel is null)
            {
                return new BankruptcyCaseSearchResultsAngularModel
                {
                    Alert = searchQueryModelAlert
                };
            }
            var pageSize = searchQueryModel.PageSize == 0 ? GetMenuModel.PageSize : searchQueryModel.PageSize;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenBankruptcyCase, BankruptcyCaseSearchIndex>(session).Statistics(out var stats);
                query = _mediator.Send(new BuildBankruptcyCaseQuery.Request(searchQueryModel, query)).Result;
                var cases = new List<RavenBankruptcyCase>();

                if (!(searchQueryModel.ActivityDateFrom is null) || !(searchQueryModel.ActivityDateTo is null))
                {
                    foreach (var @case in session.GetAllFrom(query, uint.MaxValue))
                    {
                        var dateTo = searchQueryModel.ActivityDateTo;
                        dateTo = dateTo?.AddDays(1).AddMilliseconds(-1); // make sure we get all activity through end of day
                        var result = _mediator.Send(new FilterCaseBasedOnActivityDateRange.Request(@case, searchQueryModel.ActivityDateFrom, dateTo, searchQueryModel.Activities, searchQueryModel.Claimants)).Result;
                        if (!(result is null))
                        {
                            cases.Add(result);
                        }
                    }

                    if (searchQueryModel.SortBy == BankruptcySearchSortBy.TotalClaimed)
                    {
                        cases = cases.OrderByDescending(x => x.TotalClaimed).ToList();
                    }

                    return GetResults(cases.Skip(searchQueryModel.PageNumber * pageSize).Take(pageSize).ToList(), pageSize, cases.Count);
                }

                if (searchQueryModel.SortBy == BankruptcySearchSortBy.DateFiled)
                {
                    cases = query
                        .Skip(searchQueryModel.PageNumber * pageSize)
                        .Take(pageSize).ToList();
                    return GetResults(cases, pageSize, stats.TotalResults);
                }

                if (searchQueryModel.SortBy == BankruptcySearchSortBy.TotalClaimed)
                {
                    var allCases = session.GetAllFrom(query, uint.MaxValue).ToList();
                    allCases.ForEach(SetTotalClaim);
                    cases = allCases.OrderByDescending(x => x.TotalClaimed).ToList();
                }
                else if (searchQueryModel.SortBy == BankruptcySearchSortBy.TotalDue)
                {
                    var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
                    var allCases = session.GetAllFrom(query, uint.MaxValue).ToList();
                    allCases.ForEach(x => SetTotalDue(x, subjurisdictionCache));
                    cases = allCases.OrderByDescending(x => x.TotalDue).ToList();
                }

                var totalCount = cases.Count;
                cases = cases.Skip(searchQueryModel.PageNumber * pageSize)
                    .Take(pageSize).ToList();
                return GetResults(cases, pageSize, totalCount);
            }
        }

        private BankruptcyCaseSearchResultsAngularModel GetResults(IEnumerable<RavenBankruptcyCase> cases, int pageSize, int totalCount)
        {
            var resultsCount = totalCount == 0 ? "0" : totalCount.ToString("###,###,###");
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            return new BankruptcyCaseSearchResultsAngularModel
            {
                TotalCount = totalCount,
                PageSize = pageSize,
                ReturnResultsMessage = $"Search returned {resultsCount} results",
                List = cases.Select(x => _mediator.Send(new GetBankruptcyCaseListingAngular.Request(x, subjurisdictionCache)).Result).ToList()
            };
        }

        private static void SetTotalClaim(RavenBankruptcyCase @case)
        {
            @case.TotalClaimed = @case.GetActiveTracts()
                .SelectMany(y => y.PropertyAccounts)
                .SelectMany(y => y.BankruptcyClaimTaxRecords)
                .Sum(y => y.TotalDue);
        }

        private void SetTotalDue(RavenBankruptcyCase @case, SubjurisdictionCache subjurisdictionCache)
        {
            @case.TotalDue = _mediator.Send(new CalculateCurrentTotalDue.Request(@case, subjurisdictionCache)).Result;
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
        public sealed class Request : IRequest<BankruptcyCaseSearchResultsAngularModel>, IHaveBankruptcyCaseSearchFieldsAngular
        {
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey ChapterTypes { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey BankruptcyStatusTypes { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey ActivityTypes { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey Claimants { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull]
            public RadioButtonListRequestModelHavingSelectedKey ClaimantType { get; set; } = new RadioButtonListRequestModelHavingSelectedKey();
            [TsNull]
            public string FilingDateFrom { get; set; }
            [TsNull]
            public string FilingDateTo { get; set; }
            [TsNull]
            public string StatusDateFrom { get; set; }
            [TsNull]
            public string StatusDateTo { get; set; }
            [TsNull]
            public string ActivityDateFrom { get; set; }
            [TsNull]
            public string ActivityDateTo { get; set; }
            public bool ExcludeCasesWithNoAccounts { get; set; }
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
            [TsNotNull]
            public IList<SelectedValueWithKeyAndSelected> AssetTypes { get; set; } = new List<SelectedValueWithKeyAndSelected>();
            [TsNotNull]
            public RadioButtonListRequestModelHavingSelectedKey SortBy { get; set; } = new RadioButtonListRequestModelHavingSelectedKey();
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId Courts { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
        }
    }
}