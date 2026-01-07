using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSubstantialListQueryModelOrAlert : RequestHandler<TryGetSubstantialListQueryModelOrAlert.Request, Tuple<SubstantialListQueryModel, Alert>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSubstantialListQueryModelOrAlert(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<SubstantialListQueryModel,Alert> Get(IHaveSubstantialListSearchFieldsForExport requestModel)
        {
            var substantialListQueryModel = new SubstantialListQueryModel();

            if (!(requestModel.Jurisdiction?.SelectedValue?.Key is null))
            {
                var (jurisdiction, jurisdictionAlert) = _mediator.TryGetJurisdictionOrAlert(requestModel.Jurisdiction.SelectedValue.Key);
                if (jurisdiction is null)
                {
                    return new Tuple<SubstantialListQueryModel, Alert>(null, jurisdictionAlert);
                }
                substantialListQueryModel.Jurisdiction = jurisdiction;
            }

            var jurisdictionKeys = requestModel.Jurisdictions.Select(x => x.Key).ToList();
            foreach (var jurisdictionKey in jurisdictionKeys)
            {
                var (jurisdiction, jurisdictionAlert) = _mediator.TryGetJurisdictionOrAlert(jurisdictionKey);
                if (jurisdiction is null)
                {
                    return new Tuple<SubstantialListQueryModel, Alert>(null, jurisdictionAlert);
                }
            }
            substantialListQueryModel.Jurisdictions = jurisdictionKeys;

            if (!string.IsNullOrEmpty(requestModel.TaxCalculationYear))
            {
                var (taxCalculationYear, taxCalculationYearAlert) = requestModel.TaxCalculationYear.TryGetYearOrAlert();
                if (taxCalculationYear is null)
                {
                    return new Tuple<SubstantialListQueryModel, Alert>(null, taxCalculationYearAlert);
                }
                substantialListQueryModel.TaxCalculationYear = taxCalculationYear;
            }


            substantialListQueryModel.SearchName = requestModel.SearchName;
            substantialListQueryModel.SearchAccountNumber = requestModel.SearchAccountNumber;
            substantialListQueryModel.SearchGeoNumber = requestModel.SearchGeoNumber;
            substantialListQueryModel.ZeroDueAccounts = requestModel.IncludeZeroDue ? Option_IncludeExclude.Include : Option_IncludeExclude.Exclude;
            substantialListQueryModel.TaxCalculationMonth = GetMonthsDropDownList.TryGetSelectedMonth(requestModel.TaxCalculationMonth)?.MonthNumber;
            substantialListQueryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
            substantialListQueryModel.NonDelinquent = Option_IncludeExclude.Include;
            substantialListQueryModel.PageSize = requestModel.PageSize;
            substantialListQueryModel.PageNumber = requestModel.PageNumber;
            substantialListQueryModel.SortBy = !string.IsNullOrEmpty(requestModel.SearchGeoNumber) && string.IsNullOrEmpty(requestModel.SearchAccountNumber) ? Option_SortBy.GeoNumber : Option_SortBy.Name;
            return new Tuple<SubstantialListQueryModel, Alert>(substantialListQueryModel, null);
        }

        protected override Tuple<SubstantialListQueryModel, Alert> Handle(Request request)
        {
            return Get(request.RequestModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<SubstantialListQueryModel, Alert>>
        {
            public Request(IHaveSubstantialListSearchFieldsForExport requestModel)
            {
                RequestModel = requestModel;
            }

            public IHaveSubstantialListSearchFieldsForExport RequestModel { get; }
        }
    }
}