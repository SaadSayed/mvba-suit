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
    public sealed class AdvancedSearchBankruptciesReact : RequestHandler<AdvancedSearchBankruptciesReact.Request, ReactPageableResponseListModel<BankruptcyCaseListingReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public AdvancedSearchBankruptciesReact(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactPageableResponseListModel<BankruptcyCaseListingReactModel> Search(IHaveBankruptcyCaseSearchFieldsReact searchModel)
        {
            var (searchQueryModel,searchQueryModelAlert) = _mediator.Send(new TryGetBankruptcyCaseSearchQueryModelOrAlertReact.Request(searchModel)).Result;
            if (searchQueryModel is null)
            {
                return new ReactPageableResponseListModel<BankruptcyCaseListingReactModel>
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

                    var result2= GetResults(cases.Skip((searchQueryModel.PageNumber - 1) * pageSize).Take(pageSize).ToList());

                    var pagination2 = new Pagination
                    {
                        CurrentPage = searchQueryModel.PageNumber, // 1-based
                        ItemsPerPage = pageSize,
                        TotalItems = stats.TotalResults
                    };
                    return new ReactPageableResponseListModel<BankruptcyCaseListingReactModel>(result2, pagination2, Alert.Empty());
                }

                if (searchQueryModel.SortBy == BankruptcySearchSortBy.DateFiled)
                {
                    cases = query
                        .Skip((searchQueryModel.PageNumber - 1) * pageSize)
                        .Take(pageSize).ToList();
                    var result2 = GetResults(cases);

                    var pagination2 = new Pagination
                    {
                        CurrentPage = searchQueryModel.PageNumber, // 1-based
                        ItemsPerPage = pageSize,
                        TotalItems = stats.TotalResults
                    };
                    return new ReactPageableResponseListModel<BankruptcyCaseListingReactModel>(result2, pagination2, Alert.Empty());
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

                cases = cases.Skip((searchQueryModel.PageNumber - 1) * pageSize)
                    .Take(pageSize).ToList();
                var result3 = GetResults(cases);

                var pagination = new Pagination
                {
                    CurrentPage = searchQueryModel.PageNumber, // 1-based
                    ItemsPerPage = pageSize,
                    TotalItems = stats.TotalResults
                };
                return new ReactPageableResponseListModel<BankruptcyCaseListingReactModel>(result3, pagination, Alert.Success(result3.Any() ? "" : "No matching results found."));
            }
        }

        private IList<BankruptcyCaseListingReactModel> GetResults(IEnumerable<RavenBankruptcyCase> cases)
        {
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var list = cases.Select(x => _mediator.Send(new GetBankruptcyCaseListingReact.Request(x, subjurisdictionCache)).Result).ToList();
            return list;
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
        public sealed class Request : IRequest<ReactPageableResponseListModel<BankruptcyCaseListingReactModel>>, IHaveBankruptcyCaseSearchFieldsReact
        {
            [TsNotNull]
            public IList<string> ChapterTypes { get; set; } = new List<string>();
            [TsNotNull]
            public IList<string> BankruptcyStatusTypes { get; set; } = new List<string>();
            [TsNotNull]
            public IList<string> ActivityTypes { get; set; } = new List<string>();
            [TsNotNull]
            public IList<string> Claimants { get; set; } = new List<string>();
            [TsNotNull]
            public string ClaimantType { get; set; } = SuitSystem.Core.Web.Models.JSON.ClaimantType.Both.Key;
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
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageNumber { get; set; }
            [TsNotNull]
            public IList<string> AssetTypes { get; set; } = new List<string>();
            [TsNotNull]
            public string SortBy { get; set; } = BankruptcySearchSortBy.GetDefault().Key;
            [TsNotNull]
            public IList<string> Courts { get; set; } = new List<string>();
        }
    }
}