using System;

using JetBrains.Annotations;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.TaxCalculation
{
	public interface IFeeApplication
	{
		int SortOrderNumber { get; }
		void ApplyFee(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear);
		bool IsMatch(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear);
	}

	/// <summary>
	/// 33.07
	/// </summary>
	[UsedImplicitly]
	public class CollectionFeeApplication : IFeeApplication
	{
		public bool IsMatch(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			// http://www.statutes.legis.state.tx.us/Docs/TX/htm/TX.33.htm Sec 33.07
			return CollectionFeeApplicableForYear(ratePerYear)
				&& IsStillDelinquentAsOfJuly1stAfterTaxYear(taxRecordDto)
				&& HasBeenDelinquentLongerThanAMonth(taxRecordDto);
		}

		private static bool CollectionFeeApplicableForYear(RateSchedule.RatePerYear ratePerYear)
		{
			return ratePerYear.CollectionFeeRateApplicable;
		}

		public int SortOrderNumber => 3;

		public void ApplyFee(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			taxRecordDto.FeeSource = FeeType.CollectionFee;
			taxRecordDto.FeeRate = ratePerYear.CollectionFeeRate;
		}

		private static bool HasBeenDelinquentLongerThanAMonth(TaxCalcInputs taxRecordDto)
		{
			return taxRecordDto.CurrentDueDate.MonthsSince(taxRecordDto.DelinquencyDate) > 1;
		}

		private static bool IsStillDelinquentAsOfJuly1stAfterTaxYear(TaxRecordDto taxRecordDto)
		{
// ReSharper disable once InconsistentNaming
			var july1stAfterTaxYear = new DateTime(taxRecordDto.TaxYear + 1, 7, 1);
			return taxRecordDto.CurrentDueDate >= july1stAfterTaxYear;
		}
	}

	/// <summary>
	/// 33.11
	/// </summary>
	[UsedImplicitly]
	public class EarlyCollectionFeeApplication : IFeeApplication
	{
		public bool IsMatch(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			return HasBeenDelinquentAtLeast2Months(taxRecordDto) && IsForAPersonalPropertyAccount(taxRecordDto) && AttorneyFee3311EnabledForSubjurisdiction(ratePerYear);
		}

		private static bool AttorneyFee3311EnabledForSubjurisdiction(RateSchedule.RatePerYear ratePerYear)
		{
			return ratePerYear.Fee3311Enabled;
		}

		public int SortOrderNumber => 4;

		public void ApplyFee(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			taxRecordDto.FeeSource = FeeType.EarlyCollectionFee;
			taxRecordDto.FeeRate = ratePerYear.Fee3311Rate;
		}

		private static bool IsForAPersonalPropertyAccount(TaxRecordDto taxRecordDto)
		{
			return taxRecordDto.PropertyType == PropertyAccountType.Personal;
		}

		private static bool HasBeenDelinquentAtLeast2Months(TaxCalcInputs taxRecordDto)
		{
			var monthsDelinquent = taxRecordDto.CurrentDueDate.MonthsSince(taxRecordDto.DelinquencyDate);
			return monthsDelinquent > 2;
		}
	}

	/// <summary>
	/// 33.48 for suits
	/// </summary>
	[UsedImplicitly]
	public class SuitFeeApplication : IFeeApplication
	{
		public bool IsMatch(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			return IsUnderSuit(taxRecordDto);
		}

		public int SortOrderNumber => 5;

		public void ApplyFee(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			taxRecordDto.FeeSource = FeeType.SuitFee;
			taxRecordDto.FeeRate = ratePerYear.SuitFeeRate;
		}

		private static bool IsUnderSuit(TaxRecordDto taxRecordDto)
		{
			return taxRecordDto.UnderSuit && (!taxRecordDto.JudgmentDate.HasValue || taxRecordDto.DelinquencyDate <= taxRecordDto.JudgmentDate.Value);
		}
	}

	public class NotDelinquentFeeApplication : IFeeApplication
	{
		public bool IsMatch(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			return IsNotDelinquent(taxRecordDto);
		}

		public int SortOrderNumber => 2;

		public void ApplyFee(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			taxRecordDto.FeeSource = FeeType.None;
			taxRecordDto.FeeRate = 0.00M;
		}

		private static bool IsNotDelinquent(TaxCalcInputs taxRecordDto)
		{
			var monthsDelinquent = taxRecordDto.CurrentDueDate.MonthsSince(taxRecordDto.DelinquencyDate);

			return monthsDelinquent == 0;
		}
	}

	[UsedImplicitly]
	public class ExcludedFeeApplication : IFeeApplication
	{
		public bool IsMatch(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			return taxRecordDto.IsPaidOrCanceled || FeeDoesNotApply(ratePerYear);
		}

		public int SortOrderNumber => 1;

		public void ApplyFee(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			taxRecordDto.FeeSource = FeeType.None;
			taxRecordDto.FeeRate = 0.00M;
		}

		private static bool FeeDoesNotApply(RateSchedule.RatePerYear ratePerYear)
		{
			return ratePerYear.ExcludeFees;
		}
	}

	public class DefaultFeeApplication : IFeeApplication
	{
		public bool IsMatch(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			return true;
		}

		public int SortOrderNumber => int.MaxValue;

		public void ApplyFee(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			taxRecordDto.FeeSource = FeeType.None;
			taxRecordDto.FeeRate = 0.00M;
		}
	}

	/// <summary>
	/// 33.48 for bankruptcies
	/// </summary>
	[UsedImplicitly]
	public class BankruptcyCollectionFeeApplication : IFeeApplication
	{
		public bool IsMatch(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			return IsBankruptcy(taxRecordDto) &&
			       DelinquencyDateIsNotAfterBankruptcyFiledDate(taxRecordDto) &&
			       !TaxHasAccruedOtherFees(taxRecordDto);
		}

		public int SortOrderNumber => 50; // needs to run after 33.07, 33.08, 33.11, 33.48 for suits

		public void ApplyFee(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
		{
			taxRecordDto.FeeSource = FeeType.BankruptcyCollectionFee;
			taxRecordDto.FeeRate = ratePerYear.BankruptcyCollectionFeeRate;
		}

		private static bool IsBankruptcy(TaxRecordDto taxRecordDto)
		{
			return taxRecordDto.UnderBankruptcy;
		}

		private static bool DelinquencyDateIsNotAfterBankruptcyFiledDate(TaxCalcInputs taxRecordDto)
		{
			return !taxRecordDto.BankruptcyFileDate.HasValue || taxRecordDto.DelinquencyDate <= taxRecordDto.BankruptcyFileDate.Value;
		}

		private static bool TaxHasAccruedOtherFees(TaxRecordDto taxRecordDto)
		{
			return taxRecordDto.FeeSource == FeeType.SuitFee || // 33.48 for suits
			       taxRecordDto.FeeSource == FeeType.CollectionFee ||  // 33.07, 33.08
			       taxRecordDto.FeeSource == FeeType.EarlyCollectionFee; // 33.11
		}
	}
}