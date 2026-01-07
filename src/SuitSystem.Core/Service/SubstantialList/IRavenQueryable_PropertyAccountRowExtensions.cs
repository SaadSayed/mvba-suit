using System;
using System.Linq;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Service.SubstantialList
{
    public static class IRavenQueryable_PropertyAccountRowExtensions
    {
        public static IRavenQueryable<PropertyAccountRow> FilterOnSelectedHold(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!string.IsNullOrEmpty(queryModel.FilterByHold))
            {
                query = query.Where(x => x.HoldKeys.Any(y => y == queryModel.FilterByHold));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> FilterOnSelectedPropertyType(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!string.IsNullOrEmpty(queryModel.FilterByPropertyType))
            {
                query = query.Where(x => x.PropertyType == queryModel.FilterByPropertyType);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> FilterOnSelectedSubjurisdiction(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.FilterBySubjurisdictionKey is null))
            {
                query = query.Where(x => x.SubjurisdictionKeys.Any(y => y == queryModel.FilterBySubjurisdictionKey));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> OrderInRaven(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            switch (queryModel.SortBy)
            {
                case Option_SortBy.AccountNumber:
                    query = query.OrderBy(x => x.AccountNumber);
                    break;
                case Option_SortBy.GeoNumber:
                    query = query.OrderBy(x => x.GeoNumber);
                    break;
                case Option_SortBy.Name:
                    query = query.OrderBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
                    break;
                case Option_SortBy.OwnerKey:
                    query = query.OrderBy(x => x.OwnerKey);
                    break;
                case Option_SortBy.TotalDueDescending:
                    if (queryModel.CalculateTaxesForCurrentMonth)
                    {
                        if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
                        {
                            query = queryModel.NonDelinquent == Option_IncludeExclude.Exclude
                                ? query.OrderByDescending(x => x.CurrentWorkableDelinquentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber)
                                : query.OrderByDescending(x => x.CurrentWorkableTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
                        }
                        else
                        {
                            query = queryModel.NonDelinquent == Option_IncludeExclude.Exclude
                                ? query.OrderByDescending(x => x.CurrentDelinquentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber)
                                : query.OrderByDescending(x => x.CurrentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
                        }
                    }
                    else
                    {
                        if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
                        {
                            query = queryModel.NonDelinquent == Option_IncludeExclude.Exclude
                                ? query.OrderByDescending(x => x.NextWorkableDelinquentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber)
                                : query.OrderByDescending(x => x.NextWorkableTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
                        }
                        else
                        {
                            query = queryModel.NonDelinquent == Option_IncludeExclude.Exclude
                                ? query.OrderByDescending(x => x.NextDelinquentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber)
                                : query.OrderByDescending(x => x.NextTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
                        }
                    }

                    break;
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryMustOweTaxesBefore(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.MustOweTaxesBefore is null))
            {
                query = query.Where(x => x.YearsDue.Any(y => y < queryModel.MustOweTaxesBefore.Value));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnAccountNumber(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!queryModel.SearchAccountNumber.IsNullOrEmpty(true))
            {
                var accountNumber = queryModel.SearchAccountNumber.Trim();
                if (!accountNumber.StartsWith("*"))
                {
                    accountNumber = "*" + accountNumber;
                }

                query = query.Search(x => x.AnalyzedAccountNumber, accountNumber, options:SearchOptions.And);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnTaxYearRange(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.TaxYearFrom is null) || !(queryModel.TaxYearTo is null))
            {
                if (queryModel.TaxYearFrom >= 0 && queryModel.TaxYearTo >= 0)
                {
                    query = query.Where(x => x.YearsDue.Any(y => y >= queryModel.TaxYearFrom.Value && y <= queryModel.TaxYearTo.Value));
                }
                else if (queryModel.TaxYearFrom >= 0)
                {
                    query = query.Where(x => x.YearsDue.Any(y => y >= queryModel.TaxYearFrom.Value));
                }
                else if (queryModel.TaxYearTo >= 0)
                {
                    query = query.Where(x => x.YearsDue.Any(y => y <= queryModel.TaxYearTo.Value));
                }
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnAmountTypeRange(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!queryModel.SelectSubjurisdictions)
            {
                if (!(queryModel.AmountType is null) && (queryModel.AmountDueRangeFrom >= 0 || queryModel.AmountDueRangeTo >= 0))
                {
                    if (queryModel.AmountType == AmountType.BaseTax)
                    {
                        // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
                        if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
                        {
                            query = FilterCurrentNextWorkableBaseTaxRange(query, queryModel);
                        }
                        else
                        {
                            query = FilterBaseTaxRange(query, queryModel);
                        }
                    }
                    else
                    {
                        // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
                        if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
                        {
                            query = FilterCurrentNextWorkableTotalDueRange(query, queryModel);
                        }
                        else
                        {
                            query = FilterTotalDueRange(query, queryModel);
                        }
                    }
                }
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.CannotOweAnyTaxesBefore is null))
            {
                query = query.Where(x => x.YearsDue.Any(y => y < queryModel.CannotOweAnyTaxesBefore.Value) == false);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnCannotOweAnyTaxesAfter(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.CannotOweAnyTaxesAfter is null))
            {
                query = query.Where(x => x.YearsDue.Any(y => y > queryModel.CannotOweAnyTaxesAfter.Value) == false);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.MostRecentTaxesMustBeAfter is null))
            {
                query = query.Where(x => x.YearsDue.Any(y => y > queryModel.MostRecentTaxesMustBeAfter.Value) == true);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnRealPropertyTypeCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.RealPropertyTypeCannotOweAnyTaxesBefore is null))
            {
                var realPropertyTypeKey = PropertyAccountType.Real.Key;
                query = query.Where(x => x.PropertyType != realPropertyTypeKey || (x.PropertyType == realPropertyTypeKey && x.YearsDue.Any(y => y < queryModel.RealPropertyTypeCannotOweAnyTaxesBefore.Value) == false));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnRealPropertyTypeMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.RealPropertyTypeMostRecentTaxesMustBeAfter is null))
            {
                var realPropertyTypeKey = PropertyAccountType.Real.Key;
                query = query.Where(x => x.PropertyType != realPropertyTypeKey || (x.PropertyType == realPropertyTypeKey && x.YearsDue.Any(y => y > queryModel.RealPropertyTypeMostRecentTaxesMustBeAfter.Value) == true));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnPersonalPropertyTypeCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore is null))
            {
                var PersonalPropertyTypeKey = PropertyAccountType.Personal.Key;
                query = query.Where(x => x.PropertyType != PersonalPropertyTypeKey || (x.PropertyType == PersonalPropertyTypeKey && x.YearsDue.Any(y => y < queryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore.Value) == false));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnPersonalPropertyTypeMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter is null))
            {
                var PersonalPropertyTypeKey = PropertyAccountType.Personal.Key;
                query = query.Where(x => x.PropertyType != PersonalPropertyTypeKey || (x.PropertyType == PersonalPropertyTypeKey && x.YearsDue.Any(y => y > queryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter.Value) == true));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnOilPropertyTypeCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.OilPropertyTypeCannotOweAnyTaxesBefore is null))
            {
                var OilPropertyTypeKey = PropertyAccountType.Oil.Key;
                query = query.Where(x => x.PropertyType != OilPropertyTypeKey || (x.PropertyType == OilPropertyTypeKey && x.YearsDue.Any(y => y < queryModel.OilPropertyTypeCannotOweAnyTaxesBefore.Value) == false));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnOilPropertyTypeMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.OilPropertyTypeMostRecentTaxesMustBeAfter is null))
            {
                var OilPropertyTypeKey = PropertyAccountType.Oil.Key;
                query = query.Where(x => x.PropertyType != OilPropertyTypeKey || (x.PropertyType == OilPropertyTypeKey && x.YearsDue.Any(y => y > queryModel.OilPropertyTypeMostRecentTaxesMustBeAfter.Value) == true));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnOtherPropertyTypeCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.OtherPropertyTypeCannotOweAnyTaxesBefore is null))
            {
                var OtherPropertyTypeKey = PropertyAccountType.Other.Key;
                query = query.Where(x => x.PropertyType != OtherPropertyTypeKey || (x.PropertyType == OtherPropertyTypeKey && x.YearsDue.Any(y => y < queryModel.OtherPropertyTypeCannotOweAnyTaxesBefore.Value) == false));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnOtherPropertyTypeMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter is null))
            {
                var OtherPropertyTypeKey = PropertyAccountType.Other.Key;
                query = query.Where(x => x.PropertyType != OtherPropertyTypeKey || (x.PropertyType == OtherPropertyTypeKey && x.YearsDue.Any(y => y > queryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter.Value) == true));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnUnknownPropertyTypeCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore is null))
            {
                var UnknownPropertyTypeKey = PropertyAccountType.Unknown.Key;
                query = query.Where(x => x.PropertyType != UnknownPropertyTypeKey || (x.PropertyType == UnknownPropertyTypeKey && x.YearsDue.Any(y => y < queryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore.Value) == false));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnUnknownPropertyTypeMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter is null))
            {
                var UnknownPropertyTypeKey = PropertyAccountType.Unknown.Key;
                query = query.Where(x => x.PropertyType != UnknownPropertyTypeKey || (x.PropertyType == UnknownPropertyTypeKey && x.YearsDue.Any(y => y > queryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter.Value) == true));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnMobileHomePropertyTypeCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore is null))
            {
                var MobileHomePropertyTypeKey = PropertyAccountType.MobileHome.Key;
                query = query.Where(x => x.PropertyType != MobileHomePropertyTypeKey || (x.PropertyType == MobileHomePropertyTypeKey && x.YearsDue.Any(y => y < queryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore.Value) == false));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnMobileHomePropertyTypeMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter is null))
            {
                var MobileHomePropertyTypeKey = PropertyAccountType.MobileHome.Key;
                query = query.Where(x => x.PropertyType != MobileHomePropertyTypeKey || (x.PropertyType == MobileHomePropertyTypeKey && x.YearsDue.Any(y => y > queryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.Value) == true));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnCannotOweIn(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.CannotOweIn is null))
            {
                var value = queryModel.CannotOweIn.Value;
                query = query.Where(x => x.YearsDue.Any(y => y == value) == false);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnCurrentNextDelinquentTaxes(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.NonDelinquent == Option_IncludeExclude.Exclude)
            {
                query = queryModel.CalculateTaxesForCurrentMonth
                    ? query.Where(x => x.IsCurrentDelinquent)
                    : query.Where(x => x.IsNextDelinquent);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnCurrentNextDelinquentTaxesBySubjurisdiction(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.SelectSubjurisdictions)
            {
                if (queryModel.NonDelinquent == Option_IncludeExclude.Exclude)
                {
                    query = queryModel.CalculateTaxesForCurrentMonth
                        ? query.Where(x => x.SubjurisdictionKeysWithCurrentDelinquentTaxes.Any(y => y.In(queryModel.SubjurisdictionKeys)))
                        : query.Where(x => x.SubjurisdictionKeysWithNextDelinquentTaxes.Any(y => y.In(queryModel.SubjurisdictionKeys)));
                }
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnCurrentNextTotalDue(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.ZeroDueAccounts == Option_IncludeExclude.Exclude)
            {
                query = queryModel.CalculateTaxesForCurrentMonth
                    ? query.Where(x => x.CurrentTotalDue > 0)
                    : query.Where(x => x.NextTotalDue > 0);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnCurrentNextTotalDueBySubjurisdiction(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.SelectSubjurisdictions)
            {
                if (queryModel.ZeroDueAccounts == Option_IncludeExclude.Exclude)
                {
                    query = queryModel.CalculateTaxesForCurrentMonth
                        ? query.Where(x => x.SubjurisdictionKeysWithNonZeroCurrentTotalDue.Any(y => y.In(queryModel.SubjurisdictionKeys)))
                        : query.Where(x => x.SubjurisdictionKeysWithNonZeroNextTotalDue.Any(y => y.In(queryModel.SubjurisdictionKeys)));
                }
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnCurrentNextWorkableTotalDue(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
            {
                query = queryModel.CalculateTaxesForCurrentMonth
                    ? query.Where(x => x.CurrentWorkableTotalDue > 0)
                    : query.Where(x => x.NextWorkableTotalDue > 0);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnCurrentNextWorkableTotalDueBySubjurisdiction(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.SelectSubjurisdictions)
            {
                if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
                {
                    query = queryModel.CalculateTaxesForCurrentMonth
                        ? query.Where(x => x.SubjurisdictionKeysWithCurrentWorkingTotalDue.Any(y => y.In(queryModel.SubjurisdictionKeys)))
                        : query.Where(x => x.SubjurisdictionKeysWithNextWorkingTotalDue.Any(y => y.In(queryModel.SubjurisdictionKeys)));
                }
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnExcludedHolds(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.ExcludedHoldKeys.Any())
            {
                query = query.Where(x => x.HoldKeys.Any(y => y.In(queryModel.ExcludedHoldKeys)) == false);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnRequiredHolds(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.RequiredHoldKeys.Any())
            {
                foreach (var required in queryModel.RequiredHoldKeys)
                {
                    query = query.Where(x => x.HoldKeys.Contains(required) == true);
                }
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnExcludeOrOnlyBankruptcies(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            switch (queryModel.Bankruptcies)
            {
                case Option_IncludeExcludeOnly.Exclude:
                    query = query.Where(x => x.BankruptcyCaseNumber == null || x.BankruptcyCaseNumber == ""); // *** do not replace == with is here
                    break;
                case Option_IncludeExcludeOnly.Only:
                    query = query.Where(x => x.BankruptcyCaseNumber != null && x.BankruptcyCaseNumber != ""); // *** do not replace != with is check here
                    break;
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnExcludeOrOnlyJudgments(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            switch (queryModel.Judgments)
            {
                case Option_IncludeExcludeOnly.Exclude:
                    query = query.Where(x => x.JudgmentDate == null || x.HasTaxRecordsDueAfterJudgmentDate); // *** do not replace == with is here
                    break;
                case Option_IncludeExcludeOnly.Only:
                    query = query.Where(x => x.JudgmentDate != null && !x.HasTaxRecordsDueAfterJudgmentDate); // *** do not replace != with is check here
                    break;
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnExcludeOrOnlyQuarterPayCurrentYearAccounts(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            switch (queryModel.QuarterPayCurrentYearAccounts)
            {
                case Option_IncludeExcludeOnly.Exclude:
                    query = query.Where(x => !x.IsQuarterPayCurrentYearAccount);
                    break;
                case Option_IncludeExcludeOnly.Only:
                    query = query.Where(x => x.IsQuarterPayCurrentYearAccount);
                    break;
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnExcludeOrOnlyReturns(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            switch (queryModel.Returns)
            {
                case Option_IncludeExcludeOnly.Exclude:
                    query = query.Where(x => x.ReturnDate == null); // *** do not replace == with is here
                    break;
                case Option_IncludeExcludeOnly.Only:
                    query = query.Where(x => x.ReturnDate != null); // *** do not replace != with is check here
                    break;
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnExcludeOrOnlySuits(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            switch (queryModel.Suits)
            {
                case Option_IncludeExcludeOnly.Exclude:
                    query = query.Where(x => x.SuitCauseNumber == null || x.SuitCauseNumber == ""); // *** do not replace == with is here
                    break;
                case Option_IncludeExcludeOnly.Only:
                    query = query.Where(x => x.SuitCauseNumber != null && x.SuitCauseNumber != ""); // *** do not replace != with is check here
                    break;
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnGeoNumber(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!queryModel.SearchGeoNumber.IsNullOrEmpty(true))
            {
                var geoNumber = queryModel.SearchGeoNumber.Trim();
                if (!geoNumber.StartsWith("*"))
                {
                    geoNumber = "*" + geoNumber;
                }

                query = query.Search(x => x.GeoNumber, geoNumber, options:SearchOptions.And);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnMustOweIn(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (!(queryModel.MustOweIn is null))
            {
                var value = queryModel.MustOweIn.Value;
                query = query.Where(x => x.YearsDue.Any(y => y == value));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnName(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.SearchName.IsNullOrEmpty(true))
            {
                return query;
            }

            var nameQuery = ParseSearchTerms.RemovePunctuationAndStopWords(queryModel.SearchName);
            if (nameQuery.Length > 0)
            {
                query = Extensions.RavenQueryableExtensions.SearchTextUsingAnd(query, x => x.AnalyzedOwnerName, queryModel.SearchName);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnOwnerId(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (HasOwnerId(queryModel))
            {
                query = query.Where(x => x.OwnerKey == queryModel.OwnerKey);
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnSelectedPropertyTypes(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (string.IsNullOrEmpty(queryModel.FilterByPropertyType) && queryModel.PropertyTypes.Count != PropertyAccountType.GetAll().Count())
            {
                query = query.Where(x => x.PropertyType.In(queryModel.PropertyTypes));
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnSelectedSubjurisdictions(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.SelectSubjurisdictions)
            {
                if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Include &&
                    queryModel.NonDelinquent == Option_IncludeExclude.Include &&
                    queryModel.ZeroDueAccounts == Option_IncludeExclude.Include)
                {
                    query = query.Where(x => x.SubjurisdictionKeys.Any(y => y.In(queryModel.SubjurisdictionKeys)));
                }
            }

            return query;
        }

        public static IRavenQueryable<PropertyAccountRow> QueryOnValidNames(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            switch (queryModel.InvalidNames)
            {
                case Option_IncludeExclude.Exclude:
                    query = query.Where(x => x.HasValidOwnerName);
                    break;
            }

            return query;
        }

        private static IRavenQueryable<PropertyAccountRow> FilterBaseTaxRange(this IRavenQueryable<PropertyAccountRow> query, IRangeQueryModel queryModel)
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

            return query;
        }

        private static IRavenQueryable<PropertyAccountRow> FilterCurrentNextWorkableBaseTaxRange(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.AmountDueRangeFrom >= 0 && queryModel.AmountDueRangeTo >= 0)
            {
                query = queryModel.CalculateTaxesForCurrentMonth
                    ? query.Where(x => x.CurrentWorkableBaseTax >= queryModel.AmountDueRangeFrom && x.CurrentWorkableBaseTax <= queryModel.AmountDueRangeTo)
                    : query.Where(x => x.NextWorkableBaseTax >= queryModel.AmountDueRangeFrom && x.NextWorkableBaseTax <= queryModel.AmountDueRangeTo);
            }
            else if (queryModel.AmountDueRangeFrom >= 0)
            {
                query = queryModel.CalculateTaxesForCurrentMonth
                    ? query.Where(x => x.CurrentWorkableBaseTax >= queryModel.AmountDueRangeFrom)
                    : query.Where(x => x.NextWorkableBaseTax >= queryModel.AmountDueRangeFrom);
            }
            else if (queryModel.AmountDueRangeTo >= 0)
            {
                query = queryModel.CalculateTaxesForCurrentMonth
                    ? query.Where(x => x.CurrentWorkableBaseTax <= queryModel.AmountDueRangeTo)
                    : query.Where(x => x.NextWorkableBaseTax <= queryModel.AmountDueRangeTo);
            }

            return query;
        }

        private static IRavenQueryable<PropertyAccountRow> FilterCurrentNextWorkableTotalDueRange(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.AmountDueRangeFrom >= 0 && queryModel.AmountDueRangeTo >= 0)
            {
                query = queryModel.CalculateTaxesForCurrentMonth
                    ? query.Where(x => x.CurrentWorkableTotalDue >= queryModel.AmountDueRangeFrom && x.CurrentWorkableTotalDue <= queryModel.AmountDueRangeTo)
                    : query.Where(x => x.NextWorkableTotalDue >= queryModel.AmountDueRangeFrom && x.NextWorkableTotalDue <= queryModel.AmountDueRangeTo);
            }
            else if (queryModel.AmountDueRangeFrom >= 0)
            {
                query = queryModel.CalculateTaxesForCurrentMonth
                    ? query.Where(x => x.CurrentWorkableTotalDue >= queryModel.AmountDueRangeFrom)
                    : query.Where(x => x.NextWorkableTotalDue >= queryModel.AmountDueRangeFrom);
            }
            else if (queryModel.AmountDueRangeTo >= 0)
            {
                query = queryModel.CalculateTaxesForCurrentMonth
                    ? query.Where(x => x.CurrentWorkableTotalDue <= queryModel.AmountDueRangeTo)
                    : query.Where(x => x.NextWorkableTotalDue <= queryModel.AmountDueRangeTo);
            }

            return query;
        }

        private static IRavenQueryable<PropertyAccountRow> FilterTotalDueRange(this IRavenQueryable<PropertyAccountRow> query, SubstantialListQueryModel queryModel)
        {
            if (queryModel.AmountDueRangeFrom >= 0 && queryModel.AmountDueRangeTo >= 0)
            {
                query = queryModel.CalculateTaxesForCurrentMonth
                    ? query.Where(x => x.CurrentTotalDue >= queryModel.AmountDueRangeFrom && x.CurrentTotalDue <= queryModel.AmountDueRangeTo)
                    : query.Where(x => x.NextTotalDue >= queryModel.AmountDueRangeFrom && x.NextTotalDue <= queryModel.AmountDueRangeTo);
            }
            else if (queryModel.AmountDueRangeFrom >= 0)
            {
                query = queryModel.CalculateTaxesForCurrentMonth
                    ? query.Where(x => x.CurrentTotalDue >= queryModel.AmountDueRangeFrom)
                    : query.Where(x => x.NextTotalDue >= queryModel.AmountDueRangeFrom);
            }
            else if (queryModel.AmountDueRangeTo >= 0)
            {
                query = queryModel.CalculateTaxesForCurrentMonth
                    ? query.Where(x => x.CurrentTotalDue <= queryModel.AmountDueRangeTo)
                    : query.Where(x => x.NextTotalDue <= queryModel.AmountDueRangeTo);
            }

            return query;
        }

        private static bool HasOwnerId(SubstantialListQueryModel queryModel)
        {
            return !queryModel.OwnerKey.IsNullOrEmpty(true);
        }
    }
}