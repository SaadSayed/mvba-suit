using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert : RequestHandler<TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.Request, Tuple<SubstantialListQueryModel, Alert>>
    {
        public const string BankruptciesKey = "Bankruptcies";
        public const string SuitsKey = "Suits";
        public const string JudgmentsKey = "Judgments";
        public const string HalfPaysKey = "Half Pays";
        public const string QuarterPaysKey = "Quarter Pays";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Tuple<SubstantialListQueryModel,Alert> Handle(Request request)
        {
            var requestModel = request.Model;

            var filterByHolds = requestModel.FilterByHold.SelectedValue ?? new KeyValue();
            var filterByPropertyType = requestModel.FilterByPropertyType.SelectedValue ?? new KeyValue();
            var filterBySubjurisdiction = requestModel.FilterBySubjurisdiction.SelectedValue ?? new KeyValue();

            var requiredCaseActivityKeys = requestModel.CaseActivity.Where(x => x.Required).Select(x => x.Key).ToHashSet();
            var excludedCaseActivityKeys = requestModel.CaseActivity.Where(x => x.Selected && !x.Required).Select(x => x.Key).ToList();

            var requireSuits = requiredCaseActivityKeys.Contains(SuitsKey);
            var requireBankruptcies = requiredCaseActivityKeys.Contains(BankruptciesKey);
            var requireJudgments = requiredCaseActivityKeys.Contains(JudgmentsKey);

            var excludeSuits = excludedCaseActivityKeys.Contains(SuitsKey);
            var excludeBankruptcies = excludedCaseActivityKeys.Contains(BankruptciesKey);
            var excludeJudgments = excludedCaseActivityKeys.Contains(JudgmentsKey);

            var requiredTaxRecordsKeys = requestModel.TaxRecords.Where(x => x.Required).Select(x => x.Key).ToHashSet();
            var excludedTaxRecordsKeys = requestModel.TaxRecords.Where(x => x.Selected && !x.Required).Select(x => x.Key).ToList();

            var requireHalfPays = requiredTaxRecordsKeys.Contains(HalfPaysKey);
            var requireQuarterPays = requiredTaxRecordsKeys.Contains(QuarterPaysKey);

            var excludeHalfPays = excludedTaxRecordsKeys.Contains(HalfPaysKey);
            var excludeQuarterPays = excludedTaxRecordsKeys.Contains(QuarterPaysKey);

            var requiredHoldKeys = requestModel.Holds.Where(x => x.Required).Select(x => x.Key).ToHashSet();
            var excludedHoldKeys = requestModel.Holds.Where(x => x.Selected && !x.Required).Select(x => x.Key).ToList();

            // -------------------------- same order as the form
            var (jurisdiction, jurisdictionAlert) = _mediator.TryGetJurisdictionOrAlert(requestModel.Jurisdiction.SelectedValue.Key ?? requestModel.Jurisdiction.SelectedValue.Id.ToString());
            if (jurisdiction is null)
            {
                return new Tuple<SubstantialListQueryModel, Alert>(null, jurisdictionAlert);
            }

            List<string> searchModelSubjurisdictionKeys;
            if (requestModel.SelectSubjurisdictions)
            {
                searchModelSubjurisdictionKeys = requestModel.Subjurisdiction.SelectedValues.Select(x => x.Key).ToList();
                if (searchModelSubjurisdictionKeys.Any())
                {
                    foreach (var subjurisdictionKey in searchModelSubjurisdictionKeys)
                    {
                        var (subjurisdiction, subjurisdictionAlert) = _mediator.TryGetSubjurisdictionOrAlert(subjurisdictionKey);
                        if (subjurisdiction is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, subjurisdictionAlert);
                        }
                    }
                }
            }
            else
            {
                searchModelSubjurisdictionKeys = new List<string>();
            }

            if (!string.IsNullOrEmpty(filterBySubjurisdiction.Key))
            {
                var (subjurisdiction, subjurisdictionAlert) = _mediator.TryGetSubjurisdictionOrAlert(filterBySubjurisdiction.Key);
                if (subjurisdiction is null)
                {
                    return new Tuple<SubstantialListQueryModel, Alert>(null, subjurisdictionAlert);
                }
            }

            Option_SortBy searchModelSortBy;
            if (!string.IsNullOrEmpty(requestModel.SortBy))
            {
                switch (requestModel.SortBy)
                {
                    case nameof(SubstantialListRequestModel.SortByName):
                        searchModelSortBy = Option_SortBy.Name;
                        break;
                    case nameof(SubstantialListRequestModel.SortByTotalDueDesc):
                        searchModelSortBy = Option_SortBy.TotalDueDescending;
                        break;
                    case nameof(SubstantialListRequestModel.SortByAccountNumber):
                        searchModelSortBy = Option_SortBy.AccountNumber;
                        break;
                    default:
                        return new Tuple<SubstantialListQueryModel, Alert>(null, Alert.Failure(nameof(requestModel.SortBy) + " must be one of: " + new[] { nameof(SubstantialListRequestModel.SortByName), nameof(SubstantialListRequestModel.SortByTotalDueDesc), nameof(SubstantialListRequestModel.SortByAccountNumber) }.CombineAsEnglishSentence()));
                }
            }
            else
            {
                searchModelSortBy = Option_SortBy.AccountNumber;
            }
            var filterBySuits = false;
            var filterByBankruptcies = false;
            var filerByJudgments = false;
            var filterByHalfPays = false;
            var filterByQuarterPays = false;
            if (!string.IsNullOrEmpty(filterByHolds.Key))
            {
                switch (filterByHolds.Key)
                {
                    case BankruptciesKey:
                        filterByBankruptcies = true;
                        break;
                    case SuitsKey:
                        filterBySuits = true;
                        break;
                    case JudgmentsKey:
                        filerByJudgments = true;
                        break;
                    case HalfPaysKey:
                        filterByHalfPays = true;
                        break;
                    case QuarterPaysKey:
                        filterByQuarterPays = true;
                        break;
                    default:
                        var (hold, holdAlert) = _mediator.TryGetHoldOrAlert(filterByHolds.Key);
                        if (hold is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, holdAlert);
                        }
                        break;
                }
            }
            foreach (var holdKey in excludedHoldKeys)
            {
                var (hold, holdAlert) = _mediator.TryGetHoldOrAlert(holdKey);
                if (hold is null)
                {
                    return new Tuple<SubstantialListQueryModel, Alert>(null, holdAlert);
                }
            }
            foreach (var holdKey in requiredHoldKeys)
            {
                var (hold, holdAlert) = _mediator.TryGetHoldOrAlert(holdKey);
                if (hold is null)
                {
                    return new Tuple<SubstantialListQueryModel, Alert>(null, holdAlert);
                }
            }
            var searchModelPropertyTypeKeys = requestModel.PropertyTypes.Where(x => x.Selected).Select(x => x.Key).ToList();
            foreach (var propertyTypeKey in searchModelPropertyTypeKeys)
            {
                var propertyType = PropertyAccountType.GetFor(propertyTypeKey);
                if (propertyType is null)
                {
                    return new Tuple<SubstantialListQueryModel, Alert>(null, Alert.Failure("'" + propertyTypeKey + "' is not a valid PropertyType key"));
                }
            }

            if (!string.IsNullOrEmpty(filterByPropertyType.Key))
            {
                var propertyType = PropertyAccountType.GetFor(filterByPropertyType.Key);
                if (propertyType is null)
                {
                    return new Tuple<SubstantialListQueryModel, Alert>(null, Alert.Failure("'" + filterByPropertyType.Key + "' is not a valid PropertyType key"));
                }
            }

            var searchModelReportByAccountNumber = false;
            // var searchModelReportByOwner = false;
            if (!string.IsNullOrEmpty(requestModel.ReportBy))
            {
                switch (requestModel.ReportBy)
                {
                    case nameof(SubstantialListRequestModel.ReportByAccount):
                        searchModelReportByAccountNumber = true;
                        break;
                    case nameof(SubstantialListRequestModel.ReportByOwner):
                        // searchModelReportByOwner = true;
                        break;
                    default:
                        return new Tuple<SubstantialListQueryModel, Alert>(null, Alert.Failure(nameof(requestModel.ReportBy) + " must be one of: " + new[] { nameof(SubstantialListRequestModel.ReportByAccount), nameof(SubstantialListRequestModel.ReportByOwner) }.CombineAsEnglishSentence()));
                }
            }

            var taxCalculationMonth = GetMonthsDropDownList.TryGetSelectedMonth(requestModel.TaxCalculationMonth)?.MonthNumber;
            var taxCalculationYear = requestModel.TaxCalculationYear;
            if (taxCalculationYear.HasValue)
            {
                var (ty, taxCalculationYearAlert) = requestModel.TaxCalculationYear.TryGetYearOrAlert("tax calculation year");
                if (ty is null)
                {
                    return new Tuple<SubstantialListQueryModel, Alert>(null, taxCalculationYearAlert);
                }
            }
            var searchModelAmountType = AmountType.GetFor(requestModel.AmountType.SelectedValue?.Key);
            if (!(requestModel.AmountType.SelectedValue?.Key is null) && !string.IsNullOrEmpty(requestModel.AmountType.SelectedValue.Key))
            {
                if (searchModelAmountType is null)
                {
                    return new Tuple<SubstantialListQueryModel, Alert>(null, Alert.Failure(nameof(requestModel.AmountType) + " must be one of: " + AmountType.GetAll().Select(x => x.Key).ToArray().CombineAsEnglishSentence()));
                }
            }
            else
            {
                searchModelAmountType = AmountType.GetDefault();
            }

            // -------------------------- same order as the form


            var searchModel = new SubstantialListQueryModel
            {
                PageSize = requestModel.PageSize,
                PageNumber = requestModel.PageNumber,
                CurrentDate = _mediator.CurrentDate()
            };

            {
                // -------------------------- same order as the form
                searchModel.Jurisdiction = jurisdiction;
                searchModel.SelectSubjurisdictions = requestModel.SelectSubjurisdictions;
                searchModel.SubjurisdictionKeys = searchModelSubjurisdictionKeys;
                searchModel.SortBy = searchModelSortBy;

                searchModel.Suits = excludeSuits ? Option_IncludeExcludeOnly.Exclude : requireSuits || filterBySuits ? Option_IncludeExcludeOnly.Only : Option_IncludeExcludeOnly.Include;
                searchModel.Judgments = excludeJudgments ? Option_IncludeExcludeOnly.Exclude : requireJudgments || filerByJudgments ? Option_IncludeExcludeOnly.Only : Option_IncludeExcludeOnly.Include;
                searchModel.Bankruptcies = excludeBankruptcies ? Option_IncludeExcludeOnly.Exclude : requireBankruptcies || filterByBankruptcies ? Option_IncludeExcludeOnly.Only : Option_IncludeExcludeOnly.Include;

                searchModel.ExcludedHoldKeys = excludedHoldKeys.ToList();
                searchModel.RequiredHoldKeys = requiredHoldKeys.ToList();

                searchModel.HalfPays = excludeHalfPays ? Option_IncludeExcludeOnly.Exclude : requireHalfPays || filterByHalfPays ? Option_IncludeExcludeOnly.Only : Option_IncludeExcludeOnly.Include;
                searchModel.QuarterPays = excludeQuarterPays ? Option_IncludeExcludeOnly.Exclude : requireQuarterPays || filterByQuarterPays ? Option_IncludeExcludeOnly.Only : Option_IncludeExcludeOnly.Include;
                searchModel.QuarterPayCurrentYearAccounts = excludeQuarterPays ? Option_IncludeExcludeOnly.Exclude : requireQuarterPays || filterByQuarterPays ? Option_IncludeExcludeOnly.Only : Option_IncludeExcludeOnly.Include;
                searchModel.InsolventTaxRecords = requestModel.Insolvents.Required ? Option_IncludeExcludeOnly.Only : requestModel.Insolvents.Selected && !requestModel.Insolvents.Required ? Option_IncludeExcludeOnly.Exclude : Option_IncludeExcludeOnly.Include;

                searchModel.PropertyTypes = searchModelPropertyTypeKeys;
                searchModel.ReportByAccountNumber = searchModelReportByAccountNumber;
                searchModel.OwnerKey = requestModel.OwnerKey;

                searchModel.TaxCalculationMonth = taxCalculationMonth;
                searchModel.TaxCalculationYear = taxCalculationYear;

                searchModel.AmountType = searchModelAmountType;
                searchModel.AmountDueRangeFrom = requestModel.RangeFrom;
                searchModel.AmountDueRangeTo = requestModel.RangeTo;

                if (!(searchModel.AmountDueRangeFrom is null) && !(searchModel.AmountDueRangeTo is null) && searchModel.AmountDueRangeFrom > searchModel.AmountDueRangeTo)
                {
                    return new Tuple<SubstantialListQueryModel, Alert>(null, Alert.Failure("Invalid amount due range - From-amount must be less than To-amount."));
                }

                searchModel.ZeroDueAccounts = requestModel.IncludeZeroDueAccounts ? Option_IncludeExclude.Include : Option_IncludeExclude.Exclude;

                if (requestModel.IncludeZeroDueAccounts)
                {
                    searchModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
                    searchModel.NonDelinquent = Option_IncludeExclude.Include;
                    searchModel.AmountDueRangeFrom = 0;
                }
                else
                {
                    if (requestModel.CannotOweAnyTaxesBefore.HasValue)
                    {
                        var (year, yearAlert) = requestModel.CannotOweAnyTaxesBefore.TryGetYearOrAlert("cannot owe taxes before");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }
                        searchModel.CannotOweAnyTaxesBefore = year;
                    }
                    if (requestModel.CannotOweAnyTaxesAfter.HasValue)
                    {
                        var (year, yearAlert) = requestModel.CannotOweAnyTaxesAfter.TryGetYearOrAlert("cannot owe taxes after");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }
                        searchModel.CannotOweAnyTaxesAfter = year;
                    }
                    if (requestModel.MostRecentTaxesMustBeAfter.HasValue)
                    {
                        var (year, yearAlert) = requestModel.MostRecentTaxesMustBeAfter.TryGetYearOrAlert("most recent taxes must be after");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }
                        searchModel.MostRecentTaxesMustBeAfter = year;
                    }

                    if (!(requestModel.MustOweIn.SelectedValue?.Key is null))
                    {
                        var (year, yearAlert) = requestModel.MustOweIn.SelectedValue.Key.TryGetYearOrAlert("must own in");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.MustOweIn = year;
                    }

                    if (requestModel.TaxYearFrom.HasValue)
                    {
                        var (year, yearAlert) = requestModel.TaxYearFrom.TryGetYearOrAlert("tax year from");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.TaxYearFrom = year;
                    }

                    if (requestModel.TaxYearTo.HasValue)
                    {
                        var (year, yearAlert) = requestModel.TaxYearTo.TryGetYearOrAlert("tax year to");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.TaxYearTo = requestModel.TaxYearTo < _mediator.CurrentDateTime().GetCurrentTaxYear() ? year : null;
                    }

                    if (requestModel.RealPropertyTypeCannotOweAnyTaxesBefore.HasValue)
                    {
                        var (year, yearAlert) = requestModel.RealPropertyTypeCannotOweAnyTaxesBefore.TryGetYearOrAlert("real before");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.RealPropertyTypeCannotOweAnyTaxesBefore = year;
                    }

                    if (requestModel.RealPropertyTypeMostRecentTaxesMustBeAfter.HasValue)
                    {
                        var (year, yearAlert) = requestModel.RealPropertyTypeMostRecentTaxesMustBeAfter.TryGetYearOrAlert("real after");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.RealPropertyTypeMostRecentTaxesMustBeAfter = year;
                    }

                    if (requestModel.PersonalPropertyTypeCannotOweAnyTaxesBefore.HasValue)
                    {
                        var (year, yearAlert) = requestModel.PersonalPropertyTypeCannotOweAnyTaxesBefore.TryGetYearOrAlert("personal before");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.PersonalPropertyTypeCannotOweAnyTaxesBefore = year;
                    }

                    if (requestModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter.HasValue)
                    {
                        var (year, yearAlert) = requestModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter.TryGetYearOrAlert("personal after");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter = year;
                    }

                    if (requestModel.OilPropertyTypeCannotOweAnyTaxesBefore.HasValue)
                    {
                        var (year, yearAlert) = requestModel.OilPropertyTypeCannotOweAnyTaxesBefore.TryGetYearOrAlert("oil before");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.OilPropertyTypeCannotOweAnyTaxesBefore = year;
                    }

                    if (requestModel.OilPropertyTypeMostRecentTaxesMustBeAfter.HasValue)
                    {
                        var (year, yearAlert) = requestModel.OilPropertyTypeMostRecentTaxesMustBeAfter.TryGetYearOrAlert("oil after");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.OilPropertyTypeMostRecentTaxesMustBeAfter = year;
                    }

                    if (requestModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore.HasValue)
                    {
                        var (year, yearAlert) = requestModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore.TryGetYearOrAlert("mobile home before");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore = year;
                    }

                    if (requestModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.HasValue)
                    {
                        var (year, yearAlert) = requestModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.TryGetYearOrAlert("mobile home after");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter = year;
                    }

                    if (requestModel.OtherPropertyTypeCannotOweAnyTaxesBefore.HasValue)
                    {
                        var (year, yearAlert) = requestModel.OtherPropertyTypeCannotOweAnyTaxesBefore.TryGetYearOrAlert("other before");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.OtherPropertyTypeCannotOweAnyTaxesBefore = year;
                    }

                    if (requestModel.OtherPropertyTypeMostRecentTaxesMustBeAfter.HasValue)
                    {
                        var (year, yearAlert) = requestModel.OtherPropertyTypeMostRecentTaxesMustBeAfter.TryGetYearOrAlert("other after");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.OtherPropertyTypeMostRecentTaxesMustBeAfter = year;
                    }

                    if (requestModel.UnknownPropertyTypeCannotOweAnyTaxesBefore.HasValue)
                    {
                        var (year, yearAlert) = requestModel.UnknownPropertyTypeCannotOweAnyTaxesBefore.TryGetYearOrAlert("unknown before");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.UnknownPropertyTypeCannotOweAnyTaxesBefore = year;
                    }

                    if (requestModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter.HasValue)
                    {
                        var (year, yearAlert) = requestModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter.TryGetYearOrAlert("unknown after");
                        if (year is null)
                        {
                            return new Tuple<SubstantialListQueryModel, Alert>(null, yearAlert);
                        }

                        searchModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter = year;
                    }

                    searchModel.AccountsWithNoAttorneyFees = requestModel.ExcludeAccountsNotSubjectToAttorneyFees ? Option_IncludeExclude.Exclude : Option_IncludeExclude.Include;
                    searchModel.NonDelinquent = requestModel.ExcludeNonDelinquentAccounts ? Option_IncludeExclude.Exclude : Option_IncludeExclude.Include;
                }

                searchModel.FilterBySubjurisdictionKey = filterBySubjurisdiction.Key;
                searchModel.FilterByHold = searchModel.Suits == Option_IncludeExcludeOnly.Only ||
                                           searchModel.Bankruptcies == Option_IncludeExcludeOnly.Only ||
                                           searchModel.Judgments == Option_IncludeExcludeOnly.Only ||
                                           searchModel.QuarterPayCurrentYearAccounts == Option_IncludeExcludeOnly.Only ||
                                           searchModel.HalfPays == Option_IncludeExcludeOnly.Only
                    ? null
                    : filterByHolds.Key;
                searchModel.FilterByPropertyType = filterByPropertyType.Key;
            } // -------------------------- same order as the form

            return new Tuple<SubstantialListQueryModel, Alert>(searchModel, null);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<SubstantialListQueryModel, Alert>>
        {
            public Request(SubstantialListRequestModel model)
            {
                Model = model;
            }

            public SubstantialListRequestModel Model { get; }
        }
    }
}