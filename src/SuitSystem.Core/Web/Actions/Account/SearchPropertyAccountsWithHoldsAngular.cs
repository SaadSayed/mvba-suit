using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class SearchPropertyAccountsWithHoldsAngular : RequestHandler<SearchPropertyAccountsWithHoldsAngular.Request, AccountsWithHoldsSearchResponseModel>
    {
        private const string AccountsWithHoldsPagingDataKey = nameof(SearchPropertyAccountsWithHoldsAngular) + "PagingData";
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchPropertyAccountsWithHoldsAngular(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private AccountsWithHoldsSearchResponseModel Search(IHaveHoldReportFields request)
        {
            var searchModel = new AccountsWithHoldsQueryModel();
            {
                if (request.PageSize < 0)
                {
                    return new AccountsWithHoldsSearchResponseModel
                    {
                        Alert = Alert.Failure("Page size must be non-negative.")
                    };
                }

                searchModel.PageSize = request.PageSize == 0 ? GetMenuModel.PageSize : request.PageSize;
            }

            {
                if (request.PageNumber < 0) // zero based
                {
                    return new AccountsWithHoldsSearchResponseModel
                    {
                        Alert = Alert.Failure("Page number must be non-negative.")
                    };
                }

                searchModel.PageNumber = request.PageNumber;
            }

            {
                var jurisdiction = _mediator.GetJurisdiction(request.Jurisdiction.SelectedValue.Key ?? request.Jurisdiction.SelectedValue.Id.ToString()); // checked
                searchModel.Jurisdiction = jurisdiction;
            }

            {
                var requiredHoldKeys = request.Holds.Where(x => x.Selected).Select(x => x.Key).ToList(); // checked

                searchModel.IncludedHoldKeys = requiredHoldKeys.ToList();
            }

            {
                if (!(request.RangeFrom is null) && !(request.RangeTo is null) && request.RangeFrom > request.RangeTo)
                {
                    return new AccountsWithHoldsSearchResponseModel
                    {
                        Alert = Alert.Failure("Invalid amount due range - From-amount must be less than To-amount.")
                    };
                }

                searchModel.AmountDueRangeFrom = request.RangeFrom;
                searchModel.AmountDueRangeTo = request.RangeTo;
            }

            searchModel.Users = GetUsersMultiSelect.TryGetSelectedUsers(request.Users).Select(x => x.Key).ToList();

            {
                if (!(request.SortBy1?.SelectedValue is null) && !string.IsNullOrEmpty(request.SortBy1.SelectedValue.Key))
                {
                    searchModel.SortBy.Add(request.SortBy1.SelectedValue.Key);
                }

                if (!(request.SortBy2 is null) && !string.IsNullOrEmpty(request.SortBy2.Key))
                {
                    searchModel.SortBy.Add(request.SortBy2.Key);
                }

                if (!(request.SortBy3 is null) && !string.IsNullOrEmpty(request.SortBy3.Key))
                {
                    searchModel.SortBy.Add(request.SortBy3.Key);
                }
            }

            {
                if (!(request.OrderBy?.SelectedKey is null) && !string.IsNullOrEmpty(request.OrderBy.SelectedKey))
                {
                    searchModel.OrderBy = OrderDirection.GetFor(request.OrderBy.SelectedKey).Key;
                }
            }

            if (request.NewSearch)
            {
                _mediator.Send(new RemoveEntryFromSession.Request(AccountsWithHoldsPagingDataKey));
            }

            var pagingData = _mediator.TryGetEntryFromSession<AccountPagingData>(AccountsWithHoldsPagingDataKey);
            var response = SearchPropertyAccounts(request, searchModel, pagingData);
            if (request.PageNumber == 0)
            {
                _mediator.Send(new AddEntryToSession.Request(AccountsWithHoldsPagingDataKey, response.PagingData)).Wait();
                response.PagingData = null;
            }

            return response;
        }

        private AccountsWithHoldsSearchResponseModel SearchPropertyAccounts(IHaveHoldReportFields requestModel, AccountsWithHoldsQueryModel searchModel, AccountPagingData accountPagingData)
        {
            var response = SearchPropertyAccounts(searchModel, accountPagingData);
            response.RequestModel = requestModel;
            var resultCount = response.TotalCount == 0 ? "0" : response.TotalCount.ToString("###,###,###");
            response.ReturnResultsMessage = $"Search returned {resultCount} results";
            return response;
        }

        private AccountsWithHoldsSearchResponseModel SearchPropertyAccounts([NotNull] AccountsWithHoldsQueryModel queryModel, [CanBeNull] AccountPagingData pagingData)
        {
            var userCache = _mediator.CreateUserCache();
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = BuildQuery(session, queryModel)
                    .Statistics(out var stats);

                var items = Queryable.Take(query.Skip(queryModel.PageNumber * queryModel.PageSize), queryModel.PageSize).OfType<HoldReportIndex.HoldReportSearchFields>().ToList();
                var totalCount = stats.TotalResults;
                var page = items.Select(x => _mediator.Send(new ConvertToAccountHoldInfo.Request(x, userCache)).Result).ToList();

                return new AccountsWithHoldsSearchResponseModel
                {
                    PageSize = queryModel.PageSize,
                    List = page,
                    TotalCount = totalCount,
                    PagingData = pagingData
                };
            }
        }

        private IRavenQueryable<HoldReportIndex.HoldReportSearchFields> BuildQuery(DocumentSessionQueryWrapper querySession, AccountsWithHoldsQueryModel queryModel)
        {
            var query = _ravenDbRepository.Query<HoldReportIndex.HoldReportSearchFields, HoldReportIndex>(querySession);
            if (!(queryModel.Jurisdiction is null))
            {
                query = query.Where(x => x.JurisdictionKey == queryModel.Jurisdiction.Key);
            }
            else if (queryModel.Jurisdictions?.Any() == true)
            {
                query = query.Where(x => x.JurisdictionKey.In(queryModel.Jurisdictions));
            }

            query = QueryOnHoldUser(query, queryModel);
            query = QueryOnAmountRange(query, queryModel);
            query = QueryOnIncludedHolds(query, queryModel);
            query = _mediator.Send(new HoldQuerySearchSortBy.Request(queryModel, query)).Result;

            return query.ProjectInto<HoldReportIndex.HoldReportSearchFields>();
        }

        private static IRavenQueryable<HoldReportIndex.HoldReportSearchFields> QueryOnAmountRange(IRavenQueryable<HoldReportIndex.HoldReportSearchFields> query, AccountsWithHoldsQueryModel queryModel)
        {
            if (queryModel.AmountDueRangeFrom >= 0 || queryModel.AmountDueRangeTo >= 0)
            {
                if (queryModel.AmountDueRangeFrom >= 0 && queryModel.AmountDueRangeTo >= 0)
                {
                    query = query.Where(x => x.BaseTax >= queryModel.AmountDueRangeFrom && x.BaseTax <= queryModel.AmountDueRangeTo);
                }
                else if (queryModel.AmountDueRangeFrom >= 0)
                {
                    query = query.Where(x => x.BaseTax >= queryModel.AmountDueRangeFrom);
                }
                else if (queryModel.AmountDueRangeTo >= 0)
                {
                    query = query.Where(x => x.BaseTax <= queryModel.AmountDueRangeTo);
                }
            }

            return query;
        }

        private static IRavenQueryable<HoldReportIndex.HoldReportSearchFields> QueryOnIncludedHolds(IRavenQueryable<HoldReportIndex.HoldReportSearchFields> query, AccountsWithHoldsQueryModel queryModel)
        {
            if (queryModel.IncludedHoldKeys.Any())
            {
                query = query.Where(x => x.HoldKey.In(queryModel.IncludedHoldKeys) == true);
            }

            return query;
        }

        private static IRavenQueryable<HoldReportIndex.HoldReportSearchFields> QueryOnHoldUser(IRavenQueryable<HoldReportIndex.HoldReportSearchFields> query, AccountsWithHoldsQueryModel queryModel)
        {
            if (!(queryModel.Users is null) && queryModel.Users.Any())
            {
                query = query.Where(x => x.HoldUser.In(queryModel.Users) == true);
            }

            return query;
        }

        protected override AccountsWithHoldsSearchResponseModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AccountsWithHoldsSearchResponseModel
                {
                    Alert = alert
                };
            }
            return Search(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AccountsWithHoldsSearchResponseModel>, IHaveHoldReportFields
        {
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithIdOrKey Jurisdiction { get; set; } = new DropDownListRequestModelHavingSelectedValueWithIdOrKey();
            public bool NewSearch { get; set; }
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
            [TsNotNull]
            public IList<SelectedValueWithKeyAndSelected> Holds { get; set; } = new List<SelectedValueWithKeyAndSelected>();
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            public decimal? RangeFrom { get; set; }
            public decimal? RangeTo { get; set; }
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId Users { get; set; }
            [TsNull]
            public RadioButtonListRequestModelHavingSelectedKey OrderBy { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SortBy1 { get; set; }
            [TsNull]
            public SelectedValueWithKey SortBy2 { get; set; }
            [TsNull]
            public SelectedValueWithKey SortBy3 { get; set; }
        }
    }
}