using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetImportAccountsMatchingAccounts : RequestHandler<GetImportAccountsMatchingAccounts.Request, ImportAccountsModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetImportAccountsMatchingAccounts(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        // ReSharper disable SuggestBaseTypeForParameter
        private ImportAccountsModel Get([NotNull] Jurisdiction jurisdiction, string accountNumbers, string geoNumbers, [CanBeNull] Hold hold)
        // ReSharper restore SuggestBaseTypeForParameter
        {
            var result = _mediator.Send(new SetupImportAccountsAngular.Request(jurisdiction.Key, hold?.Key, accountNumbers, geoNumbers:geoNumbers)).Result;

            var hasAccountNumbers = !string.IsNullOrEmpty(accountNumbers);
            var hasGeoNumbers = !string.IsNullOrEmpty(geoNumbers);
            if (!hasAccountNumbers && !hasGeoNumbers)
            {
                result.Alert = Alert.Failure("Paste the account/geo numbers you want to update - one per line.");
                return result; // initial call
            }

            if (hasAccountNumbers)
            {
                GetAccountInfoUsingAccountNumbers(jurisdiction, accountNumbers.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries), result);
            }
            else // if (hasGeoNumbers)
            {
                GetAccountInfoUsingGeoNumbers(jurisdiction, geoNumbers.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries), result);
            }

            return result;
        }

        private void GetAccountInfoUsingAccountNumbers(Jurisdiction jurisdiction, IEnumerable<string> accountNumbers, ImportAccountsModel result)
        {
            var trimmedRequestedAccountNumberToOrderLookup = accountNumbers
                .Select((x, i) => new { Index = i, AccountNumber = TrimAccountNumber(x) })
                .GroupBy(x => x.AccountNumber)
                .ToDictionary(x => x.Key, x => x.First().Index);

            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);
            var userCache = _mediator.CreateUserCache();
            List<string> matchingAccountKeys;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<PropertyAccountHashIndexRow, PropertyAccountHashIndex>()
                    .Where(x => x.JurisdictionKey == jurisdiction.Key)
                    .ProjectInto<PropertyAccountHashIndexRow>();

                matchingAccountKeys = session
                    .GetAllFrom(query)
                    .ToList()
                    .Where(x => trimmedRequestedAccountNumberToOrderLookup.ContainsKey(TrimAccountNumber(x.AccountNumber)))
                    .Select(x => x.Key)
                    .ToList();
            }

            var queryModel = new SubstantialListQueryModel
            {
                AccountsWithNoAttorneyFees = Option_IncludeExclude.Include,
                NonDelinquent = Option_IncludeExclude.Include,
                Jurisdiction = jurisdiction,
                PageSize = 10000
            };

            var accounts = _mediator.Send(new GetEnterprisePropertyAccountsInOrder.Request(matchingAccountKeys)).Result
                .Where(x => !(x is null))
                .Select(x => _mediator.Send(new ConvertEnterprisePropertyAccountToPropertyAccountSearchAngularModel.Request(x, queryModel.Jurisdiction, null, queryModel, userCache, subjurisdictionCache)).Result)
                .ToList();

            result.AccountInfo = accounts
                .OrderBy(x => trimmedRequestedAccountNumberToOrderLookup[TrimAccountNumber(GetAccountNumberFromEnterprisePropertyAccountId(x.EnterprisePropertyAccountId))])
                .ToList();

            var trimmedMatchedAccountNumbers = accounts
                .Select(x => TrimAccountNumber(GetAccountNumberFromEnterprisePropertyAccountId(x.EnterprisePropertyAccountId)))
                .ToHashSet();

            var missing = trimmedRequestedAccountNumberToOrderLookup.Keys.Where(x => !trimmedMatchedAccountNumbers.Contains(x)).ToList();
            result.MissingNumbers = missing;
            return;

            string TrimAccountNumber(string accountNumber)
            {
                return accountNumber.TrimStart('0');
            }

            string GetAccountNumberFromEnterprisePropertyAccountId(string enterprisePropertyAccountId)
            {
                return enterprisePropertyAccountId.Split('_')[1];
            }
        }

        private void GetAccountInfoUsingGeoNumbers(Jurisdiction jurisdiction, IEnumerable<string> geoNumbers, ImportAccountsModel result)
        {
            var trimmedRequestedGeoNumberToOrderLookup = geoNumbers
                .Select((x, i) => new { Index = i, GeoNumber = TrimGeoNumber(x) })
                .GroupBy(x => x.GeoNumber)
                .ToDictionary(x => x.Key, x => x.First().Index);

            List<string> matchingAccountKeys;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<PropertyAccountHashIndexRow, PropertyAccountHashIndex>()
                    .Where(x => x.JurisdictionKey == jurisdiction.Key)
                    .ProjectInto<PropertyAccountHashIndexRow>();

                matchingAccountKeys = session
                    .GetAllFrom(query)
                    .ToList()
                    .Where(x => trimmedRequestedGeoNumberToOrderLookup.ContainsKey(TrimGeoNumber(x.GeoNumber)))
                    .Select(x => x.Key)
                    .ToList();
            }

            var queryModel = new SubstantialListQueryModel
            {
                AccountsWithNoAttorneyFees = Option_IncludeExclude.Include,
                NonDelinquent = Option_IncludeExclude.Include,
                Jurisdiction = jurisdiction,
                PageSize = 10000
            };
            var userModels = _mediator.CreateUserCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var accounts = _mediator.Send(new GetEnterprisePropertyAccountsInOrder.Request(matchingAccountKeys)).Result
                .Where(x => !(x is null))
                .Select(x => _mediator.Send(new ConvertEnterprisePropertyAccountToPropertyAccountSearchAngularModel.Request(x, queryModel.Jurisdiction, null, queryModel, userModels, subjurisdictionCache)).Result)
                .ToList();

            result.AccountInfo = accounts
                .OrderBy(x => trimmedRequestedGeoNumberToOrderLookup[TrimGeoNumber(x.GeoNumber)])
                .ToList();

            var trimmedMatchedGeoNumbers = accounts
                .Select(x => x.GeoNumber.TrimStart('0'))
                .ToHashSet();

            var missing = trimmedRequestedGeoNumberToOrderLookup.Keys.Where(x => !trimmedMatchedGeoNumbers.Contains(x.TrimStart('0'))).ToList();
            result.MissingNumbers = missing;
            return;

            string TrimGeoNumber(string geoNumber)
            {
                return geoNumber.TrimStart('0');
            }
        }

        protected override ImportAccountsModel Handle(Request request)
        {
            return Get(request.Jurisdiction, request.AccountNumbers, request.GeoNumbers, request.Hold);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ImportAccountsModel>
        {
            public Jurisdiction Jurisdiction { get; }
            public string AccountNumbers { get; }
            public string GeoNumbers { get; }
            public Hold Hold { get; }

            public Request([NotNull] Jurisdiction jurisdiction, string accountNumbers, string geoNumbers, [CanBeNull] Hold hold)
            {
                Jurisdiction = jurisdiction;
                AccountNumbers = accountNumbers;
                GeoNumbers = geoNumbers;
                Hold = hold;
            }

        }
    }

    public interface IHaveImportAccountsSearchFields
    {
        [NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; }
        [CanBeNull]
        string AccountNumbers { get; }
        [CanBeNull]
        string GeoNumbers { get; }
        [CanBeNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeKey)]
        DropDownListRequestModelHavingSelectedValueWithKey HoldType { get; }
    }
}