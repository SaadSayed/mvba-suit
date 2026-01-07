using System;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore.Extensions;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Tests.Core.TaxCalculation
{
	[UsedImplicitly]
	public class TaxCalculatorTests
    {
		public class TaxCalculatorTestsBase : IntegrationTestBase
        {
			protected const string DefaultJurisdictionCode = "L246";
			protected const decimal DefaultNewInterestRate = 0.01M;
			protected const decimal DefaultNewPenaltyMaxRate = 0.12M;
			protected const decimal DefaultNewPenaltyMonthlyRate = 0.01M;
			protected const decimal DefaultNewPenaltyRateOffset = 0.05M;
			protected const decimal DefaultOldInterestRate = 0.005M;
			protected const decimal DefaultOldPenaltyMaxRate = 0.08M;
			protected const decimal DefaultOldPenaltyMonthlyRate = 0.005M;
			protected const decimal DefaultOldPenaltyRateOffset = 0.0M;
			protected const string DefaultSubjurisdictionCode = "000";
			protected const int DefaultTaxYear = 2009;
			protected TaxCalculator Calculator;
			protected TaxRecordDto DefaultTaxRecordDto;
			protected decimal Expected = -10.0M;
			protected RateSchedule.RatePerYear RateForYear;

            protected override void Before_Each_Test()
            {
                base.Before_Each_Test();
				Calculator = IoCUtility.GetInstance<TaxCalculator>();
			}

			protected void should_return_expected_interest_rate()
			{
				DefaultTaxRecordDto.InterestRate.ShouldBeEqualTo(Expected);
			}

			protected void should_return_expected_penalty_rate()
			{
				DefaultTaxRecordDto.PenaltyRate.ShouldBeEqualTo(Expected);
			}

			protected void that_is_not_delinquent()
			{
				DefaultTaxRecordDto.TaxYear = 2009;
				DefaultTaxRecordDto.DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(DefaultTaxRecordDto.TaxYear);
				DefaultTaxRecordDto.CurrentDueDate = new DateTime(2010, 1, 31);
			}

			protected void that_is_paid_or_canceled()
			{
				DefaultTaxRecordDto.PaidIndicator = PaidIndicatorType.Yes;
			}

			protected void that_is_still_due_after_July1stOfDelinquencyYear()
			{
				DefaultTaxRecordDto.CurrentDueDate = new DateTime(2010, 9, 8);
			}

			protected void that_is_still_due_in_month_after_DelinquencyDate()
			{
				DefaultTaxRecordDto.CurrentDueDate = DefaultTaxRecordDto.DelinquencyDate.AddMonths(1);
			}

			protected void that_is_still_due_in_month_of_DelinquencyDate()
			{
				DefaultTaxRecordDto.CurrentDueDate = DefaultTaxRecordDto.DelinquencyDate;
			}

			protected void that_is_still_due_July1stOfDelinquencyYear()
			{
				var taxYear = DefaultTaxRecordDto.DelinquencyDate.Year;
				DefaultTaxRecordDto.CurrentDueDate = new DateTime(taxYear + 1, 7, 1);
			}

			protected void that_went_delinquent_April1stAfterTaxYear()
			{
				const int taxYear = 2009;
				DefaultTaxRecordDto.TaxYear = taxYear;
// ReSharper disable once InconsistentNaming
				var april1stAfterTaxYear = new DateTime(taxYear + 1, 4, 1);
				DefaultTaxRecordDto.DelinquencyDate = april1stAfterTaxYear;
			}

			protected void that_went_delinquent_Feb1stAfterTaxYear()
			{
				DefaultTaxRecordDto.TaxYear = 2009;
				DefaultTaxRecordDto.DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(DefaultTaxRecordDto.TaxYear);
			}

			protected void that_went_delinquent_July1stOfDelinquencyYear()
			{
				const int taxYear = 2009;
				DefaultTaxRecordDto.TaxYear = taxYear;
// ReSharper disable once InconsistentNaming
				var July1stOfDelinquencyYear = new DateTime(taxYear + 1, 7, 1);
				DefaultTaxRecordDto.DelinquencyDate = July1stOfDelinquencyYear;
			}

			protected void when_asked_for_penalty()
			{
				TaxCalculator.SetPenaltyRate(DefaultTaxRecordDto, RateForYear);
			}

			protected void when_asked_for_simple_interest()
			{
				TaxCalculator.SetSimpleInterestRate(DefaultTaxRecordDto, RateForYear);
			}

			protected void with_a_new_default_yearRate()
			{
				RateForYear = new RateSchedule.RatePerYear
				{
					PenaltyMonthlyRate = DefaultNewPenaltyMonthlyRate,
					PenaltyMaxRate = DefaultNewPenaltyMaxRate,
					PenaltyRateOffset = DefaultNewPenaltyRateOffset,
					OldInterestMonthlyRate = DefaultOldInterestRate,
					NewInterestMonthlyRate = DefaultNewInterestRate
				};
			}

			protected void with_a_TaxRecordDto()
			{
				DefaultTaxRecordDto = new TaxRecordDto
				{
					JurisdictionCode = DefaultJurisdictionCode,
					SubjurisdictionCode = DefaultSubjurisdictionCode,
					TaxYear = DefaultTaxYear,
					TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero
				};
			}

			protected void with_an_old_default_yearRate()
			{
				RateForYear = new RateSchedule.RatePerYear
				{
					PenaltyMonthlyRate = DefaultOldPenaltyMonthlyRate,
					PenaltyMaxRate = DefaultOldPenaltyMaxRate,
					PenaltyRateOffset = DefaultOldPenaltyRateOffset,
					OldInterestMonthlyRate = DefaultOldInterestRate,
					NewInterestMonthlyRate = DefaultNewInterestRate
				};
			}
		}

		[TestFixture]
		public class When_asked_to_calculate_compound_interest_rate
		{
			[SetUp]
			public void BeforeEachTest()
			{
				_taxRecordDto = new TaxRecordDto
				{
					TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero
				};
				_ratePerYear = new RateSchedule.RatePerYear();
			}

			private decimal _expected;
			private RateSchedule.RatePerYear _ratePerYear;
			private TaxRecordDto _taxRecordDto;

			private void SetDelinquencyDate(int year, int month)
			{
				_taxRecordDto.DelinquencyDate = new DateTime(year, month, 1);
			}

			private void SetDueDate(int year, int month)
			{
				_taxRecordDto.CurrentDueDate = new DateTime(year, month, 1);
			}

			private void should_return_the_expected_value()
			{
				Math.Round(_taxRecordDto.InterestRate, 2).ShouldBeEqualTo(_expected);
			}

			private void when_asked_to_calculate_compound_interest_rate()
			{
				TaxCalculator.SetCompoundedInterestRate(_taxRecordDto, _ratePerYear);
			}

			private void with_a_tax_record_that_is_paid_or_canceled()
			{
				_taxRecordDto.CancelIndicator = CancelIndicatorType.Insolvent;
			}

			private void with_compound_interest_rate_0_1()
			{
				_ratePerYear.NewInterestMonthlyRate = 0.1m;
			}

			private void with_delinquency_date_1994_01()
			{
				SetDelinquencyDate(1994, 1);
			}

			private void with_due_date_2011_01()
			{
				SetDueDate(2011, 1);
			}

			[Test][Retry(2)]
			public void Given_tax_delinquency_date_1993_01_due_2011_01()
			{
				_expected = 4.09m;
				Test.Verify(
					with_delinquency_date_1994_01,
					with_due_date_2011_01,
					with_compound_interest_rate_0_1,
					when_asked_to_calculate_compound_interest_rate,
					should_return_the_expected_value
				);
			}

			[Test][Retry(2)]
			public void Given_tax_record_that_is_paid_or_canceled_should_calculate_interest_rate_0_percent()
			{
				_expected = 0.00m;
				Test.Verify(
					with_a_tax_record_that_is_paid_or_canceled,
					when_asked_to_calculate_compound_interest_rate,
					should_return_the_expected_value
				);
			}
		}

		[TestFixture]
		public class When_asked_to_calculate_interest_for_tax_records_prior_to_1981 : TaxCalculatorTestsBase
		{
			private void that_is_still_due_Dec1st1981()
			{
				DefaultTaxRecordDto.CurrentDueDate = new DateTime(1981, 12, 1);
			}

			private void that_is_still_due_Jan1st1982()
			{
				DefaultTaxRecordDto.CurrentDueDate = new DateTime(1982, 1, 1);
			}

			private void that_is_still_due_Jan1st2011()
			{
				DefaultTaxRecordDto.CurrentDueDate = new DateTime(2011, 1, 1);
			}

			private void that_went_delinquent_Feb1st1981()
			{
				DefaultTaxRecordDto.TaxYear = 1980;
				DefaultTaxRecordDto.DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(DefaultTaxRecordDto.TaxYear);
			}

			[Test][Retry(2)]
			public void Given_1980_tax_record_still_due_Dec1st1981_should_calculate_interest_at_0_55_percent()
			{
				Expected = DefaultOldInterestRate * 11;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1st1981,
					that_is_still_due_Dec1st1981,
					with_an_old_default_yearRate,
					when_asked_for_simple_interest,
					should_return_expected_interest_rate
				);
			}

			[Test][Retry(2)]
			public void Given_1980_tax_record_still_due_Jan1st1982_should_calculate_interest_at_0_65_percent()
			{
				Expected = DefaultOldInterestRate * 11 + DefaultNewInterestRate;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1st1981,
					that_is_still_due_Jan1st1982,
					with_an_old_default_yearRate,
					when_asked_for_simple_interest,
					should_return_expected_interest_rate
				);
			}

			[Test][Retry(2)]
			public void Given_1980_tax_record_still_due_Jan1st2011_should_calculate_interest_at_3_545_percent()
			{
// ReSharper disable InconsistentNaming
				var jan1st2011 = new DateTime(2011, 1, 1);
				var jan1st1982 = new DateTime(1982, 1, 1);
// ReSharper restore InconsistentNaming

				Expected = DefaultOldInterestRate * 11 + DefaultNewInterestRate * jan1st2011.MonthsSince(jan1st1982);

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1st1981,
					that_is_still_due_Jan1st2011,
					with_an_old_default_yearRate,
					when_asked_for_simple_interest,
					should_return_expected_interest_rate
				);
			}

			[Test][Retry(2)]
			public void Given_1980_tax_record_still_due_month_after_default_DelinquencyDate_should_calculate_interest_at_0_10_percent()
			{
				Expected = DefaultOldInterestRate * 2;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1st1981,
					that_is_still_due_in_month_after_DelinquencyDate,
					with_an_old_default_yearRate,
					when_asked_for_simple_interest,
					should_return_expected_interest_rate
				);
			}

			[Test][Retry(2)]
			public void Given_1980_tax_record_still_due_month_of_default_DelinquencyDate_should_calculate_interest_at_0_05_percent()
			{
				Expected = DefaultOldInterestRate;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1st1981,
					that_is_still_due_in_month_of_DelinquencyDate,
					with_an_old_default_yearRate,
					when_asked_for_simple_interest,
					should_return_expected_interest_rate
				);
			}
		}

		[TestFixture]
		public class When_asked_to_calculate_penalty_rate : TaxCalculatorTestsBase
		{
			[Test][Retry(2)]
			public void Given_tax_record_not_delinquent_should_calculate_penalty_rate_0_percent()
			{
				Expected = 0.00M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_is_not_delinquent,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_record_still_delinquent_2_months_that_is_before_July1stOfDelinquencyYear_should_calculate_penalty_rate_at_PenaltyMonthlyRate_times_2_plus_PenaltyOffsetRate()
			{
				Expected = DefaultNewPenaltyMonthlyRate * 2 + DefaultNewPenaltyRateOffset;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1stAfterTaxYear,
					that_is_still_due_in_month_after_DelinquencyDate,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_record_still_delinquent_July1stOfDelinquencyYear_should_calculate_penalty_rate_at_PenaltyMaxRate()
			{
				Expected = DefaultNewPenaltyMaxRate;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1stAfterTaxYear,
					that_is_still_due_after_July1stOfDelinquencyYear,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_record_still_due_within_1_month_of_DelinquencyDate_that_is_before_July1stOfDelinquencyYear_should_calculate_penalty_rate_at_PenaltyMonthlyRate_plus_PenaltyRateOffset()
			{
				Expected = DefaultNewPenaltyMonthlyRate + DefaultNewPenaltyRateOffset;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1stAfterTaxYear,
					that_is_still_due_in_month_of_DelinquencyDate,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_record_that_is_paid_or_canceled_should_calculate_penalty_rate_0_percent()
			{
				Expected = 0.00M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_is_paid_or_canceled,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}
		}

		[TestFixture]
		public class When_asked_to_calculate_penalty_rate_for_tax_record_delinquent_between_Feb1stAfterTaxYear_and_July1stOfDelinquencyYear : TaxCalculatorTestsBase
		{
			[Test][Retry(2)]
			public void Given_tax_record_still_due_after_July1stOfDelinquencyYear_should_calculate_penalty_rate_12_percent()
			{
				Expected = 0.12M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_April1stAfterTaxYear,
					that_is_still_due_after_July1stOfDelinquencyYear,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_record_still_due_in_month_after_DelinquencyDate_should_calculate_penalty_rate_7_percent()
			{
				Expected = 0.07M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_April1stAfterTaxYear,
					that_is_still_due_in_month_after_DelinquencyDate,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_record_still_due_July1stOfDelinquencyYear_should_calculate_penalty_rate_12_percent()
			{
				Expected = 0.12M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_April1stAfterTaxYear,
					that_is_still_due_after_July1stOfDelinquencyYear,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_record_still_due_within_1_month_of_DelinquencyDate_should_calculate_penalty_rate_6_percent()
			{
				Expected = 0.06M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_April1stAfterTaxYear,
					that_is_still_due_in_month_of_DelinquencyDate,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_that_is_not_delinquent_should_calculate_penalty_rate_0_percent()
			{
				Expected = 0.00M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_is_not_delinquent,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}
		}

		[TestFixture]
		public class When_asked_to_calculate_penalty_rate_for_tax_record_delinquent_on_Feb_1st : TaxCalculatorTestsBase
		{
			[Test][Retry(2)]
			public void Given_tax_record_still_due_in_current_month_should_calculate_penalty_rate_6_percent()
			{
				Expected = 0.06M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1stAfterTaxYear,
					that_is_still_due_in_month_of_DelinquencyDate,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_record_still_due_in_month_after_DelinquencyDate_should_calculate_penalty_rate_7_percent()
			{
				Expected = 0.07M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1stAfterTaxYear,
					that_is_still_due_in_month_after_DelinquencyDate,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_record_still_due_July1stOfDelinquencyYear_should_calculate_penalty_rate_12_percent()
			{
				Expected = 0.12M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1stAfterTaxYear,
					that_is_still_due_after_July1stOfDelinquencyYear,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_still_due_after_July1stOfDelinquencyYear_should_calculate_penalty_rate_12_percent()
			{
				Expected = 0.12M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1stAfterTaxYear,
					that_is_still_due_after_July1stOfDelinquencyYear,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_that_is_not_delinquent_should_calculate_penalty_rate_0_percent()
			{
				Expected = 0.00M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_is_not_delinquent,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}
		}

		[TestFixture]
		public class When_asked_to_calculate_penalty_rate_for_tax_record_delinquent_on_July_1st : TaxCalculatorTestsBase
		{
			[Test][Retry(2)]
			public void Given_tax_delinquent_in_current_month_should_calculate_penalty_rate_12_percent()
			{
				Expected = 0.12M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_July1stOfDelinquencyYear,
					that_is_still_due_in_month_of_DelinquencyDate,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_delinquent_in_july_should_calculate_penalty_rate_12_percent()
			{
				Expected = 0.12M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_July1stOfDelinquencyYear,
					that_is_still_due_July1stOfDelinquencyYear,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_delinquent_two_months_should_calculate_penalty_rate_12_percent()
			{
				Expected = 0.12M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_July1stOfDelinquencyYear,
					that_is_still_due_in_month_after_DelinquencyDate,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_still_due_after_July1stOfDelinquencyYear_should_calculate_penalty_rate_12_percent()
			{
				Expected = 0.12M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_July1stOfDelinquencyYear,
					that_is_still_due_after_July1stOfDelinquencyYear,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_that_is_not_delinquent_should_calculate_penalty_rate_0_percent()
			{
				Expected = 0.00M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_is_not_delinquent,
					with_a_new_default_yearRate,
					when_asked_for_penalty,
					should_return_expected_penalty_rate
				);
			}
		}

		[TestFixture]
		public class When_asked_to_calculate_simple_interest_rate : TaxCalculatorTestsBase
		{
			[Test][Retry(2)]
			public void Given_tax_delinquent_in_month_after_DelinquencyDate_should_calculate_interest_rate_at_2_percent()
			{
				Expected = 0.02M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1stAfterTaxYear,
					that_is_still_due_in_month_after_DelinquencyDate,
					with_a_new_default_yearRate,
					when_asked_for_simple_interest,
					should_return_expected_interest_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_record_that_is_paid_or_canceled_should_calculate_interest_rate_0_percent()
			{
				Expected = 0.00M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_is_paid_or_canceled,
					when_asked_for_simple_interest,
					should_return_expected_interest_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_still_due_within_1_month_of_DelinquencyDate_should_calculate_interest_rate_at_1_percent()
			{
				Expected = 0.01M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_went_delinquent_Feb1stAfterTaxYear,
					that_is_still_due_in_month_of_DelinquencyDate,
					with_a_new_default_yearRate,
					when_asked_for_simple_interest,
					should_return_expected_interest_rate
				);
			}

			[Test][Retry(2)]
			public void Given_tax_that_is_not_delinquent_should_calculate_interest_rate_at_0_percent()
			{
				Expected = 0.00M;

				Test.Verify(
					with_a_TaxRecordDto,
					that_is_not_delinquent,
					with_a_new_default_yearRate,
					when_asked_for_simple_interest,
					should_return_expected_interest_rate
				);
			}
		}

		[TestFixture]
		[Explicit]
		public class When_asked_to_generate_penalty_and_interest_table : TaxCalculatorTestsBase
		{
			[Test][Retry(2)]
			public void Given_a_default_rate_schedule_should_calculate_penalty_and_interest_table()
			{
				Console.WriteLine("TaxYear\tDelinquencyDate\tDueDate\tMonth\tPen\tInt\tP&I");
				for (var taxYear = SuitSystem.Core.Constants.Years.MinDateYear; taxYear < SuitSystem.Core.Constants.Years.MaxDateYear; taxYear++)
				{
					for (var currentDueMonth = 1; currentDueMonth <= 12; currentDueMonth++)
					{
						var taxRecordDto = new TaxRecordDto
						{
							CurrentDueDate = new DateTime(2011, currentDueMonth, 1),
							DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear),
							JurisdictionCode = "L246",
							SubjurisdictionCode = "000",
							TaxYear = taxYear,
							TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero
						};

						TaxCalculator.SetSimpleInterestRate(taxRecordDto, RateForYear);
						TaxCalculator.SetPenaltyRate(taxRecordDto, RateForYear);
						var output = $"{taxRecordDto.TaxYear}\t{taxRecordDto.DelinquencyDate:d}\t{taxRecordDto.CurrentDueDate:d}\t{taxRecordDto.CurrentDueDate.Month}\t{taxRecordDto.PenaltyRate}\t{taxRecordDto.InterestRate}\t{taxRecordDto.PenaltyRate + taxRecordDto.InterestRate}";
						Console.WriteLine(output);
					}
				}
			}
		}
	}
}