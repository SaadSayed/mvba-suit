using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    // ReSharper disable once UnusedMember.Global
    [UsedImplicitly]
    public sealed class GetSubstantialListQueryModelFromMassMailReportRequestModel : RequestHandler<GetSubstantialListQueryModelFromMassMailReportRequestModel.Request, SubstantialListQueryModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSubstantialListQueryModelFromMassMailReportRequestModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SubstantialListQueryModel Create(RavenWorkOrder workOrder, Request request, Jurisdiction jurisdiction)
        {
            var includedHolds = workOrder.HoldKeys is null ? new HashSet<string>() : workOrder.HoldKeys.ToHashSet();
            var holds = _mediator.GetUserSelectableHoldsInDisplayOrder().ToList();
            var substantialListQueryModel = new SubstantialListQueryModel();
            // alphabetical
            substantialListQueryModel.AccountsWithNoAttorneyFees = workOrder.IncludeNotSubjectToAttorneyFees ? Option_IncludeExclude.Include : Option_IncludeExclude.Exclude;
            substantialListQueryModel.AmountDueRangeFrom = request.TaxMin ?? 0;
            substantialListQueryModel.AmountDueRangeTo = request.TaxMax ?? 0;
            substantialListQueryModel.AmountType = request.TaxTypeKey is null ? null : AmountType.GetFor(request.TaxTypeKey);
            substantialListQueryModel.Bankruptcies = IncludeExcludeOnly.GetFor(workOrder.IncludeBankruptcyAccounts);
            substantialListQueryModel.CanceledTaxRecords = IncludeExcludeOptions.Exclude.Option;
            substantialListQueryModel.CurrentYear = workOrder.CurrentYear;
            substantialListQueryModel.ExcludedHoldKeys = holds.Where(x => !includedHolds.Contains(x.Key)).Select(x => x.Key).ToList();
            if (!string.IsNullOrEmpty(workOrder.HalfPay))
            {
                substantialListQueryModel.HalfPays = IncludeExcludeOnly.GetFor(workOrder.HalfPay).EnumValue;
                substantialListQueryModel.HalfPayType = AccountsOrTaxRecords.GetFor(workOrder.HalfPayType);
            }
            else
            {
                substantialListQueryModel.HalfPays = Option_IncludeExcludeOnly.Exclude;
                substantialListQueryModel.HalfPayType = AccountsOrTaxRecords.Accounts;
            }

            substantialListQueryModel.InsolventTaxRecords = IncludeExcludeOnly.Exclude.EnumValue;
            substantialListQueryModel.InvalidNames = IncludeExcludeOptions.GetFor(workOrder.IncludeInvalidNames).Option;
            if (!string.IsNullOrEmpty(workOrder.Judgments))
            {
                substantialListQueryModel.Judgments = IncludeExcludeOnly.GetFor(workOrder.Judgments).EnumValue;
            }
            else
            {
                substantialListQueryModel.Judgments = Option_IncludeExcludeOnly.Exclude;
            }

            substantialListQueryModel.Jurisdiction = jurisdiction;
            substantialListQueryModel.NonDelinquent = GetIncludeNonDelinquent(workOrder);
            substantialListQueryModel.PaidTaxRecords = IncludeExcludeOptions.Exclude.Option;
            substantialListQueryModel.PropertyTypes = workOrder.PropertyAccountTypes?.ToList() ?? new List<string>();
            if (!string.IsNullOrEmpty(workOrder.QuarterPay))
            {
                substantialListQueryModel.QuarterPays = IncludeExcludeOnly.GetFor(workOrder.QuarterPay).EnumValue;
                substantialListQueryModel.QuarterPayType = AccountsOrTaxRecords.GetFor(workOrder.QuarterPayType);
            }
            else
            {
                substantialListQueryModel.QuarterPays = Option_IncludeExcludeOnly.Exclude;
                substantialListQueryModel.QuarterPayType = AccountsOrTaxRecords.Accounts;
            }

            if (!string.IsNullOrEmpty(workOrder.Returns))
            {
                substantialListQueryModel.Returns = IncludeExcludeOnly.GetFor(workOrder.Returns).EnumValue;
            }
            else
            {
                substantialListQueryModel.Returns = Option_IncludeExcludeOnly.Exclude;
            }

            if (!string.IsNullOrEmpty(workOrder.ActiveSuits))
            {
                substantialListQueryModel.Suits = IncludeExcludeOnly.GetFor(workOrder.ActiveSuits).EnumValue;
            }
            else
            {
                substantialListQueryModel.Suits = Option_IncludeExcludeOnly.Exclude;
            }

            substantialListQueryModel.TaxRecordFilterType = TaxYearFilterType.GetFor(workOrder.TaxRecordFilterType);
            substantialListQueryModel.YearRangeFrom = workOrder.TaxRecordFilterType == TaxYearFilterType.BetweenYearsInclusive.Key ? workOrder.FilterTaxRecordsStartYear : null;
            substantialListQueryModel.YearRangeTo = workOrder.TaxRecordFilterType == TaxYearFilterType.BetweenYearsInclusive.Key ? workOrder.FilterTaxRecordsEndYear : null; // todo report comments

            ConvertToSubstantialListQueryModel.SetMustAndCannotOweValues(substantialListQueryModel, workOrder);
            if (workOrder.SelectedSubjurisdictionKeys?.Count > 0 && workOrder.SelectedSubjurisdictionKeys.Count != jurisdiction.Subjurisdictions.Count(x => x.Active))
            {
                var subjurisdictionKeys = jurisdiction.Subjurisdictions.Where(x => workOrder.SelectedSubjurisdictionKeys.Contains(x.Key)).Select(x => x.Key).ToList();
                substantialListQueryModel.SubjurisdictionKeys.AddRange(subjurisdictionKeys);
            }

            return substantialListQueryModel;
        }

        public static Option_IncludeExclude GetIncludeNonDelinquent(RavenWorkOrder workOrder)
        {
            return GetIncludeNonDelinquent(workOrder.IncludeNonDelinquentTaxRecords, IncludeExcludeOnly.GetFor(workOrder.HalfPay)) ? Option_IncludeExclude.Include : Option_IncludeExclude.Exclude;
        }

        public static bool GetIncludeNonDelinquent(bool includeNonDelinquent, IncludeExcludeOnly halfPay)
        {
            return includeNonDelinquent || halfPay == IncludeExcludeOnly.Only;
        }

        protected override SubstantialListQueryModel Handle(Request request)
        {
            return Create(request.WorkOrder, request, request.Jurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SubstantialListQueryModel>
        {
            public Request(Jurisdiction jurisdiction, RavenWorkOrder workOrder, decimal? taxMin, decimal? taxMax, [CanBeNull] string taxTypeKey)
            {
                Jurisdiction = jurisdiction;
                WorkOrder = workOrder;
                TaxMin = taxMin;
                TaxMax = taxMax;
                TaxTypeKey = taxTypeKey;
            }

            public Jurisdiction Jurisdiction { get; }
            public RavenWorkOrder WorkOrder { get; }
            public decimal? TaxMin { get; }
            public decimal? TaxMax { get; }
            [CanBeNull]
            public string TaxTypeKey { get; }
        }
    }
}