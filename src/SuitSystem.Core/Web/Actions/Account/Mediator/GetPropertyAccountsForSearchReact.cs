using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using IEnumerableTExtensions = System.Collections.Generic.IEnumerableTExtensions;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertyAccountsForSearchReact : RequestHandler<GetPropertyAccountsForSearchReact.Request, ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPropertyAccountsForSearchReact(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactPageableResponseListModel<PropertyAccountSearchResultReactModel> Get([NotNull] SubstantialListQueryModel queryModel, [CanBeNull] AccountPagingData pagingData)
        {
            HashSet<string> wantedSubjurisdictions = null;
            if (queryModel.SelectSubjurisdictions && queryModel.SubjurisdictionKeys.Count < queryModel.Jurisdiction.Subjurisdictions.Count)
            {
                wantedSubjurisdictions = queryModel.SubjurisdictionKeys.ToHashSet();
            }

            var pageSize = queryModel.PageSize == 0 ? GetMenuModel.PageSize : queryModel.PageSize;
            var userCache = _mediator.CreateUserCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _mediator.Send(new BuildSubstantialListAccountQuery.Request(session, queryModel)).Result
                    .Statistics(out var stats);

                if ((queryModel.Jurisdiction is null && queryModel.Jurisdictions.Count == 0) || 
                    !IEnumerableTExtensions.IsNullOrEmpty(queryModel.SearchName) ||
                    queryModel.AccountsToIgnore.Any())
                {
                    return CustomPaging(queryModel, session, query, null, pageSize, pagingData);
                }

                if ((!(wantedSubjurisdictions is null || wantedSubjurisdictions.Count == 0) && (!(queryModel.AmountType is null) || queryModel.SortBy == Option_SortBy.TotalDueDescending))
                    || !(queryModel.TaxYearFrom is null) || !(queryModel.TaxYearTo is null) || FilterIEnumerableOfEnterprisePropertyAccounts.ShouldUseCustomPaging(queryModel))
                {
                    // ReSharper disable once AssignNullToNotNullAttribute
                    return CustomPaging(queryModel, session, query, wantedSubjurisdictions, pageSize, pagingData);
                }

                var rows = query.Skip(queryModel.PageNumber * pageSize).Take(pageSize).OfType<EnterprisePropertyAccount>().ToList();
                var page = rows
                    .Select(x => _mediator.Send(new ConvertEnterprisePropertyAccountToPropertyAccountSearchReactModel.Request(x, queryModel.Jurisdiction, wantedSubjurisdictions, queryModel, userCache, subjurisdictionCache)).Result)
                    .ToList();
                var filtered = FilterByAmountRange(page, queryModel);
                var ordered = OrderOutsideRaven(filtered, queryModel).ToList();
                var totalCount = stats.TotalResults;

                return new ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>
                {
                    Pagination = new Pagination
                    {
                        CurrentPage = 1,
                        ItemsPerPage = pageSize,
                        TotalItems = totalCount,
                    },
                    Items = ordered
                };
            }
        }

        private static IEnumerable<PropertyAccountSearchResultReactModel> OrderOutsideRaven(IEnumerable<PropertyAccountSearchResultReactModel> propertyAccounts, SubstantialListQueryModel queryModel)
        {
            switch (queryModel.SortBy)
            {
                case Option_SortBy.AccountNumber:
                    return propertyAccounts.OrderBy(x => x.AccountNumber);
                case Option_SortBy.Name:
                    return propertyAccounts.OrderBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
                default: // Option_SortBy.TotalDueDescending
                    return propertyAccounts.OrderByDescending(x => x.TotalDue.ToDecimal()).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
            }
        }

        public static IEnumerable<PropertyAccountSearchResultReactModel> FilterByAmountRange(IEnumerable<PropertyAccountSearchResultReactModel> accounts, SubstantialListQueryModel queryModel)
        {
            return accounts
                .Where(x => !queryModel.AmountDueRangeTo.HasValue ||
                            (queryModel.AmountType == AmountType.TotalDue && x.TotalDue.ToDecimal() <= queryModel.AmountDueRangeTo) ||
                            (queryModel.AmountType == AmountType.BaseTax && x.BaseTax.ToDecimal() <= queryModel.AmountDueRangeTo))
                .Where(x => x.TotalDue.ToDecimal() > 0 || queryModel.ZeroDueAccounts == Option_IncludeExclude.Include);
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private ReactPageableResponseListModel<PropertyAccountSearchResultReactModel> CustomPaging(SubstantialListQueryModel queryModel, DocumentSessionQueryWrapper querySession, IRavenQueryable<PropertyAccountRow> query, [CanBeNull] HashSet<string> wantedSubjurisdictions, int pageSize, AccountPagingData pagingData)
        {
            if (pagingData?.List.Any() != true)
            {
                var ignoredEnterprisePropertyAccountIds = queryModel.AccountsToIgnore.ToHashSet();
                var activeJurisdictionKeys = _mediator.Send(new GetJurisdictionsOrderedByContractSortName.Request()).Result.Where(x => !x.Inactive).Select(x => x.Key).ToHashSet();

                var enterprisePropertyAccounts = querySession.GetAllFrom(query.OfType<EnterprisePropertyAccount>(), uint.MaxValue);
                var activeJurisdictionsOnly = enterprisePropertyAccounts.Where(x => activeJurisdictionKeys.Contains(x.JurisdictionKey));
                var nonIgnoredAccounts = ignoredEnterprisePropertyAccountIds.Any() ? activeJurisdictionsOnly.Where(x => !ignoredEnterprisePropertyAccountIds.Contains(x.EnterprisePropertyAccountId)) : activeJurisdictionsOnly;

                IEnumerable<EnterprisePropertyAccount> filteredByName;
                if (!IEnumerableTExtensions.IsNullOrEmpty(queryModel.SearchName) && queryModel.SearchName.Split(' ').Length > 1)
                {
                    filteredByName = FilterByName(nonIgnoredAccounts, queryModel);
                }
                else
                {
                    filteredByName = nonIgnoredAccounts;
                }

                var updated = FilterIEnumerableOfEnterprisePropertyAccounts.RemoveNonQuarterPayTaxRecords(filteredByName, queryModel, _mediator);
                var populated = _mediator.Send(new PopulateTotalDuesForFiltering.Request(updated, queryModel, queryModel.NonDelinquent == Option_IncludeExclude.Exclude, queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude, wantedSubjurisdictions)).Result.Cast<EnterprisePropertyAccount>();
                var filteredByAmountRange = FilterIEnumerableOfEnterprisePropertyAccounts.FilterByAmountRange(populated, queryModel, wantedSubjurisdictions).ToList();
                var ordered = FilterIEnumerableOfEnterprisePropertyAccounts.OrderOutsideRaven(filteredByAmountRange, queryModel);

                if (pagingData is null)
                {
                    pagingData = new AccountPagingData();
                }
                pagingData.List = ordered.Select(x => x.EnterprisePropertyAccountId).ToList();
            }

            var enterprisePropertyAccountIds = pagingData.List.Skip(queryModel.PageNumber * pageSize).Take(pageSize).ToList();
            var userCache = _mediator.CreateUserCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            var responseModel = new ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>
            {
                Pagination = new Pagination
                {
                    CurrentPage = pagingData.TotalCount == 0 ? 0 : queryModel.PageNumber + 1,
                    ItemsPerPage = pageSize,
                    TotalItems = pagingData.TotalCount
                },
                Items = querySession.Query<PropertyAccountRow, PropertyAccountIndex>()
                    .Where(y => y.EnterprisePropertyAccountId.In(enterprisePropertyAccountIds))
                    .Take(pageSize)
                    .OfType<EnterprisePropertyAccount>().ToList()
                    .Select(x => _mediator.Send(new ConvertEnterprisePropertyAccountToPropertyAccountSearchReactModel.Request(x, queryModel.Jurisdiction, wantedSubjurisdictions, queryModel, userCache, subjurisdictionCache)).Result)
                    .OrderBy(x => enterprisePropertyAccountIds.IndexOf(x.EnterprisePropertyAccountId))
                    .ToList(),
            };

            return responseModel;
        }

        public static IEnumerable<EnterprisePropertyAccount> FilterByName(IEnumerable<EnterprisePropertyAccount> accounts, SubstantialListQueryModel queryModel)
        {
            var (withoutPunctuation, pairsWithAndWithout) = Core.Extensions.RavenQueryableExtensions.GetSearchTermsForWithAndWithoutPunctuationSearch(queryModel.SearchName);
            // all the words in withoutPunctuation have to match either the ownerName or ownerAddress.CareOf
            // AND either Item1(with) or Item2(without) for all the words in pairsWithAndWithout has to match (the same - either ownerName or ownerAddress.CareOf - whichever the withoutPunctuation words matched)
            return accounts.Where(o =>
                (null != o.OwnerName && withoutPunctuation.All(p => o.OwnerName.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)
                                     && pairsWithAndWithout.All(p => o.OwnerName.IndexOf(p.Item1, StringComparison.InvariantCultureIgnoreCase) != -1
                                                                     || o.OwnerName.RemoveSymbols().IndexOf(p.Item2, StringComparison.InvariantCultureIgnoreCase) != -1))
                || (null != o.OwnerAddress?.CareOf && withoutPunctuation.All(p => o.OwnerAddress.CareOf.RemoveSymbols().IndexOf(p, StringComparison.InvariantCultureIgnoreCase) != -1)
                                                   && pairsWithAndWithout.All(p => o.OwnerAddress.CareOf.IndexOf(p.Item1, StringComparison.InvariantCultureIgnoreCase) != -1
                                                                                   || o.OwnerAddress.CareOf.RemoveSymbols().IndexOf(p.Item2, StringComparison.InvariantCultureIgnoreCase) != -1))
            );
        }

        protected override ReactPageableResponseListModel<PropertyAccountSearchResultReactModel> Handle(Request request)
        {
            return Get(request.QueryModel, request.PagingData);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>>
        {
            public Request([NotNull] SubstantialListQueryModel queryModel, [CanBeNull] AccountPagingData pagingData = null)
            {
                QueryModel = queryModel;
                PagingData = pagingData;
            }

            [NotNull]
            public SubstantialListQueryModel QueryModel { get; }
            [CanBeNull]
            public AccountPagingData PagingData { get; }
        }
    }
}