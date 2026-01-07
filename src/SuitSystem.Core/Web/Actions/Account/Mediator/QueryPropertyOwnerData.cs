using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.SubstantialList;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class QueryPropertyOwnerData : RequestHandler<QueryPropertyOwnerData.Request, IEnumerable<Tuple<PropertyOwnerSearchModel, IList<EnterprisePropertyAccount>>>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public QueryPropertyOwnerData(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<Tuple<PropertyOwnerSearchModel, IList<EnterprisePropertyAccount>>> Fetch(DocumentSessionQueryWrapper querySession, SubstantialListQueryModel queryModel, IReadOnlyCollection<string> subjurisdictionKeys, PropertyOwnersUsage usage, [CanBeNull] IReadOnlyCollection<string> selectedEnterprisePropertyAccountIds)
        {
            var userModels = _mediator.CreateUserCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            foreach (var owner in GetOwnersWithFilteredAccounts(querySession, queryModel))
            {
                if (owner.AccountCount == 0)
                {
                    continue;
                }

                var enterprisePropertyAccounts = owner.PropertyAccounts;
                if (!(selectedEnterprisePropertyAccountIds is null) && selectedEnterprisePropertyAccountIds.Any())
                {
                    // ReSharper disable once PossibleNullReferenceException
                    enterprisePropertyAccounts = enterprisePropertyAccounts.Where(x => selectedEnterprisePropertyAccountIds.Contains(x.EnterprisePropertyAccountId)).ToList();
                    if (!enterprisePropertyAccounts.Any())
                    {
                        continue; // they were Filtered out
                    }
                }

                var result = new PropertyOwnerSearchModel
                {
                    PropertyAccounts = enterprisePropertyAccounts.Take(50).Select(y => _mediator.Send(new ConvertEnterprisePropertyAccountToPropertyAccountSearchAngularModel.Request(y, queryModel.Jurisdiction, subjurisdictionKeys, queryModel, userModels, subjurisdictionCache)).Result).ToList(),
                    OwnerKey = owner.OwnerKey,
                    OwnerName = owner.OwnerName,
                    Address = owner.OwnerAddress,
                    OwnerAddress = _mediator.Send(new ConvertAddressToString.Request(owner.OwnerAddress)).Result,
                    TotalPropertyAccountCount = owner.AccountCount,
                    FilteredPropertyAccountCount = enterprisePropertyAccounts.Count
                };

                var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(queryModel)).Result;
                foreach (var amountDue in enterprisePropertyAccounts.Select(enterprisePropertyAccount => _mediator.Send(new GetCalculatedAmountsDue.Request(enterprisePropertyAccount, subjurisdictionKeys, calculationDate, queryModel.AccountsWithNoAttorneyFees, queryModel.NonDelinquent, queryModel.TaxYearFrom, queryModel.TaxYearTo, subjurisdictionCache)).Result))
                {
                    result.BaseTax += amountDue.BaseTax;
                    result.TotalDue += amountDue.TotalDue;
                }

                if (!(queryModel.AmountType is null))
                {
                    var rangeTo = queryModel.AmountDueRangeTo ?? decimal.MaxValue;
                    if (queryModel.AmountType == AmountType.BaseTax && !((!queryModel.AmountDueRangeFrom.HasValue || result.BaseTax >= queryModel.AmountDueRangeFrom) && result.BaseTax <= rangeTo))
                    {
                        continue;
                    }

                    if (queryModel.AmountType == AmountType.TotalDue && !((!queryModel.AmountDueRangeFrom.HasValue || result.TotalDue >= queryModel.AmountDueRangeFrom) && result.TotalDue <= rangeTo))
                    {
                        continue;
                    }
                }

                if (usage == PropertyOwnersUsage.AccountExport)
                {
                    result.PropertyAccounts = null;
                }

                yield return new Tuple<PropertyOwnerSearchModel, IList<EnterprisePropertyAccount>>(result, usage == PropertyOwnersUsage.AccountExport ? enterprisePropertyAccounts : null);
            }
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static IRavenQueryable<PropertyOwnerRow> BuildOwnerQuery(DocumentSessionQueryWrapper querySession, SubstantialListQueryModel queryModel, Jurisdiction jurisdiction)
        {
            var query = querySession.QueryMapReduce<PropertyOwnerRow, PropertyOwnerIndex>()
                .Where(y => y.JurisdictionKeys.Any(z => z == jurisdiction.Key));

            query = query.QueryOnCurrentNextWorkableTotalDue(queryModel);
            query = query.QueryOnCurrentNextTotalDue(queryModel);
            query = query.QueryOnCurrentNextDelinquentTaxes(queryModel);
            query = query.QueryOnCurrentNextWorkingTotalDueBySubjurisdiction(queryModel);
            query = query.QueryOnCurrentNextTotalDueBySubjurisdiction(queryModel);
            query = query.QueryOnCurrentNextDelinquentTaxesBySubjurisdiction(queryModel);
            query = query.QueryOnSelectedSubjurisdictions(queryModel);

            query = query.FilterOnAmountType(queryModel);
            query = query.FilterOnSelectedSubjurisdiction(queryModel);
            query = query.QueryOnExcludeOrOnlySuits(queryModel);
            query = query.QueryOnExcludeOrOnlyBankruptcies(queryModel);
            query = query.QueryOnExcludeOrOnlyJudgments(queryModel);
//			query = query.QueryOnExcludeOrOnlyReturns(queryModel);
            query = query.QueryOnExcludeOrOnlyQuarterPayCurrentYearAccounts(queryModel);
            query = query.QueryOnExcludedHolds(queryModel);
            query = query.QueryOnRequiredHolds(queryModel);

            query = query.QueryOnSelectedPropertyTypes(queryModel);

            query = query.QueryOnCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnCannotOweAnyTaxesAfter(queryModel);
            query = query.QueryOnMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnRealPropertyTypeCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnRealPropertyTypeMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnPersonalPropertyTypeCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnPersonalPropertyTypeMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnOilPropertyTypeCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnOilPropertyTypeMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnOtherPropertyTypeCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnOtherPropertyTypeMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnUnknownPropertyTypeCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnUnknownPropertyTypeMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnMobileHomePropertyTypeCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnMobileHomePropertyTypeMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnMustOweIn(queryModel);

            query = query.FilterOnSelectedPropertyType(queryModel);
            query = query.FilterOnSelectedHold(queryModel);

            query = query.OrderInRaven(queryModel);

            return query;
        }

        private IEnumerable<PropertyOwnerRow> GetOwnersWithFilteredAccounts(DocumentSessionQueryWrapper querySession, SubstantialListQueryModel queryModel)
        {
            var query = BuildOwnerQuery(querySession, queryModel, queryModel.Jurisdiction);
            var ownerLookup = querySession.GetAllFrom(query, uint.MaxValue)
                .ToDictionary(x => x.OwnerKey, x => x);

            var queryAllAccountsInJurisdiction = querySession.Query<PropertyAccountRow, PropertyAccountIndex>()
                .Where(x => x.JurisdictionKey == queryModel.Jurisdiction.Key)
                .OrderInRaven(new SubstantialListQueryModel { SortBy = Option_SortBy.OwnerKey })
                .OfType<EnterprisePropertyAccount>();

            foreach (var accounts in querySession.GetAllFrom(queryAllAccountsInJurisdiction).Group((a, b) => a.OwnerKey == b.OwnerKey))
            {
                var ownerAccounts = accounts.ToList();
                var currentOwnerKey = ownerAccounts.First().OwnerKey;
                if (!ownerLookup.TryGetValue(currentOwnerKey, out var owner))
                {
                    continue;
                }

                ownerLookup.Remove(currentOwnerKey);

                var enterprisePropertyAccounts = _mediator.Send(new FilterIEnumerableOfEnterprisePropertyAccounts.Request(queryModel, ownerAccounts)).Result.ToList();
                if (!enterprisePropertyAccounts.Any())
                {
                    continue; // they were all filtered out
                }

                owner.PropertyAccounts = enterprisePropertyAccounts;
                yield return owner;
            }
        }

        protected override IEnumerable<Tuple<PropertyOwnerSearchModel, IList<EnterprisePropertyAccount>>> Handle(Request request)
        {
            return Fetch(request.SessionQuery, request.QueryModel, request.SubjurisdictionKeys, request.Usage, request.SelectedEnterprisePropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Tuple<PropertyOwnerSearchModel, IList<EnterprisePropertyAccount>>>>
        {
            public Request(DocumentSessionQueryWrapper querySession, SubstantialListQueryModel queryModel, IReadOnlyCollection<string> subjurisdictionKeys, PropertyOwnersUsage usage, [CanBeNull] IReadOnlyCollection<string> selectedEnterprisePropertyAccountIds)
            {
                SessionQuery = querySession;
                QueryModel = queryModel;
                SubjurisdictionKeys = subjurisdictionKeys;
                Usage = usage;
                SelectedEnterprisePropertyAccountIds = selectedEnterprisePropertyAccountIds;
            }

            public DocumentSessionQueryWrapper SessionQuery { get; }
            public SubstantialListQueryModel QueryModel { get; }
            public IReadOnlyCollection<string> SubjurisdictionKeys { get; }
            public PropertyOwnersUsage Usage { get; }
            [CanBeNull]
            public IReadOnlyCollection<string> SelectedEnterprisePropertyAccountIds { get; }
        }
    }

    public enum PropertyOwnersUsage
    {
        SubstantialList = 0,
        SubstantialListDownload = 1,
        AccountExport = 2
    }
}