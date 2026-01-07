using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class SearchAccountsToAddBankruptcyTractReact : RequestHandler<SearchAccountsToAddBankruptcyTractReact.Request, ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchAccountsToAddBankruptcyTractReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactPageableResponseListModel<PropertyAccountSearchResultReactModel> Search(
            string jurisdictionKey,
            string searchName,
            string searchAccountNumber,
            string searchGeoNumber,
            bool includeZeroDue,
            int pageSize,
            int pageNumber,
            BankruptcyCase bankruptcyCase,
            string pagingDataKey)
        {

            var requestModel = new GenerateAccountExportToCsvAngular.Request
            {
                Jurisdiction = jurisdictionKey is null ? null : new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = new SelectedValueWithKey { Key = jurisdictionKey } },
                Jurisdictions = jurisdictionKey is null ? new SelectedValueWithKey[]{} : new[] { new SelectedValueWithKey { Key = jurisdictionKey } },
                SearchName = searchName,
                SearchAccountNumber = searchAccountNumber,
                SearchGeoNumber = searchGeoNumber,
                IncludeZeroDue = includeZeroDue,
                PageNumber = pageNumber - 1, // convert 1-based to 0-based
                PageSize = pageSize,
                TaxCalculationMonth = null,
                TaxCalculationYear = null
            };
            var (substantialListQueryModel, substantialListQueryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelOrAlert.Request(requestModel)).Result;
            
            if (substantialListQueryModel is null)
            {
                return new ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>
                {
                    Alert = substantialListQueryModelAlert
                };
            }

            var bankruptcyEnterprisePropertyAccountIds = bankruptcyCase.BankruptcyTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Select(x => x.EnterprisePropertyAccountId ?? EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.Jurisdiction.Key, x.AccountNumber))
                .Distinct()
                .ToList();

            substantialListQueryModel.AccountsToIgnore = bankruptcyEnterprisePropertyAccountIds;

            var pagingDataIsStored = true;
            var accountPagingData = _mediator.TryGetEntryFromSession <AccountPagingData>(pagingDataKey);
            if (accountPagingData is null || (accountPagingData.CreateDate - DateTime.Now).Hours > 1)
            {
                accountPagingData = new AccountPagingData();
                pagingDataIsStored = false;
            }

            var response = _mediator.Send(new GetPropertyAccountsForSearchReact.Request(substantialListQueryModel, accountPagingData)).Result;
            if (!pagingDataIsStored)
            {
                _mediator.Send(new AddEntryToSession.Request(pagingDataKey, accountPagingData)).Wait();
            }
            response.Alert = Alert.Empty();
            return response;
        }

        protected override ReactPageableResponseListModel<PropertyAccountSearchResultReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>
                {
                    Alert = alert
                };
            }

            if (string.IsNullOrEmpty(request.SearchAccountNumber) &&
                string.IsNullOrEmpty(request.SearchGeoNumber) &&
                string.IsNullOrEmpty(request.SearchName) &&
                string.IsNullOrEmpty(request.JurisdictionKey))
            {
                return new ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>
                {
                    Alert = Alert.Failure("You must select a Jurisdiction, or enter a value in one of the search fields.")
                };
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId);

            var pagingDataKey = $"{request.JurisdictionKey ?? ""}|{request.SearchName ?? ""}|{request.SearchAccountNumber ?? ""}|{request.SearchGeoNumber}|{request.IncludeZeroDue}|{request.BankruptcyCaseId}";
            
            return Search(request.JurisdictionKey, request.SearchName, request.SearchAccountNumber, request.SearchGeoNumber, request.IncludeZeroDue, request.PageSize, request.PageNumber, bankruptcyCase, pagingDataKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>>
        {
            [TsNull, CanBeNull, ValidationReplaceEmptyStringWithNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; set; }
            [TsNull, CanBeNull, ValidationReplaceEmptyStringWithNull]
            public string SearchName { get; set; }
            [TsNull, CanBeNull, ValidationReplaceEmptyStringWithNull]
            public string SearchAccountNumber { get; set; }
            [TsNull, CanBeNull, ValidationReplaceEmptyStringWithNull]
            public string SearchGeoNumber { get; set; }
            public bool IncludeZeroDue { get; set; }
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageNumber { get; set; }
            [TsNotNull, NotNull, ValidationReplaceEmptyStringWithNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; }
        }
    }
}