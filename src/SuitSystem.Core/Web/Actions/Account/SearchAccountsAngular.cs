using System.Collections.Generic;
using System.Linq;
using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class SearchAccountsAngular : RequestHandler<SearchAccountsAngular.Request, PropertyAccountSearchResponseModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchAccountsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertyAccountSearchResponseModel Search(
            string jurisdictionKey,
            string searchName,
            string searchAccountNumber,
            string searchGeoNumber,
            bool includeZeroDue,
            int pageSize,
            int pageNumber,
            List<KeyValue> jurisdictions,
            int? taxCalculationMonth,
            int? taxCalculationYear)
        {

            var requestModel = new GenerateAccountExportToCsvAngular.Request
            {
                Jurisdiction = jurisdictionKey is null ? null : new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = new SelectedValueWithKey { Key = jurisdictionKey } },
                Jurisdictions = jurisdictions.Select(x => new SelectedValueWithKey { Key = x.Key }).ToList(),
                SearchName = searchName,
                SearchAccountNumber = searchAccountNumber,
                SearchGeoNumber = searchGeoNumber,
                IncludeZeroDue = includeZeroDue,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TaxCalculationMonth = taxCalculationMonth is null ? null : new DropDownListRequestModelHavingSelectedValueWithId { SelectedValue = GetMonthsDropDownList.GetSelectedValueWithId(taxCalculationMonth) },
                TaxCalculationYear = taxCalculationYear.HasValue ? taxCalculationYear.ToString() : null
            };
            var (substantialListQueryModel, substantialListQueryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelOrAlert.Request(requestModel)).Result;
            if (substantialListQueryModel is null)
            {
                return new PropertyAccountSearchResponseModel
                {
                    Alert = substantialListQueryModelAlert
                };
            }
            var response = _mediator.Send(new GetPropertyAccountsForSearchAngular.Request(substantialListQueryModel)).Result;
            var resultCount = response.TotalCount == 0 ? "0" : response.TotalCount.ToString("###,###,###");
            response.ReturnResultsMessage = $"Search returned {resultCount} results";
            response.Alert = Alert.Success("");

            return response;
        }

        protected override PropertyAccountSearchResponseModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new PropertyAccountSearchResponseModel
                {
                    Alert = alert
                };
            }

            if (string.IsNullOrEmpty(request.SearchAccountNumber) &&
                string.IsNullOrEmpty(request.SearchGeoNumber) &&
                string.IsNullOrEmpty(request.SearchName) &&
                string.IsNullOrEmpty(request.JurisdictionKey))
            {
                return new PropertyAccountSearchResponseModel
                {
                    ReturnResultsMessage = "You must select a Jurisdiction, or enter a value in one of the search fields.",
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
            if (!string.IsNullOrEmpty(request.TaxCalculationYear))
            {
                taxCalculationYear = request.TaxCalculationYear.GetYear();
            }

            int? taxCalculationMonth = null;
            if (!string.IsNullOrEmpty(request.TaxCalculationMonth))
            {
                taxCalculationMonth = request.TaxCalculationMonth.GetMonth();
            }

            return Search(request.JurisdictionKey, request.SearchName, request.SearchAccountNumber, request.SearchGeoNumber, request.IncludeZeroDue, request.PageSize, request.PageNumber, jurisdictions, taxCalculationMonth, taxCalculationYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertyAccountSearchResponseModel>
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
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(Tract))]
            public string TractId { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public string TaxCalculationMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; }
        }
    }
}