using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class SearchAccountsReact : RequestHandler<SearchAccountsReact.Request, ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchAccountsReact(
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
            List<KeyValue> jurisdictions,
            int? taxCalculationMonth,
            int? taxCalculationYear,
            string pagingDataKey)
        {

            var requestModel = new GenerateAccountExportToCsvAngular.Request
            {
                Jurisdiction = jurisdictionKey is null ? null : new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = new SelectedValueWithKey { Key = jurisdictionKey } },
                Jurisdictions = jurisdictions.Select(x => new SelectedValueWithKey { Key = x.Key }).ToList(),
                SearchName = searchName,
                SearchAccountNumber = searchAccountNumber,
                SearchGeoNumber = searchGeoNumber,
                IncludeZeroDue = includeZeroDue,
                PageNumber = pageNumber - 1, // convert 1-based to 0-based
                PageSize = pageSize,
                TaxCalculationMonth = taxCalculationMonth is null ? null : new DropDownListRequestModelHavingSelectedValueWithId { SelectedValue = GetMonthsDropDownList.GetSelectedValueWithId(taxCalculationMonth) },
                TaxCalculationYear = taxCalculationYear.HasValue ? taxCalculationYear.ToString() : null
            };
            var (substantialListQueryModel, substantialListQueryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelOrAlert.Request(requestModel)).Result;
            if (substantialListQueryModel is null)
            {
                return new ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>
                {
                    Alert = substantialListQueryModelAlert
                };
            }

            var pagingDataIsStored = true;
            var accountPagingData = _mediator.TryGetEntryFromSession<AccountPagingData>(pagingDataKey);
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
            var resultCount = response.Pagination is null || response.Pagination.TotalItems == 0 ? "0" : response.Pagination.TotalItems.ToString("###,###,###");
            response.Alert = Alert.Success($"Search returned {resultCount} results");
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

            var jurisdictions = new List<KeyValue>();
            if (!(request.CaseId is null))
            {
                var @case= _mediator.GetSuitCase(request.CaseId); // checked
                jurisdictions = _mediator.Send(new GetJurisdictionsForCase.Request(@case.Id)).Result;
            }
            if (!(request.TractId is null))
            {
                var tract = _mediator.GetTract(request.TractId); // checked
                jurisdictions = _mediator.Send(new GetJurisdictionsForTract.Request(tract)).Result;
            }

            int? taxCalculationYear = null;
            int? taxCalculationMonth = null;
            
            var pagingDataKey = $"{request.JurisdictionKey ?? ""}|{request.SearchName ?? ""}|{request.SearchAccountNumber ?? ""}|{request.SearchGeoNumber}|{request.IncludeZeroDue}|{request.CaseId}|{request.TractId}";

            return Search(request.JurisdictionKey, request.SearchName, request.SearchAccountNumber, request.SearchGeoNumber, request.IncludeZeroDue, request.PageSize, request.PageNumber, jurisdictions, taxCalculationMonth, taxCalculationYear, pagingDataKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>>
        {
            [TsNull, CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; set; }
            [TsNull, CanBeNull]
            public string SearchName { get; set; }
            [TsNull, CanBeNull]
            public string SearchAccountNumber { get; set; }
            [TsNull, CanBeNull]
            public string SearchGeoNumber { get; set; }
            public bool IncludeZeroDue { get; set; }
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageNumber { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(Tract))]
            public string TractId { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; }
        }
    }
}