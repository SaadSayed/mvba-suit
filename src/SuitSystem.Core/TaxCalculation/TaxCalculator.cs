using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.TaxCalculation
{
	public interface ITaxCalculator
	{
		TaxRecordDto Calculate(TaxRecordDto taxRecordDto, RateSchedule rateSchedule);
	}

    [UsedImplicitly]
    public class TaxCalculator : ITaxCalculator
    {
        private readonly IFeeApplication[] _applicableFeesOrderedBySortOrderNumber;

        [System.Diagnostics.DebuggerStepThrough]
        public TaxCalculator(
            IEnumerable<IFeeApplication> applicableFees)
        {
            _applicableFeesOrderedBySortOrderNumber = applicableFees.OrderBy(x => x.SortOrderNumber).ToArray();
        }

        public TaxRecordDto Calculate(TaxRecordDto taxRecordDto, RateSchedule rateSchedule)
        {
            var ratePerYear = rateSchedule.RatesPerYear[taxRecordDto.TaxYear];
            SetPenaltyRate(taxRecordDto, ratePerYear);
            SetInterestRate(taxRecordDto, ratePerYear);
            SetFeeRate(taxRecordDto, ratePerYear);

            taxRecordDto.PenaltyDue = CalculatePenaltyDue(taxRecordDto);
            taxRecordDto.InterestDue = CalculateInterestDue(taxRecordDto, taxRecordDto.PenaltyDue);
            taxRecordDto.FeeDue = CalculateFeeDue(taxRecordDto, taxRecordDto.PenaltyDue, taxRecordDto.InterestDue);
            return taxRecordDto;
        }

        public static void SetCompoundedInterestRate(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
        {
            if (taxRecordDto.IsPaidOrCanceled)
            {
                taxRecordDto.InterestRate = 0.00M;
                return;
            }

            var rate = ratePerYear.NewInterestMonthlyRate;
            double monthsDelinquent = taxRecordDto.CurrentDueDate.MonthsSince(taxRecordDto.DelinquencyDate);
            var baseRate = 1 + rate;
            var interestRate = Convert.ToDecimal(Math.Pow((double)baseRate, monthsDelinquent / 12d)) - 1;
            taxRecordDto.InterestRate = interestRate;
        }

        private void SetFeeRate(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
        {
            var fee = _applicableFeesOrderedBySortOrderNumber
                .First(x => x.IsMatch(taxRecordDto, ratePerYear));
            fee.ApplyFee(taxRecordDto, ratePerYear);
        }

        private static void SetInterestRate(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
        {
            ratePerYear.InterestCalcType.Calculate(taxRecordDto, ratePerYear);
        }

        public static void SetPenaltyRate(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
        {
            if (taxRecordDto.IsPaidOrCanceled)
            {
                taxRecordDto.PenaltyRate = 0.00M;
                return;
            }

            var monthsDelinquent = taxRecordDto.CurrentDueDate.MonthsSince(taxRecordDto.DelinquencyDate);

            if (monthsDelinquent == 0)
            {
                taxRecordDto.PenaltyRate = 0.00M;
                return;
            }

            // ReSharper disable InconsistentNaming
            var july1stOfDelinquencyYear = new DateTime(taxRecordDto.DelinquencyDate.Year, 7, 1);
            //var july1stAfterTaxYear = new DateTime(taxRecordDto.TaxYear + 1, 7, 1);
            // ReSharper restore InconsistentNaming
            if (taxRecordDto.CurrentDueDate >= july1stOfDelinquencyYear)
            {
                taxRecordDto.PenaltyRate = ratePerYear.PenaltyMaxRate;
                return;
            }
            var penaltyOffset = ratePerYear.PenaltyRateOffset;
            var penaltyMonthlyRate = ratePerYear.PenaltyMonthlyRate;
            taxRecordDto.PenaltyRate = penaltyMonthlyRate * monthsDelinquent + penaltyOffset;
        }

        public static void SetSimpleInterestRate(TaxRecordDto taxRecordDto, RateSchedule.RatePerYear ratePerYear)
        {
            if (taxRecordDto.IsPaidOrCanceled)
            {
                taxRecordDto.InterestRate = 0.00M;
                return;
            }

            var delinquencyDate = taxRecordDto.DelinquencyDate;
            // ReSharper disable InconsistentNaming
            var dec31st1981 = new DateTime(1981, 12, 31);
            var jan1st1982 = new DateTime(1982, 1, 1);
            // ReSharper restore InconsistentNaming
            var currentDueDate = taxRecordDto.CurrentDueDate;

            int oldMonthsDelinquent;
            if (dec31st1981 > delinquencyDate)
            {
                oldMonthsDelinquent = currentDueDate <= dec31st1981 ? currentDueDate.MonthsSince(delinquencyDate) : dec31st1981.MonthsSince(delinquencyDate);
            }
            else
            {
                oldMonthsDelinquent = 0;
            }

            var newMonthsDelinquent = oldMonthsDelinquent > 0 ? currentDueDate.MonthsSince(jan1st1982) : currentDueDate.MonthsSince(delinquencyDate);

            var oldInterestMonthlyRate = ratePerYear.OldInterestMonthlyRate;
            var newInterestMonthlyRate = ratePerYear.NewInterestMonthlyRate;

            taxRecordDto.InterestRate = oldInterestMonthlyRate * oldMonthsDelinquent + newInterestMonthlyRate * newMonthsDelinquent;
        }

        private static decimal CalculateAmountOwed(BaseTaxType baseTaxType, decimal baseTax, decimal maintenanceOperationsTax, decimal interestSinkingTax, MidpointRounding roundingType, decimal rate)
        {
            return baseTaxType.CalculateAmountOwed(rate, baseTax, maintenanceOperationsTax, interestSinkingTax, roundingType);
        }

        private static decimal RateTimesDollarValueThenRound(decimal rate, decimal dollarValue, MidpointRounding roundingType)
        {
            return Math.Round(rate * dollarValue, 2, roundingType);
        }

        private static decimal CalculateFeeDue(TaxCalcInputs taxCalcInputs, decimal penaltyDue, decimal interestDue)
        {
            var midpointRounding = taxCalcInputs.TaxCalcRoundingType.RoundingType;
            if (taxCalcInputs.BaseTaxType == BaseTaxType.Mois && taxCalcInputs.TaxCalcRoundMoisFeesSeparately)
            {
                var maintenanceOperationsTax = taxCalcInputs.MaintenanceOperationsTax;
                var interestDueToMo = RateTimesDollarValueThenRound(taxCalcInputs.InterestRate, maintenanceOperationsTax, midpointRounding);
                var penaltyDueToMo = RateTimesDollarValueThenRound(taxCalcInputs.PenaltyRate, maintenanceOperationsTax, midpointRounding);
                var maintenanceFee = RateTimesDollarValueThenRound(taxCalcInputs.FeeRate, maintenanceOperationsTax + interestDueToMo + penaltyDueToMo, midpointRounding);

                var interestSinkingTax = taxCalcInputs.InterestSinkingTax;
                var interestDueToIs = RateTimesDollarValueThenRound(taxCalcInputs.InterestRate, interestSinkingTax, midpointRounding);
                var penaltyDueToIs = RateTimesDollarValueThenRound(taxCalcInputs.PenaltyRate, interestSinkingTax, midpointRounding);
                var interestSinkingFee = RateTimesDollarValueThenRound(taxCalcInputs.FeeRate, interestSinkingTax + interestDueToIs + penaltyDueToIs, midpointRounding);

                return maintenanceFee + interestSinkingFee;
            }
            var dollarValue = taxCalcInputs.BaseTax
                              + interestDue
                              + penaltyDue;
            return RateTimesDollarValueThenRound(taxCalcInputs.FeeRate, dollarValue, midpointRounding);
        }

        private static decimal CalculateInterestDue(TaxCalcInputs taxCalcInputs, decimal penaltyDue)
        {
            if (taxCalcInputs.TaxCalcCombinePenaltyAndInterest)
            {
                var penalty = penaltyDue;
                var penaltyAndInterest = CalculateAmountOwed(taxCalcInputs.BaseTaxType, taxCalcInputs.BaseTax, taxCalcInputs.MaintenanceOperationsTax, taxCalcInputs.InterestSinkingTax, taxCalcInputs.TaxCalcRoundingType.RoundingType, taxCalcInputs.PenaltyRate + taxCalcInputs.InterestRate);
                return penaltyAndInterest - penalty;
            }
            return CalculateAmountOwed(taxCalcInputs.BaseTaxType, taxCalcInputs.BaseTax, taxCalcInputs.MaintenanceOperationsTax, taxCalcInputs.InterestSinkingTax, taxCalcInputs.TaxCalcRoundingType.RoundingType, taxCalcInputs.InterestRate);
        }

        private static decimal CalculatePenaltyDue(TaxCalcInputs taxCalcInputs)
        {
            return CalculateAmountOwed(taxCalcInputs.BaseTaxType, taxCalcInputs.BaseTax, taxCalcInputs.MaintenanceOperationsTax, taxCalcInputs.InterestSinkingTax, taxCalcInputs.TaxCalcRoundingType.RoundingType, taxCalcInputs.PenaltyRate);
        }

    }
}