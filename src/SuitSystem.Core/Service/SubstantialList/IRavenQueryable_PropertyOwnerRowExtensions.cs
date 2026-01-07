using System.Linq;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Service.SubstantialList
{
	public static class IRavenQueryable_PropertyOwnerRowExtensions
	{
		public static IRavenQueryable<PropertyOwnerRow> FilterOnAmountType(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.AmountType is null))
			{
				if (queryModel.AmountType == AmountType.BaseTax)
				{
					if (queryModel.AmountDueRangeFrom.HasValue && queryModel.AmountDueRangeFrom >= 0)
					{
						query = query.Where(x => x.BaseTax >= queryModel.AmountDueRangeFrom);
					}
				}
				else
				{
					if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
					{
						if (queryModel.AmountDueRangeFrom.HasValue && queryModel.AmountDueRangeFrom >= 0)
						{
							query = queryModel.CalculateTaxesForCurrentMonth
								? query.Where(x => x.CurrentWorkableTotalDue >= queryModel.AmountDueRangeFrom)
								: query.Where(x => x.NextWorkableTotalDue >= queryModel.AmountDueRangeFrom);
						}
					}
					else
					{
						if (queryModel.AmountDueRangeFrom >= 0)
						{
							query = queryModel.CalculateTaxesForCurrentMonth
								? query.Where(x => x.CurrentTotalDue >= queryModel.AmountDueRangeFrom)
								: query.Where(x => x.NextTotalDue >= queryModel.AmountDueRangeFrom);
						}
					}
				}
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> FilterOnSelectedHold(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!string.IsNullOrEmpty(queryModel.FilterByHold))
			{
				query = query.Where(x => x.HoldKeys.Any(y => y == queryModel.FilterByHold));
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> FilterOnSelectedPropertyType(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!string.IsNullOrEmpty(queryModel.FilterByPropertyType))
			{
				query = query.Where(x => x.PropertyTypes.Any(y => y == queryModel.FilterByPropertyType));
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> FilterOnSelectedSubjurisdiction(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.FilterBySubjurisdictionKey is null))
			{
				query = query.Where(x => x.SubjurisdictionKeys.Any(y => y == queryModel.FilterBySubjurisdictionKey));
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> OrderInRaven(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (queryModel.SortBy == Option_SortBy.Name)
			{
				query = query.OrderBy(x => x.OwnerName);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.CannotOweAnyTaxesBefore is null))
			{
				query = query.Where(x => x.YearsDue.Any(y => y < queryModel.CannotOweAnyTaxesBefore.Value) == false);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnCannotOweAnyTaxesAfter(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.CannotOweAnyTaxesAfter is null))
			{
				query = query.Where(x => x.YearsDue.Any(y => y > queryModel.CannotOweAnyTaxesAfter.Value) == false);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.MostRecentTaxesMustBeAfter is null))
			{
				query = query.Where(x => x.YearsDue.Any(y => y > queryModel.MostRecentTaxesMustBeAfter.Value) == true);
			}
			return query;
		}
		public static IRavenQueryable<PropertyOwnerRow> QueryOnRealPropertyTypeCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.RealPropertyTypeCannotOweAnyTaxesBefore is null))
			{
				query = query.Where(x => x.RealPropertyTypeYearsDue.Any(y => y < queryModel.RealPropertyTypeCannotOweAnyTaxesBefore.Value) == false);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnRealPropertyTypeMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.RealPropertyTypeMostRecentTaxesMustBeAfter is null))
			{
				query = query.Where(x => x.RealPropertyTypeYearsDue.Any() == false || x.RealPropertyTypeYearsDue.Any(y => y > queryModel.RealPropertyTypeMostRecentTaxesMustBeAfter.Value) == true);
			}
			return query;
		}
		public static IRavenQueryable<PropertyOwnerRow> QueryOnPersonalPropertyTypeCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore is null))
			{
				query = query.Where(x => x.PersonalPropertyTypeYearsDue.Any(y => y < queryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore.Value) == false);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnPersonalPropertyTypeMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter is null))
			{
				query = query.Where(x => x.PersonalPropertyTypeYearsDue.Any() == false || x.PersonalPropertyTypeYearsDue.Any(y => y > queryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter.Value) == true);
			}
			return query;
		}
		public static IRavenQueryable<PropertyOwnerRow> QueryOnOilPropertyTypeCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.OilPropertyTypeCannotOweAnyTaxesBefore is null))
			{
				query = query.Where(x => x.OilPropertyTypeYearsDue.Any(y => y < queryModel.OilPropertyTypeCannotOweAnyTaxesBefore.Value) == false);
			}
			return query;
		}
		public static IRavenQueryable<PropertyOwnerRow> QueryOnOilPropertyTypeMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.OilPropertyTypeMostRecentTaxesMustBeAfter is null))
			{
				query = query.Where(x => x.OilPropertyTypeYearsDue.Any() == false || x.OilPropertyTypeYearsDue.Any(y => y > queryModel.OilPropertyTypeMostRecentTaxesMustBeAfter.Value) == true);
			}
			return query;
		}
		public static IRavenQueryable<PropertyOwnerRow> QueryOnOtherPropertyTypeCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.OtherPropertyTypeCannotOweAnyTaxesBefore is null))
			{
				query = query.Where(x => x.OtherPropertyTypeYearsDue.Any(y => y < queryModel.OtherPropertyTypeCannotOweAnyTaxesBefore.Value) == false);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnOtherPropertyTypeMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter is null))
			{
				query = query.Where(x => x.OtherPropertyTypeYearsDue.Any() == false || x.OtherPropertyTypeYearsDue.Any(y => y > queryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter.Value) == true);
			}
			return query;
		}
		public static IRavenQueryable<PropertyOwnerRow> QueryOnUnknownPropertyTypeCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore is null))
			{
				query = query.Where(x => x.UnknownPropertyTypeYearsDue.Any(y => y < queryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore.Value) == false);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnUnknownPropertyTypeMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter is null))
			{
				query = query.Where(x => x.UnknownPropertyTypeYearsDue.Any() == false || x.UnknownPropertyTypeYearsDue.Any(y => y > queryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter.Value) == true);
			}
			return query;
		}
		public static IRavenQueryable<PropertyOwnerRow> QueryOnMobileHomePropertyTypeCannotOweAnyTaxesBefore(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore is null))
			{
				query = query.Where(x => x.MobileHomePropertyTypeYearsDue.Any(y => y < queryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore.Value) == false);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnMobileHomePropertyTypeMostRecentTaxesMustBeAfter(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter is null))
			{
				query = query.Where(x => x.MobileHomePropertyTypeYearsDue.Any() == false || x.MobileHomePropertyTypeYearsDue.Any(y => y > queryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.Value) == true);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnCurrentNextDelinquentTaxes(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (queryModel.NonDelinquent == Option_IncludeExclude.Exclude)
			{
				query = queryModel.CalculateTaxesForCurrentMonth
					? query.Where(x => x.IsCurrentDelinquent)
					: query.Where(x => x.IsNextDelinquent);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnCurrentNextDelinquentTaxesBySubjurisdiction(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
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

		public static IRavenQueryable<PropertyOwnerRow> QueryOnCurrentNextTotalDue(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (queryModel.ZeroDueAccounts == Option_IncludeExclude.Exclude)
			{
				query = queryModel.CalculateTaxesForCurrentMonth
					? query.Where(x => x.CurrentTotalDue > 0)
					: query.Where(x => x.NextTotalDue > 0);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnCurrentNextTotalDueBySubjurisdiction(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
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

		public static IRavenQueryable<PropertyOwnerRow> QueryOnCurrentNextWorkableTotalDue(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
			{
				query = queryModel.CalculateTaxesForCurrentMonth
					? query.Where(x => x.CurrentWorkableTotalDue > 0)
					: query.Where(x => x.NextWorkableTotalDue > 0);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnCurrentNextWorkingTotalDueBySubjurisdiction(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (queryModel.SelectSubjurisdictions)
			{
				if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
				{
					query = queryModel.CalculateTaxesForCurrentMonth ? query.Where(x => x.SubjurisdictionKeysWithCurrentWorkingTotalDue.Any(y => y.In(queryModel.SubjurisdictionKeys))) : query.Where(x => x.SubjurisdictionKeysWithNextWorkingTotalDue.Any(y => y.In(queryModel.SubjurisdictionKeys)));
				}
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnExcludeOrOnlyBankruptcies(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			switch (queryModel.Bankruptcies)
			{
				case Option_IncludeExcludeOnly.Exclude:
					query = query.Where(x => !x.HasAnyBankruptcies);
					break;
				case Option_IncludeExcludeOnly.Only:
					query = query.Where(x => x.HasAnyBankruptcies);
					break;
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnExcludeOrOnlyJudgments(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			switch (queryModel.Judgments)
			{
				case Option_IncludeExcludeOnly.Exclude:
					query = query.Where(x => !x.HasAnyJudgments);
					break;
				case Option_IncludeExcludeOnly.Only:
					query = query.Where(x => x.HasAnyJudgments);
					break;
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnExcludedHolds(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (queryModel.ExcludedHoldKeys.Any())
			{
				query = query.Where(x => x.HoldKeys.Any(y => y.In(queryModel.ExcludedHoldKeys)) == false);
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnRequiredHolds(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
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

		public static IRavenQueryable<PropertyOwnerRow> QueryOnExcludeOrOnlyQuarterPayCurrentYearAccounts(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			switch (queryModel.QuarterPayCurrentYearAccounts)
			{
				case Option_IncludeExcludeOnly.Exclude:
					query = query.Where(x => !x.HasAnyQuarterPayAccounts);
					break;
				case Option_IncludeExcludeOnly.Only:
					query = query.Where(x => x.HasAnyQuarterPayAccounts);
					break;
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnExcludeOrOnlySuits(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			switch (queryModel.Suits)
			{
				case Option_IncludeExcludeOnly.Exclude:
					query = query.Where(x => !x.HasAnySuits);
					break;
				case Option_IncludeExcludeOnly.Only:
					query = query.Where(x => x.HasAnySuits);
					break;
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnMustOweIn(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (!(queryModel.MustOweIn is null))
			{
				var value = queryModel.MustOweIn.Value;
				query = query.Where(x => x.YearsDue.Any(y => y == value));
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnSelectedPropertyTypes(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
		{
			if (string.IsNullOrEmpty(queryModel.FilterByPropertyType) && queryModel.PropertyTypes.Count != PropertyAccountType.GetAll().Count())
			{
				query = query.Where(x => x.PropertyTypes.In(queryModel.PropertyTypes));
			}
			return query;
		}

		public static IRavenQueryable<PropertyOwnerRow> QueryOnSelectedSubjurisdictions(this IRavenQueryable<PropertyOwnerRow> query, SubstantialListQueryModel queryModel)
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
	}
}