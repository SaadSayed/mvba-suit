using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class FilterIEnumerableOfEnterprisePropertyAccounts : RequestHandler<FilterIEnumerableOfEnterprisePropertyAccounts.Request, IEnumerable<EnterprisePropertyAccount>>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public FilterIEnumerableOfEnterprisePropertyAccounts(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        public static bool AmountIsInRange(decimal amount, IRangeQueryModel rangeQuery)
		{
			if (rangeQuery.AmountDueRangeFrom >= 0 && amount < rangeQuery.AmountDueRangeFrom)
			{
				return false;
			}
			if (rangeQuery.AmountDueRangeTo >= 0 && amount > rangeQuery.AmountDueRangeTo)
			{
				return false;
			}
			return true;
		}

		[UsedImplicitly]
		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnAmountTypeRange()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on amount type and range",
				Filter,
				state => !state.QueryModel.SelectSubjurisdictions,
				state => !(state.QueryModel.AmountType is null),
				state => state.QueryModel.AmountDueRangeFrom >= 0 || state.QueryModel.AmountDueRangeTo >= 0
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                if (state.QueryModel.AmountType == AmountType.BaseTax)
                {
                    // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
                    if (state.QueryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
                    {
                        state.EnterprisePropertyAccounts = FilterCurrentNextWorkableBaseTaxRange(state.EnterprisePropertyAccounts, state.QueryModel);
                    }
                    else
                    {
                        state.EnterprisePropertyAccounts = FilterBaseTaxRange(state.EnterprisePropertyAccounts, state.QueryModel);
                    }
                }
                else
                {
                    // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
                    if (state.QueryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
                    {
                        state.EnterprisePropertyAccounts = FilterCurrentNextWorkableTotalDueRange(state.EnterprisePropertyAccounts, state.QueryModel);
                    }
                    else
                    {
                        state.EnterprisePropertyAccounts = FilterTotalDueRange(state.EnterprisePropertyAccounts, state.QueryModel);
                    }
                }
                return Notification.Empty;
            }
        }

		[UsedImplicitly]
		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnAccountsWithNoAttorneyFees()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter accounts with no attorney fees",
				MyFilter,
				state => state.QueryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude
			);

            Notification MyFilter(EnterprisePropertyAccountsFilterState state)
            {
                // CurrentWorkableBaseTax gets sum of base taxes for tax records where CurrentFeeDue > 0, so
                // only keep those accounts where the sum > 0 because those have attorney fees
                state.EnterprisePropertyAccounts = Filter(state.EnterprisePropertyAccounts, x => x.CurrentWorkableBaseTax > 0, x => "Has No Attorney Fees");
                return Notification.Empty;
            }
        }


		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnCannotOweAnyTaxesBefore()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on cannot owe any taxes before",
				Filter,
				state => !(state.QueryModel.CannotOweAnyTaxesBefore is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x => !x.YearsDue.Any() || x.YearsDue.Min() >= state.QueryModel.CannotOweAnyTaxesBefore.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Owes taxes in "+x.YearsDue.Min()+" when CannotOweAnyTaxesBefore is "+state.QueryModel.CannotOweAnyTaxesBefore.Value);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnCannotOweAnyTaxesAfter()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on cannot owe any taxes after",
				Filter,
				state => !(state.QueryModel.CannotOweAnyTaxesAfter is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x => !x.YearsDue.Any() || x.YearsDue.Max() <= state.QueryModel.CannotOweAnyTaxesAfter.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Most recent tax year is "+x.YearsDue.Max()+" when CannotOweAnyTaxesAfter is "+state.QueryModel.CannotOweAnyTaxesAfter.Value);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnMostRecentTaxesMustBeAfter()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on most recent taxes must be after",
				Filter,
				state => !(state.QueryModel.MostRecentTaxesMustBeAfter is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x => !x.YearsDue.Any() || x.YearsDue.Max() > state.QueryModel.MostRecentTaxesMustBeAfter.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Most recent tax year is "+x.YearsDue.Max()+" when MostRecentTaxesMustBeAfter is "+state.QueryModel.MostRecentTaxesMustBeAfter.Value);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnRealPropertyTypeCannotOweAnyTaxesBefore()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on "+nameof(SubstantialListQueryModel.RealPropertyTypeCannotOweAnyTaxesBefore),
				Filter,
				state => !(state.QueryModel.RealPropertyTypeCannotOweAnyTaxesBefore is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x => !x.RealPropertyTypeYearsDue.Any() || x.PropertyType != PropertyAccountType.Real.Key || x.PropertyType == PropertyAccountType.Real.Key && x.RealPropertyTypeYearsDue.Min() >= state.QueryModel.RealPropertyTypeCannotOweAnyTaxesBefore.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Real property type owes taxes in "+x.RealPropertyTypeYearsDue.Min()+" when "+nameof(SubstantialListQueryModel.RealPropertyTypeCannotOweAnyTaxesBefore)+" is "+state.QueryModel.RealPropertyTypeCannotOweAnyTaxesBefore.Value);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnRealPropertyTypeMostRecentTaxesMustBeAfter()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on "+nameof(SubstantialListQueryModel.RealPropertyTypeMostRecentTaxesMustBeAfter),
				Filter,
				state => !(state.QueryModel.RealPropertyTypeMostRecentTaxesMustBeAfter is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x =>  !x.RealPropertyTypeYearsDue.Any() || x.PropertyType != PropertyAccountType.Real.Key ||x.PropertyType == PropertyAccountType.Real.Key && x.RealPropertyTypeYearsDue.Max() > state.QueryModel.RealPropertyTypeMostRecentTaxesMustBeAfter.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Real property type most recent tax year is "+x.RealPropertyTypeYearsDue.Max()+" when "+nameof(SubstantialListQueryModel.RealPropertyTypeMostRecentTaxesMustBeAfter)+" is "+state.QueryModel.RealPropertyTypeMostRecentTaxesMustBeAfter.Value);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnPersonalPropertyTypeCannotOweAnyTaxesBefore()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on "+nameof(SubstantialListQueryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore),
				Filter,
				state => !(state.QueryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x => !x.PersonalPropertyTypeYearsDue.Any() || x.PropertyType != PropertyAccountType.Personal.Key || x.PropertyType == PropertyAccountType.Personal.Key && x.PersonalPropertyTypeYearsDue.Min() >= state.QueryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Personal property type owes taxes in "+x.PersonalPropertyTypeYearsDue.Min()+" when "+nameof(SubstantialListQueryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore)+" is "+state.QueryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore.Value);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnPersonalPropertyTypeMostRecentTaxesMustBeAfter()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on "+nameof(SubstantialListQueryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter),
				Filter,
				state => !(state.QueryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x =>  !x.PersonalPropertyTypeYearsDue.Any() || x.PropertyType != PropertyAccountType.Personal.Key ||x.PropertyType == PropertyAccountType.Personal.Key && x.PersonalPropertyTypeYearsDue.Max() > state.QueryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Personal property type most recent tax year is "+x.PersonalPropertyTypeYearsDue.Max()+" when "+nameof(SubstantialListQueryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter)+" is "+state.QueryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter.Value);
                return Notification.Empty;
            }
        }
		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnOilPropertyTypeCannotOweAnyTaxesBefore()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on "+nameof(SubstantialListQueryModel.OilPropertyTypeCannotOweAnyTaxesBefore),
				Filter,
				state => !(state.QueryModel.OilPropertyTypeCannotOweAnyTaxesBefore is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x => !x.OilPropertyTypeYearsDue.Any() || x.PropertyType != PropertyAccountType.Oil.Key || x.PropertyType == PropertyAccountType.Oil.Key && x.OilPropertyTypeYearsDue.Min() >= state.QueryModel.OilPropertyTypeCannotOweAnyTaxesBefore.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Oil property type owes taxes in "+x.OilPropertyTypeYearsDue.Min()+" when "+nameof(SubstantialListQueryModel.OilPropertyTypeCannotOweAnyTaxesBefore)+" is "+state.QueryModel.OilPropertyTypeCannotOweAnyTaxesBefore.Value);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnOilPropertyTypeMostRecentTaxesMustBeAfter()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on "+nameof(SubstantialListQueryModel.OilPropertyTypeMostRecentTaxesMustBeAfter),
				Filter,
				state => !(state.QueryModel.OilPropertyTypeMostRecentTaxesMustBeAfter is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x =>  !x.OilPropertyTypeYearsDue.Any() || x.PropertyType != PropertyAccountType.Oil.Key ||x.PropertyType == PropertyAccountType.Oil.Key && x.OilPropertyTypeYearsDue.Max() > state.QueryModel.OilPropertyTypeMostRecentTaxesMustBeAfter.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Oil property type most recent tax year is "+x.OilPropertyTypeYearsDue.Max()+" when "+nameof(SubstantialListQueryModel.OilPropertyTypeMostRecentTaxesMustBeAfter)+" is "+state.QueryModel.OilPropertyTypeMostRecentTaxesMustBeAfter.Value);
                return Notification.Empty;
            }
        }
		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnOtherPropertyTypeCannotOweAnyTaxesBefore()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on "+nameof(SubstantialListQueryModel.OtherPropertyTypeCannotOweAnyTaxesBefore),
				Filter,
				state => !(state.QueryModel.OtherPropertyTypeCannotOweAnyTaxesBefore is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x => !x.OtherPropertyTypeYearsDue.Any() || x.PropertyType != PropertyAccountType.Other.Key || x.PropertyType == PropertyAccountType.Other.Key && x.OtherPropertyTypeYearsDue.Min() >= state.QueryModel.OtherPropertyTypeCannotOweAnyTaxesBefore.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Other property type owes taxes in "+x.OtherPropertyTypeYearsDue.Min()+" when "+nameof(SubstantialListQueryModel.OtherPropertyTypeCannotOweAnyTaxesBefore)+" is "+state.QueryModel.OtherPropertyTypeCannotOweAnyTaxesBefore.Value);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnOtherPropertyTypeMostRecentTaxesMustBeAfter()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on "+nameof(SubstantialListQueryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter),
				Filter,
				state => !(state.QueryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x =>  !x.OtherPropertyTypeYearsDue.Any() || x.PropertyType != PropertyAccountType.Other.Key ||x.PropertyType == PropertyAccountType.Other.Key && x.OtherPropertyTypeYearsDue.Max() > state.QueryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Other property type most recent tax year is "+x.OtherPropertyTypeYearsDue.Max()+" when "+nameof(SubstantialListQueryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter)+" is "+state.QueryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter.Value);
                return Notification.Empty;
            }
        }
		
		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnUnknownPropertyTypeCannotOweAnyTaxesBefore()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on "+nameof(SubstantialListQueryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore),
				Filter,
				state => !(state.QueryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x => !x.UnknownPropertyTypeYearsDue.Any() || x.PropertyType != PropertyAccountType.Unknown.Key || x.PropertyType == PropertyAccountType.Unknown.Key && x.UnknownPropertyTypeYearsDue.Min() >= state.QueryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Unknown property type owes taxes in "+x.UnknownPropertyTypeYearsDue.Min()+" when "+nameof(SubstantialListQueryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore)+" is "+state.QueryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore.Value);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnUnknownPropertyTypeMostRecentTaxesMustBeAfter()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on "+nameof(SubstantialListQueryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter),
				Filter,
				state => !(state.QueryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x =>  !x.UnknownPropertyTypeYearsDue.Any() || x.PropertyType != PropertyAccountType.Unknown.Key ||x.PropertyType == PropertyAccountType.Unknown.Key && x.UnknownPropertyTypeYearsDue.Max() > state.QueryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "Unknown property type most recent tax year is "+x.UnknownPropertyTypeYearsDue.Max()+" when "+nameof(SubstantialListQueryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter)+" is "+state.QueryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter.Value);
                return Notification.Empty;
            }
        }
		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnMobileHomePropertyTypeCannotOweAnyTaxesBefore()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on "+nameof(SubstantialListQueryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore),
				Filter,
				state => !(state.QueryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x => !x.MobileHomePropertyTypeYearsDue.Any() || x.PropertyType != PropertyAccountType.MobileHome.Key || x.PropertyType == PropertyAccountType.MobileHome.Key && x.MobileHomePropertyTypeYearsDue.Min() >= state.QueryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "MobileHome property type owes taxes in "+x.MobileHomePropertyTypeYearsDue.Min()+" when "+nameof(SubstantialListQueryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore)+" is "+state.QueryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore.Value);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnMobileHomePropertyTypeMostRecentTaxesMustBeAfter()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on "+nameof(SubstantialListQueryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter),
				Filter,
				state => !(state.QueryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x =>  !x.MobileHomePropertyTypeYearsDue.Any() || x.PropertyType != PropertyAccountType.MobileHome.Key ||x.PropertyType == PropertyAccountType.MobileHome.Key && x.MobileHomePropertyTypeYearsDue.Max() > state.QueryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.Value, 
                    // ReSharper disable once PossibleInvalidOperationException
                    x=> "MobileHome property type most recent tax year is "+x.MobileHomePropertyTypeYearsDue.Max()+" when "+nameof(SubstantialListQueryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter)+" is "+state.QueryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.Value);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnCannotOweIn()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on cannot owe in",
				Filter,
				state => !(state.QueryModel.CannotOweIn is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                // ReSharper disable once PossibleInvalidOperationException
                var value = state.QueryModel.CannotOweIn.Value;
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.YearsDue.Any(y => y == value) == false, x=> "Owes taxes in "+value);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnCurrentDelinquentTaxes()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on current delinquent taxes",
				Filter,
				state => state.QueryModel.NonDelinquent == Option_IncludeExclude.Exclude,
				state => state.QueryModel.CalculateTaxesForCurrentMonth
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.IsCurrentDelinquent, x=>"Is not CurrentDelinquent");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnCurrentDelinquentTaxesBySubjurisdiction()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on current delinquent taxes by subjurisdiction",
				Filter,
				state => state.QueryModel.SelectSubjurisdictions,
				state => state.QueryModel.NonDelinquent == Option_IncludeExclude.Exclude,
				state => state.QueryModel.SubjurisdictionKeys?.Count > 0,
				state => state.QueryModel.CalculateTaxesForCurrentMonth
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts,
                    x => x.SubjurisdictionKeysWithCurrentDelinquentTaxes.Any(y => state.QueryModel.SubjurisdictionKeys.Contains(y)),
                    x => "Does not have delinquent taxes in any requested subjurisdiction");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnCurrentTotalDue()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on current total due",
				Filter,
				state => state.QueryModel.ZeroDueAccounts == Option_IncludeExclude.Exclude,
				state => state.QueryModel.CalculateTaxesForCurrentMonth
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.CurrentTotalDue > 0, x => "CurrentTotalDue is not > 0");
                return Notification.Empty;
            }
        }


		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnCurrentTotalDueBySubjurisdiction()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on current total due by subjurisdiction",
				Filter,
				state => state.QueryModel.SelectSubjurisdictions,
				state => state.QueryModel.ZeroDueAccounts == Option_IncludeExclude.Exclude,
				state => state.QueryModel.SubjurisdictionKeys?.Count > 0,
				state => state.QueryModel.CalculateTaxesForCurrentMonth
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts,
                    x => x.SubjurisdictionKeysWithNonZeroCurrentTotalDue.Any(y => state.QueryModel.SubjurisdictionKeys.Contains(y)),
                    x => "Does not have non-zero current total due in any requested subjurisdiction");
                return Notification.Empty;
            }
        }


		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnCurrentWorkableTotalDue()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on current workable total due",
				Filter,
				state => state.QueryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude,
				state => state.QueryModel.CalculateTaxesForCurrentMonth
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.CurrentWorkableTotalDue > 0, x => "CurrentWorkableTotalDue is not > 0");
                return Notification.Empty;
            }
        }


		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnCurrentWorkableTotalDueBySubjurisdiction()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on current workable total due by subjurisdiction",
				Filter,
				state => state.QueryModel.SelectSubjurisdictions,
				state => state.QueryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude,
				state => state.QueryModel.CalculateTaxesForCurrentMonth,
				state => state.QueryModel.SubjurisdictionKeys?.Count > 0
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts,
                    x => x.SubjurisdictionKeysWithCurrentWorkingTotalDue.Any(y => state.QueryModel.SubjurisdictionKeys.Contains(y)),
                    x => "Does not have current working total due in any requested subjurisdiction");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnExcludeBankruptcies()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on exclude bankruptcies",
				Filter,
				state => state.QueryModel.Bankruptcies == Option_IncludeExcludeOnly.Exclude);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => string.IsNullOrEmpty(x.GetBankruptcyCaseNumber()), x=>"Has a bankruptcy case number - "+x.GetBankruptcyCaseNumber());
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnExcludedHolds()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on excluded holds",
				Filter,
				state => state.QueryModel.ExcludedHoldKeys?.Any() == true);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    x => !x.HoldKeys.Any(y => state.QueryModel.ExcludedHoldKeys.Contains(y)),
                    x => "Has excluded hold(s) "+string.Join(", ", x.HoldKeys.Where(y=> state.QueryModel.ExcludedHoldKeys.Contains(y))));
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnRequiredHolds()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on required holds",
				Filter,
				state => state.QueryModel.RequiredHoldKeys?.Any() == true);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts, 
                    x => state.QueryModel.RequiredHoldKeys.All(y => x.HoldKeys.Contains(y)),
                    x => "Has required hold(s) "+string.Join(", ", x.HoldKeys.Where(y=> state.QueryModel.RequiredHoldKeys.Contains(y))));
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnExcludeJudgments()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on exclude judgments",
				Filter,
				state => state.QueryModel.Judgments == Option_IncludeExcludeOnly.Exclude);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.GetJudgmentDate() is null, x=> "Has a judgment date: "+x.GetJudgmentDate().DisplayAs_9_23_1976());
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnExcludeQuarterPayCurrentYearAccounts()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on exclude quarter pay current year accounts",
				Filter,
				state => state.QueryModel.QuarterPayCurrentYearAccounts == Option_IncludeExcludeOnly.Exclude);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => !x.IsQuarterPayCurrentYearAccount, x=>"Is a quarter pay current year account");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnExcludeReturns()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on exclude returns",
				Filter,
				state => state.QueryModel.Returns == Option_IncludeExcludeOnly.Exclude);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => !x.ReturnDate.HasValue, x=>"Has a return date - "+x.ReturnDate.DisplayAs_9_23_1976());
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnExcludeSuits()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on exclude suits",
				Filter,
				state => state.QueryModel.Suits == Option_IncludeExcludeOnly.Exclude);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => string.IsNullOrEmpty(x.GetSuitCauseNumber()), x=>"Has a suit case number - "+x.GetSuitCauseNumber());
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnMustOweIn()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on must owe in",
				Filter,
				state => !(state.QueryModel.MustOweIn is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                // ReSharper disable once PossibleInvalidOperationException
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.YearsDue.Contains(state.QueryModel.MustOweIn.Value), x=>"Does not owe in "+state.QueryModel.MustOweIn);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnMustOweTaxesBefore()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on must owe taxes before",
				Filter,
				state => !(state.QueryModel.MustOweTaxesBefore is null));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                // ReSharper disable once PossibleInvalidOperationException
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.YearsDue.Any(y => y < state.QueryModel.MustOweTaxesBefore.Value), x=> "Does not owe taxes before "+state.QueryModel.MustOweTaxesBefore);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnNextDelinquentTaxes()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on next delinquent taxes",
				Filter,
				state => state.QueryModel.NonDelinquent == Option_IncludeExclude.Exclude,
				state => !state.QueryModel.CalculateTaxesForCurrentMonth
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.IsNextDelinquent, x=> "Is not delinquent next month");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnNextDelinquentTaxesBySubjurisdiction()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on next delinquent taxes by subjurisdiction",
				Filter,
				state => state.QueryModel.SelectSubjurisdictions,
				state => state.QueryModel.NonDelinquent == Option_IncludeExclude.Exclude,
				state => state.QueryModel.SubjurisdictionKeys?.Count > 0,
				state => !state.QueryModel.CalculateTaxesForCurrentMonth
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts,
                    x => x.SubjurisdictionKeysWithNextDelinquentTaxes.Any(y => state.QueryModel.SubjurisdictionKeys.Contains(y)),
                    x => "Does not have delinquent taxes next month in any requested subjurisdiction");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnNextTotalDue()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on next total due",
				Filter,
				state => state.QueryModel.ZeroDueAccounts == Option_IncludeExclude.Exclude,
				state => !state.QueryModel.CalculateTaxesForCurrentMonth
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.NextTotalDue > 0, x => "Next total due is not > 0");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnNextTotalDueBySubjurisdiction()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on next total due by subjurisdiction",
				Filter,
				state => state.QueryModel.SelectSubjurisdictions,
				state => state.QueryModel.ZeroDueAccounts == Option_IncludeExclude.Exclude,
				state => state.QueryModel.SubjurisdictionKeys?.Count > 0,
				state => !state.QueryModel.CalculateTaxesForCurrentMonth
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts,
                    x => x.SubjurisdictionKeysWithNonZeroNextTotalDue.Any(y => state.QueryModel.SubjurisdictionKeys.Contains(y)),
                    x => "Does not have SubjurisdictionKeysWithNonZeroNextTotalDue in any requested subjurisdiction");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnNextWorkableTotalDue()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on next workable total due",
				Filter,
				state => state.QueryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude,
				state => !state.QueryModel.CalculateTaxesForCurrentMonth
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.NextWorkableTotalDue > 0, x => "NextWorkableTotalDue is not > 0");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnNextWorkableTotalDueBySubjurisdiction()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on next workable total due by subjurisdiction",
				Filter,
				state => state.QueryModel.SelectSubjurisdictions,
				state => state.QueryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude,
				state => !state.QueryModel.CalculateTaxesForCurrentMonth,
				state => state.QueryModel.SubjurisdictionKeys?.Count > 0
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(
                    state.EnterprisePropertyAccounts,
                    x => x.SubjurisdictionKeysWithNextWorkingTotalDue.Any(y => state.QueryModel.SubjurisdictionKeys.Contains(y)),
                    x => "Does not have working total due next month in any requested subjurisdiction");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnOnlyBankruptcies()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on only bankruptcies",
				Filter,
				state => state.QueryModel.Bankruptcies == Option_IncludeExcludeOnly.Only);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => !string.IsNullOrEmpty(x.GetBankruptcyCaseNumber()), x => "Does not have a bankruptcy case number");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnOnlyJudgments()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on only judgments",
				Filter,
				state => state.QueryModel.Judgments == Option_IncludeExcludeOnly.Only);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => !(x.GetJudgmentDate() is null), x => "Does not have a Judgment date");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnOnlyQuarterPayCurrentYearAccounts()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on only quarter pay current year accounts",
				Filter,
				state => state.QueryModel.QuarterPayCurrentYearAccounts == Option_IncludeExcludeOnly.Only);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.IsQuarterPayCurrentYearAccount, x => "Is not a quarter pay current year account");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnOnlyReturns()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on only returns",
				Filter,
				state => state.QueryModel.Returns == Option_IncludeExcludeOnly.Only);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.ReturnDate.HasValue, x => "Return date is null");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnOnlySuits()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on only suits",
				Filter,
				state => state.QueryModel.Suits == Option_IncludeExcludeOnly.Only);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => !string.IsNullOrEmpty(x.GetSuitCauseNumber()), x=>"Does not have a suit cause number");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnSelectedHold()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on selected hold",
				Filter,
				state => !string.IsNullOrEmpty(state.QueryModel.FilterByHold));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.HoldKeys.Any(y => y == state.QueryModel.FilterByHold), x => "Does not have a requested hold");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnSelectedPropertyType()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on selected property type",
				Filter,
				state => !string.IsNullOrEmpty(state.QueryModel.FilterByPropertyType));

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.PropertyType == state.QueryModel.FilterByPropertyType, x=>"Property type "+x.PropertyType+" is not "+state.QueryModel.FilterByPropertyType);
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnSelectedPropertyTypes()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on selected property types",
				Filter,
				state => string.IsNullOrEmpty(state.QueryModel.FilterByPropertyType),
				state => state.QueryModel.PropertyTypes.Count > 0,
				state => state.QueryModel.PropertyTypes.Count != PropertyAccountType.GetAll().Count()
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => state.QueryModel.PropertyTypes.Contains(x.PropertyType), x => "Property type "+x.PropertyType+" is not one of the requested types");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnSelectedSubjurisdiction()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on selected subjurisdiction",
				Filter,
				state => !string.IsNullOrEmpty(state.QueryModel.FilterBySubjurisdictionKey)
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.SubjurisdictionKeys.Any(y => y == state.QueryModel.FilterBySubjurisdictionKey), x=> "Does not owe in the requested subjurisdiction");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnSelectedSubjurisdictions()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on selected subjurisdictions",
				Filter,
				state => state.QueryModel.SelectSubjurisdictions,
				state => state.QueryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Include,
				state => state.QueryModel.NonDelinquent == Option_IncludeExclude.Include,
				state => state.QueryModel.ZeroDueAccounts == Option_IncludeExclude.Include,
				state => state.QueryModel.SubjurisdictionKeys?.Count > 0
			);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.SubjurisdictionKeys.Any(y => state.QueryModel.SubjurisdictionKeys.Contains(y)), x => "Does not owe in any of the requested subjurisdictions");
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnValidNames()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on valid names",
				Filter,
				state => state.QueryModel.InvalidNames == Option_IncludeExclude.Exclude);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.HasValidOwnerName, x=> "Has an invalid owner name - "+x.OwnerName+" - and/or has an invalid address - "+(x.OwnerAddress?.IsValid == false?x.OwnerAddress.FormatUsingSeparator(",") : ""));
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnRequireDelinquentTaxesInAtLeastOneSelectedSubjurisdiction()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on require delinquent taxes in at least one selected subjurisdiction",
				Filter,
				state => state.QueryModel.RequireExcludeAccountsWithSelectedSubjurisdictions == Option_IncludeExcludeOnly.Only);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => x.SubjurisdictionKeys.Intersect(state.QueryModel.RequireExcludeAccountsSubjurisdictionKeys).Any(), x=> "Does not have delinquent tax records in: "+state.QueryModel.RequireExcludeAccountsSubjurisdictionKeys.Join(", "));
                return Notification.Empty;
            }
        }

		public static ProcessStep<EnterprisePropertyAccountsFilterState> FilterOnExcludeAccountsWithDelinquentTaxesInAnySelectedSubjurisdiction()
		{
            return new ProcessStep<EnterprisePropertyAccountsFilterState>("Filter on exclude accounts with delinquent taxes in any selected subjurisdiction",
				Filter,
				state => state.QueryModel.RequireExcludeAccountsWithSelectedSubjurisdictions == Option_IncludeExcludeOnly.Exclude);

            Notification Filter(EnterprisePropertyAccountsFilterState state)
            {
                state.EnterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.Filter(state.EnterprisePropertyAccounts, x => !x.SubjurisdictionKeys.Intersect(state.QueryModel.RequireExcludeAccountsSubjurisdictionKeys).Any(), x=> "Has delinquent tax records in: "+state.QueryModel.RequireExcludeAccountsSubjurisdictionKeys.Intersect(x.SubjurisdictionKeys).Join(", "));
                return Notification.Empty;
            }
        }

		private static IEnumerable<EnterprisePropertyAccount> Order(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, SubstantialListQueryModel queryModel)
		{
			switch (queryModel.SortBy)
			{
				case Option_SortBy.AccountNumber:
					enterprisePropertyAccounts = enterprisePropertyAccounts.OrderBy(x => x.AccountNumber);
					break;
				case Option_SortBy.Name:
					enterprisePropertyAccounts = enterprisePropertyAccounts.OrderBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
					break;
				case Option_SortBy.TotalDueDescending:
					if (queryModel.CalculateTaxesForCurrentMonth)
					{
						if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
						{
							enterprisePropertyAccounts = queryModel.NonDelinquent == Option_IncludeExclude.Exclude
								? enterprisePropertyAccounts.OrderByDescending(x => x.CurrentWorkableDelinquentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber)
								: enterprisePropertyAccounts.OrderByDescending(x => x.CurrentWorkableTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
						}
						else
						{
							enterprisePropertyAccounts = queryModel.NonDelinquent == Option_IncludeExclude.Exclude
								? enterprisePropertyAccounts.OrderByDescending(x => x.CurrentDelinquentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber)
								: enterprisePropertyAccounts.OrderByDescending(x => x.CurrentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
						}
					}
					else
					{
						if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
						{
							enterprisePropertyAccounts = queryModel.NonDelinquent == Option_IncludeExclude.Exclude
								? enterprisePropertyAccounts.OrderByDescending(x => x.NextWorkableDelinquentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber)
								: enterprisePropertyAccounts.OrderByDescending(x => x.NextWorkableTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
						}
						else
						{
							enterprisePropertyAccounts = queryModel.NonDelinquent == Option_IncludeExclude.Exclude
								? enterprisePropertyAccounts.OrderByDescending(x => x.NextDelinquentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber)
								: enterprisePropertyAccounts.OrderByDescending(x => x.NextTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
						}
					}
					break;
			}

			return enterprisePropertyAccounts;
		}

		public static IEnumerable<T> OrderOutsideRaven<T>(IEnumerable<T> propertyAccounts, SubstantialListQueryModel queryModel)
			where T : IHaveAccountNumberOwnerNameTotalDue
		{
			switch (queryModel.SortBy)
			{
				case Option_SortBy.AccountNumber:
					return propertyAccounts.OrderBy(x => x.AccountNumber);
				case Option_SortBy.Name:
					return propertyAccounts.OrderBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
				default: // Option_SortBy.TotalDueDescending
					return propertyAccounts.OrderByDescending(x => x.TotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber);
			}
		}


		public static IEnumerable<T> RemoveNonQuarterPayTaxRecords<T>(IEnumerable<T> propertyAccounts, SubstantialListQueryModel queryModel, IMediator mediator)
			where T : IHaveTaxRecords
		{
			if (ShouldUseCustomPaging(queryModel))
			{
				var converted = propertyAccounts.Cast<IHaveTaxRecords>();
				var result = mediator.Send(new FilterAccountsByTaxRecords.Request(converted, queryModel)).Result;
				return result.Cast<T>(); // convert back
			}
			return propertyAccounts;
		}

		public static IEnumerable<T> FilterByTaxRange<T>(IEnumerable<T> propertyAccounts, SubstantialListQueryModel queryModel, IMediator mediator)
			where T : IHaveTaxRecords
		{
			if (ShouldUseCustomPaging(queryModel))
			{
				var converted = propertyAccounts.Cast<IHaveTaxRecords>();
				var result = mediator.Send(new FilterAccountsByTaxRecords.Request(converted, queryModel)).Result;
				return result.Cast<T>(); // convert back
			}
			return propertyAccounts;
		}

		public static bool ShouldUseCustomPaging(SubstantialListQueryModel queryModel)
		{
			return queryModel.QuarterPays != Option_IncludeExcludeOnly.Include ||
			       FilterTaxRecords.ShouldUseCustomPaging(queryModel);
		}

		private static IEnumerable<EnterprisePropertyAccount> FilterBaseTaxRange(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, IRangeQueryModel queryModel)
		{
			if (queryModel.AmountDueRangeFrom >= 0)
			{
				enterprisePropertyAccounts = Filter(enterprisePropertyAccounts, x => x.BaseTax >= queryModel.AmountDueRangeFrom, x=> "BaseTax "+x.BaseTax+" < "+queryModel.AmountDueRangeFrom);
			}
			if (queryModel.AmountDueRangeTo >= 0)
			{
				enterprisePropertyAccounts = Filter(enterprisePropertyAccounts, x => x.BaseTax <= queryModel.AmountDueRangeTo, x=> "BaseTax "+x.BaseTax+" > "+queryModel.AmountDueRangeTo);
			}
			return enterprisePropertyAccounts;
		}

        private static IEnumerable<EnterprisePropertyAccount> Filter(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, Antlr.Runtime.Misc.Func<EnterprisePropertyAccount, bool> filterFunction, Antlr.Runtime.Misc.Func<EnterprisePropertyAccount,string> getEliminationReason)
		{
			foreach (var row in enterprisePropertyAccounts)
			{
				if (filterFunction(row))
				{
					yield return row;
				}
				else
				{
					row.EliminatedBy(getEliminationReason(row));
				}
			}
		}

		private static IEnumerable<EnterprisePropertyAccount> FilterCurrentNextWorkableBaseTaxRange(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, SubstantialListQueryModel queryModel)
		{
			if (queryModel.AmountDueRangeFrom >= 0)
			{
				enterprisePropertyAccounts = queryModel.CalculateTaxesForCurrentMonth 
					? Filter(enterprisePropertyAccounts, x => x.CurrentWorkableBaseTax >= queryModel.AmountDueRangeFrom, x=> "CurrentWorkableBaseTax "+x.CurrentWorkableBaseTax+" < "+queryModel.AmountDueRangeFrom) 
					: Filter(enterprisePropertyAccounts, x => x.NextWorkableBaseTax >= queryModel.AmountDueRangeFrom, x=>"NextWorkableBaseTax "+x.NextWorkableBaseTax+" < "+queryModel.AmountDueRangeFrom);
			}
			if (queryModel.AmountDueRangeTo >= 0)
			{
				enterprisePropertyAccounts = queryModel.CalculateTaxesForCurrentMonth 
					? Filter(enterprisePropertyAccounts, x => x.CurrentWorkableBaseTax <= queryModel.AmountDueRangeTo, x=> "CurrentWorkableBaseTax "+x.CurrentWorkableBaseTax+" > "+queryModel.AmountDueRangeTo) 
					: Filter(enterprisePropertyAccounts, x => x.NextWorkableBaseTax <= queryModel.AmountDueRangeTo, x=>"NextWorkableBaseTax "+x.NextWorkableBaseTax+" > "+queryModel.AmountDueRangeFrom);
			}
			return enterprisePropertyAccounts;
		}

		private static IEnumerable<EnterprisePropertyAccount> FilterCurrentNextWorkableTotalDueRange(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, SubstantialListQueryModel queryModel)
		{
			if (queryModel.AmountDueRangeFrom >= 0)
			{
				enterprisePropertyAccounts = queryModel.CalculateTaxesForCurrentMonth
					? Filter(enterprisePropertyAccounts, x => x.CurrentWorkableTotalDue >= queryModel.AmountDueRangeFrom, x=>"CurrentWorkableTotalDue "+x.CurrentWorkableTotalDue+" < "+queryModel.AmountDueRangeTo)
					: Filter(enterprisePropertyAccounts, x => x.NextWorkableTotalDue >= queryModel.AmountDueRangeFrom, x=>"NextWorkableTotalDue "+x.NextWorkableTotalDue+" < "+queryModel.AmountDueRangeFrom);
			}
			if (queryModel.AmountDueRangeTo >= 0)
			{
				enterprisePropertyAccounts = queryModel.CalculateTaxesForCurrentMonth
					? Filter(enterprisePropertyAccounts, x => x.CurrentWorkableTotalDue <= queryModel.AmountDueRangeTo, x=>"CurrentWorkableTotalDue "+x.CurrentWorkableTotalDue+" > "+queryModel.AmountDueRangeFrom)
					: Filter(enterprisePropertyAccounts, x => x.NextWorkableTotalDue <= queryModel.AmountDueRangeTo, x=>"NextWorkableTotalDue "+x.NextWorkableTotalDue+" > "+queryModel.AmountDueRangeTo);
			}
			return enterprisePropertyAccounts;
		}

		private static IEnumerable<EnterprisePropertyAccount> FilterTotalDueRange(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, SubstantialListQueryModel queryModel)
		{
			if (queryModel.AmountDueRangeFrom >= 0)
			{
				enterprisePropertyAccounts = queryModel.CalculateTaxesForCurrentMonth
					? Filter(enterprisePropertyAccounts, x => x.CurrentTotalDue >= queryModel.AmountDueRangeFrom, x=>"CurrentTotalDue "+x.CurrentTotalDue+" < "+queryModel.AmountDueRangeFrom)
					: Filter(enterprisePropertyAccounts, x => x.NextTotalDue >= queryModel.AmountDueRangeFrom, x=>"NextTotalDue "+x.NextTotalDue+" < "+queryModel.AmountDueRangeFrom);
			}
			if (queryModel.AmountDueRangeTo >= 0)
			{
				enterprisePropertyAccounts = queryModel.CalculateTaxesForCurrentMonth
					? Filter(enterprisePropertyAccounts, x => x.CurrentTotalDue <= queryModel.AmountDueRangeTo, x=>"CurrentTotalDue "+x.CurrentTotalDue+" > "+queryModel.AmountDueRangeTo)
					: Filter(enterprisePropertyAccounts, x => x.NextTotalDue <= queryModel.AmountDueRangeTo, x=>"NextTotalDue "+x.NextTotalDue+" > "+queryModel.AmountDueRangeTo);
			}
			return enterprisePropertyAccounts;
		}

		public static IEnumerable<T> FilterByAmountRange<T>(IEnumerable<T> propertyAccounts, IRangeQueryModel queryModel, [CanBeNull] HashSet<string> wantedSubjurisdictionKeys)
			where T : IHaveSubjurisdictionTotalsAndTotalDue
		{
			return propertyAccounts.Where(row => RowIsInRange(row, queryModel, wantedSubjurisdictionKeys));
		}

		private static bool RowIsInRange(IHaveSubjurisdictionTotalsAndTotalDue row, IRangeQueryModel rangeQuery, [CanBeNull] ICollection<string> wantedSubjurisdictionKeys)
		{
			if (row.TotalDue == 0 && rangeQuery.ZeroDueAccounts != Option_IncludeExclude.Include)
			{
				return false;
			}
			if (rangeQuery.AmountDueRangeFrom is null && rangeQuery.AmountDueRangeTo is null)
			{
				return true;
			}
			if (rangeQuery.AmountType == AmountType.BaseTax)
			{
				var subjurisdictionTotals = row.SubjurisdictionTotals.Where(x => wantedSubjurisdictionKeys?.Contains(x.SubjurisdictionKey) != false);
				var baseTax = subjurisdictionTotals.Sum(x => x.BaseTax);
				if (!AmountIsInRange(baseTax, rangeQuery))
				{
					row.EliminatedBy("BaseTax out of range");
					return false;
				}
			}
			else if (rangeQuery.AmountType == AmountType.TotalDue)
			{
				if (!AmountIsInRange(row.TotalDue, rangeQuery))
				{
					row.EliminatedBy("TotalDue out of range");
					return false;
				}
			}
			return true;
        }

        protected override IEnumerable<EnterprisePropertyAccount> Handle(Request request)
        {
            var enterprisePropertyAccounts = request.EnterprisePropertyAccounts;
            var queryModel = request.QueryModel;

            var state = new EnterprisePropertyAccountsFilterState
            {
                QueryModel = queryModel,
                EnterprisePropertyAccounts = enterprisePropertyAccounts
            };
            Process<EnterprisePropertyAccountsFilterState>
                .For(this)
                .Execute(state);

            enterprisePropertyAccounts = RemoveNonQuarterPayTaxRecords(state.EnterprisePropertyAccounts, queryModel, _mediator);

            return Order(enterprisePropertyAccounts, queryModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<EnterprisePropertyAccount>>
        {
            public Request(SubstantialListQueryModel queryModel, IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts)
            {
                QueryModel = queryModel;
                EnterprisePropertyAccounts = enterprisePropertyAccounts;
            }

            public IEnumerable<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
            public SubstantialListQueryModel QueryModel { get; }
        }
    }
}