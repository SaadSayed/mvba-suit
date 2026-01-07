using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Tests.Core.TaxCalculation
{
	[UsedImplicitly]
	public class FeeApplicationTests
	{
		public class FeeApplicationTestsBase
		{
			protected const string DefaultJurisdictionCode = "L246";
			protected const string DefaultSubjurisdictionCode = "000";
			protected const int DefaultTaxYear = 2009;
			protected const decimal Fee3311Rate = .15M;
			protected decimal ExpectedFeeRate = -10.00M;
			protected FeeType ExpectedFeeSource;
			protected RateSchedule.RatePerYear RateForYear;
			protected TaxRecordDto TaxRecordDto;

			protected void any_TaxRecordDto()
			{
				TaxRecordDto = new TaxRecordDto
				{
					TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero
				};
			}

			protected void should_return_expected_fee_rate()
			{
				TaxRecordDto.FeeRate.ShouldBeEqualTo(ExpectedFeeRate);
			}

			protected void should_return_expected_fee_type()
			{
				TaxRecordDto.FeeSource.Key.ShouldBeEqualTo(ExpectedFeeSource.Key);
			}

			private void that_has_CollectFeeApplicable_set_to_true()
			{
				RateForYear.CollectionFeeRateApplicable = true;
			}

			private void that_has_CollectionFeeRate_set_to_expected_rate()
			{
				RateForYear.CollectionFeeRate = ExpectedFeeRate;
			}

			private void that_has_ExcludeFees_set_to_true(bool excludeFees)
			{
				RateForYear.ExcludeFees = excludeFees;
			}

			private void that_has_SuitFeeRate_set_to_expected_rate()
			{
				RateForYear.SuitFeeRate = ExpectedFeeRate;
			}

			protected void July1stOfDelinquencyYear()
			{
				TaxRecordDto.CurrentDueDate = new DateTime(2010, 7, 1);
			}

			protected void that_is_still_due_before_July1stAfterTaxYear()
			{
				TaxRecordDto.CurrentDueDate = TaxRecordDto.DelinquencyDate;
			}

			private void with_a_RatesPerYear()
			{
				RateForYear = new RateSchedule.RatePerYear();
			}

			protected void with_a_TaxRecord_for__DefaultTaxRecordDtoKey()
			{
				TaxRecordDto = new TaxRecordDto
					{
						JurisdictionCode = DefaultJurisdictionCode,
						SubjurisdictionCode = DefaultSubjurisdictionCode,
						TaxYear = DefaultTaxYear,
						TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero
					};
			}

			protected void with_a_ratePerYear(bool excludeFees)
			{
				with_a_RatesPerYear();
				that_has_CollectFeeApplicable_set_to_true();
				that_has_CollectionFeeRate_set_to_expected_rate();
				that_has_SuitFeeRate_set_to_expected_rate();
				that_has_ExcludeFees_set_to_true(excludeFees);
			}

			protected void with_a_ratePerYear()
			{
				with_a_ratePerYear(false);
			}

		}

		[TestFixture]
		public class When_asked_to_apply_collection_fees : FeeApplicationTestsBase
		{
			private IFeeApplication _collectionFee;

			[SetUp]
			public void BeforeEachTest()
			{
				var mocker = new RhinoAutoMocker<CollectionFeeApplication>();
				_collectionFee = mocker.ClassUnderTest;
				with_a_TaxRecord_for__DefaultTaxRecordDtoKey();
			}

			[Test][Retry(2)]
			public void Given__CollectionFeeApplication__should_set_fee_type_to__CollectionFee()
			{
				ExpectedFeeSource = FeeType.CollectionFee;
				ExpectedFeeRate = 0.20M;
				Test.Verify(
					with_a_ratePerYear,
					when_applying_collection_fee,
					should_return_expected_fee_type,
					should_return_expected_fee_rate
					);
			}

			private void when_applying_collection_fee()
			{
				_collectionFee.ApplyFee(TaxRecordDto, RateForYear);
			}
		}

		[TestFixture]
		public class When_asked_to_apply_default_fee : FeeApplicationTestsBase
		{
			[Test][Retry(2)]
			public void Given_DefaultFee_should_set_fee_type_to_none()
			{
				ExpectedFeeSource = FeeType.None;
				ExpectedFeeRate = 0.00M;
				Test.Verify(
					any_TaxRecordDto,
					when_applying_default_fee,
					should_return_expected_fee_type,
					should_return_expected_fee_rate
					);
			}

			[Test][Retry(2)]
			public void Given_tax_DefaultFee_should_match()
			{
				Test.Verify(
					any_TaxRecordDto,
					should_match_DefaultFee
					);
			}

			private void should_match_DefaultFee()
			{
				new DefaultFeeApplication().IsMatch(TaxRecordDto, RateForYear).ShouldBeTrue();
			}

			private void when_applying_default_fee()
			{
				new DefaultFeeApplication().ApplyFee(TaxRecordDto, RateForYear);
			}
		}

		[TestFixture]
		public class When_asked_to_apply_early_collection_fees : FeeApplicationTestsBase
		{
			private EarlyCollectionFeeApplication _earlyCollectionFee;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_earlyCollectionFee = new EarlyCollectionFeeApplication();
				with_a_TaxRecord_for__DefaultTaxRecordDtoKey();
			}

			[Test][Retry(2)]
			public void Given__EarlyCollectionFeeApplication__should_set_fee_type_to__EarlyCollectionFee()
			{
				ExpectedFeeSource = FeeType.EarlyCollectionFee;
				ExpectedFeeRate = Fee3311Rate;
				Test.Verify(
					with_a_ratePerYear,
					with_3311_fee_enabled_for_subjurisdiction,
					with_3311_fee_of_point_15_on_subjurisdiction,
					when_applying__EarlyCollectionFee,
					should_return_expected_fee_type,
					should_return_expected_fee_rate
					);
			}

			private void with_3311_fee_of_point_15_on_subjurisdiction()
			{
				RateForYear.Fee3311Rate = Fee3311Rate;
			}

			[Test][Retry(2)]
			public void Given_tax_delinquent_more_than_two_months_and_PropertyType_Personal_and_3311_fee_enabled_for_the_Subjurisdiction__EarlyCollectionFee__should_match()
			{
				Test.Verify(
					with_3311_fee_enabled_for_subjurisdiction,
					with_3311_fee_of_point_15_on_subjurisdiction,
					with_TaxRecordDto_that_is_delinquent_more_than_two_months,
					with_property_type_Personal,
					when_asked_if_matches,
					result_should_be_true
					);
			}

			[Test][Retry(2)]
			public void Given_tax_delinquent_more_than_two_months_and_PropertyType_Personal_and_3311_fee_not_enabled_for_the_Subjurisdiction__EarlyCollectionFee__should_not_match()
			{
				Test.Verify(
					with_3311_fee_not_enabled_for_subjurisdiction,
					with_3311_fee_of_point_15_on_subjurisdiction,
					with_TaxRecordDto_that_is_delinquent_more_than_two_months,
					with_property_type_Personal,
					when_asked_if_matches,
					result_should_be_false
					);
			}

			[Test][Retry(2)]
			public void Given_tax_delinquent_more_than_two_months_and_PropertyType_not_Personal___EarlyCollectionFee_should_not_match()
			{
				Test.Verify(
					with_TaxRecordDto_that_is_delinquent_more_than_two_months,
					with_3311_fee_enabled_for_subjurisdiction,
					with_3311_fee_of_point_15_on_subjurisdiction,
					with_property_type_not_Personal,
					when_asked_if_matches,
					result_should_be_false
					);
			}

			[Test][Retry(2)]
			public void Given_tax_delinquent_two_months_or_less__EarlyCollectionFee_should_not_match()
			{
				Test.Verify(
					with_TaxRecordDto_that_is_delinquent_less_than_two_months,
					with_3311_fee_enabled_for_subjurisdiction,
					with_3311_fee_of_point_15_on_subjurisdiction,
					when_asked_if_matches,
					result_should_be_false
					);
			}

			private void result_should_be_false()
			{
				_result.ShouldBeFalse();
			}

			private void result_should_be_true()
			{
				_result.ShouldBeTrue();
			}

			private void when_applying__EarlyCollectionFee()
			{
				_earlyCollectionFee.ApplyFee(TaxRecordDto, RateForYear);
			}

			private void when_asked_if_matches()
			{
				_result = _earlyCollectionFee.IsMatch(TaxRecordDto, RateForYear);
			}

			private void with_TaxRecordDto_that_is_delinquent_less_than_two_months()
			{
				TaxRecordDto.CurrentDueDate = TaxRecordDto.DelinquencyDate.AddMonths(1);
			}

			private void with_TaxRecordDto_that_is_delinquent_more_than_two_months()
			{
				TaxRecordDto.CurrentDueDate = TaxRecordDto.DelinquencyDate.AddMonths(2);
			}

			private void with_3311_fee_enabled_for_subjurisdiction()
			{
				RateForYear.Fee3311Enabled = true;
			}

			private void with_3311_fee_not_enabled_for_subjurisdiction()
			{
				RateForYear.Fee3311Enabled = false;
			}

			private void with_property_type_not_Personal()
			{
				TaxRecordDto.PropertyType = PropertyAccountType.Oil;
			}

			private void with_property_type_Personal()
			{
				TaxRecordDto.PropertyType = PropertyAccountType.Personal;
			}
		}

		[TestFixture]
		public class When_asked_to_apply_bankruptcy_collection_fees : FeeApplicationTestsBase
		{
			private BankruptcyCollectionFeeApplication _bankruptcyCollectionFee;

			[SetUp]
			public void BeforeEachTest()
			{
				_bankruptcyCollectionFee = new BankruptcyCollectionFeeApplication();
				with_a_TaxRecord_for__DefaultTaxRecordDtoKey();
				TaxRecordDto.UnderBankruptcy = true;
				RateForYear = new RateSchedule.RatePerYear
				{
					BankruptcyCollectionFeeRate = .16m
				};
			}

			[Test][Retry(2)]
			public void Given_a_non_bankruptcy__should_not_match()
			{
				TaxRecordDto.UnderBankruptcy = false;

				Test.Verify(
					when_applying_fees,
					should_not_match
				);
			}

			[Test][Retry(2)]
			public void Given_a_bankruptcy_but_bankruptcy_file_date_is_before_delinquency_date__should_not_match()
			{
				TaxRecordDto.BankruptcyFileDate = new DateTime(2019, 1, 1);
				TaxRecordDto.DelinquencyDate = new DateTime(2020, 1, 1);

				Test.Verify(
					when_applying_fees,
					should_not_match
				);
			}

			[Test][Retry(2)]
			public void Given_a_bankruptcy_but_bankruptcy_file_date_is_null_but_33_07_fees_apply__should_not_match()
			{
				TaxRecordDto.BankruptcyFileDate = null;
				TaxRecordDto.FeeSource = FeeType.CollectionFee;

				Test.Verify(
					when_applying_fees,
					should_not_match
				);
			}

			[Test][Retry(2)]
			public void Given_a_bankruptcy_and_bankruptcy_file_date_is_not_before_delinquency_date_but_33_07_fees_apply__should_not_match()
			{
				TaxRecordDto.BankruptcyFileDate = new DateTime(2020, 1, 1);
				TaxRecordDto.DelinquencyDate = new DateTime(2020, 1, 1);
				TaxRecordDto.FeeSource = FeeType.CollectionFee;

				Test.Verify(
					when_applying_fees,
					should_not_match
				);
			}

			[Test][Retry(2)]
			public void Given_a_bankruptcy_and_bankruptcy_file_date_is_null_but_33_11_fees_apply__should_not_match()
			{
				TaxRecordDto.BankruptcyFileDate = null;
				TaxRecordDto.DelinquencyDate = new DateTime(2020, 1, 1);
				TaxRecordDto.FeeSource = FeeType.EarlyCollectionFee;

				Test.Verify(
					when_applying_fees,
					should_not_match
				);
			}

			[Test][Retry(2)]
			public void Given_a_bankruptcy_and_bankruptcy_file_date_is_not_before_delinquency_date_but_33_11_fees_apply__should_not_match()
			{
				TaxRecordDto.BankruptcyFileDate = new DateTime(2020, 1, 1);
				TaxRecordDto.DelinquencyDate = new DateTime(2020, 1, 1);
				TaxRecordDto.FeeSource = FeeType.EarlyCollectionFee;

				Test.Verify(
					when_applying_fees,
					should_not_match
				);
			}

			[Test][Retry(2)]
			public void Given_a_bankruptcy_and_bankruptcy_file_date_is_null_but_suit_33_48_fees_apply__should_not_match()
			{
				TaxRecordDto.BankruptcyFileDate = null;
				TaxRecordDto.DelinquencyDate = new DateTime(2020, 1, 1);
				TaxRecordDto.FeeSource = FeeType.SuitFee;

				Test.Verify(
					when_applying_fees,
					should_not_match
				);
			}

			[Test][Retry(2)]
			public void Given_a_bankruptcy_and_bankruptcy_file_date_is_not_before_delinquency_date_but_suit_33_48_fees_apply__should_not_match()
			{
				TaxRecordDto.BankruptcyFileDate = new DateTime(2020, 1, 1);
				TaxRecordDto.DelinquencyDate = new DateTime(2020, 1, 1);
				TaxRecordDto.FeeSource = FeeType.SuitFee;

				Test.Verify(
					when_applying_fees,
					should_not_match
				);
			}

			[Test][Retry(2)]
			public void Given_a_bankruptcy_and_bankruptcy_file_date_is_null_and_other_fees_do_not_apply__should_match()
			{
				TaxRecordDto.BankruptcyFileDate = null;
				TaxRecordDto.DelinquencyDate = new DateTime(2020, 1, 1);

				ExpectedFeeSource = FeeType.BankruptcyCollectionFee;
				ExpectedFeeRate = RateForYear.BankruptcyCollectionFeeRate;
				Test.Verify(
					when_applying_fees,
					should_match,
					should_return_expected_fee_type,
					should_return_expected_fee_rate
				);
			}

			[Test][Retry(2)]
			public void Given_a_bankruptcy_and_bankruptcy_file_date_is_not_before_delinquency_date_and_other_fees_do_not_apply__should_match()
			{
				TaxRecordDto.BankruptcyFileDate = new DateTime(2020, 1, 1);
				TaxRecordDto.DelinquencyDate = new DateTime(2020, 1, 1);

				ExpectedFeeSource = FeeType.BankruptcyCollectionFee;
				ExpectedFeeRate = RateForYear.BankruptcyCollectionFeeRate;
				Test.Verify(
					when_applying_fees,
					should_match,
					should_return_expected_fee_type,
					should_return_expected_fee_rate
				);
			}

			private void should_match()
			{
				_bankruptcyCollectionFee.IsMatch(TaxRecordDto, RateForYear).ShouldBeTrue();
			}

			private void should_not_match()
			{
				_bankruptcyCollectionFee.IsMatch(TaxRecordDto, RateForYear).ShouldBeFalse();
			}

			private void when_applying_fees()
			{
				if (_bankruptcyCollectionFee.IsMatch(TaxRecordDto, RateForYear))
				{
					_bankruptcyCollectionFee.ApplyFee(TaxRecordDto, RateForYear);
				}
			}
		}

		[TestFixture]
		public class When_asked_to_apply_excluded_fees : FeeApplicationTestsBase
		{
			private ExcludedFeeApplication _excludedFee;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				var mocker = new RhinoAutoMocker<ExcludedFeeApplication>();
				_excludedFee = mocker.ClassUnderTest;
				with_a_TaxRecord_for__DefaultTaxRecordDtoKey();
			}

			[Test][Retry(2)]
			public void Given_ExcludedFeeApplication_should_set_fee_source_to_none_and_fee_amount_to_zero()
			{
				ExpectedFeeSource = FeeType.None;
				ExpectedFeeRate = 0.00M;
				Test.Verify(
					when_applying_excluded_fee,
					should_return_expected_fee_type,
					should_return_expected_fee_rate
					);
			}

			[Test][Retry(2)]
			public void Given_a_tax_record_that_is_paid_or_canceled_ExcludedFeeApplication_should_match()
			{
				Test.Verify(
					with_a_TaxRecord_for__DefaultTaxRecordDtoKey,
					that_is_paid_or_canceled,
					when_asked_if_matches,
					result_should_be_true
					);
			}

			[Test][Retry(2)]
			public void Given_fee_schedule_with_exclude_fees_ExcludedFeeApplication_should_match()
			{
				Test.Verify(
					with_a_ratePerYear_excludingFees,
					when_asked_if_matches,
					result_should_be_true
					);
			}

			[Test][Retry(2)]
			public void Given_fee_schedule_without_exclude_fees_ExcludedFeeApplication_should_not_match()
			{
				Test.Verify(
					with_a_ratePerYear,
					when_asked_if_matches,
					result_should_be_false
					);
			}

			private void result_should_be_false()
			{
				_result.ShouldBeFalse();
			}

			private void result_should_be_true()
			{
				_result.ShouldBeTrue();
			}

			private void that_is_paid_or_canceled()
			{
				TaxRecordDto.CancelIndicator = CancelIndicatorType.Yes;
			}

			private void when_applying_excluded_fee()
			{
				_excludedFee.ApplyFee(TaxRecordDto, RateForYear);
			}

			private void when_asked_if_matches()
			{
				_result = _excludedFee.IsMatch(TaxRecordDto, RateForYear);
			}

			private void with_a_ratePerYear_excludingFees()
			{
				with_a_ratePerYear(true);
			}
		}

		[TestFixture]
		public class When_asked_to_apply_not_delinquent_fee : FeeApplicationTestsBase
		{
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				with_a_TaxRecord_for__DefaultTaxRecordDtoKey();
			}

			[Test][Retry(2)]
			public void Given_NotDelinquentFee_should_set_fee_source_to_none_and_fee_amount_to_zero()
			{
				ExpectedFeeSource = FeeType.None;
				ExpectedFeeRate = 0.00M;

				Test.Verify(
					when_applying_not_delinquent_fee,
					should_return_expected_fee_type,
					should_return_expected_fee_rate
					);
			}

			[Test][Retry(2)]
			public void Given_tax_delinquent_NotDelinquentFee_should_not_match()
			{
				Test.Verify(
					with_TaxRecordDto_that_is_delinquent_and_still_due,
					when_asked_if_matches,
					result_should_be_false
					);
			}

			[Test][Retry(2)]
			public void Given_tax_not_delinquent_NotDelinquentFee_should_match()
			{
				Test.Verify(
					with_TaxRecordDto_that_is_not_delinquent,
					when_asked_if_matches,
					result_should_be_true
					);
			}

			private void result_should_be_false()
			{
				_result.ShouldBeFalse();
			}

			private void result_should_be_true()
			{
				_result.ShouldBeTrue();
			}

			private void when_applying_not_delinquent_fee()
			{
				new NotDelinquentFeeApplication().ApplyFee(TaxRecordDto, RateForYear);
			}

			private void when_asked_if_matches()
			{
				_result = new NotDelinquentFeeApplication().IsMatch(TaxRecordDto, RateForYear);
			}

			private void with_TaxRecordDto_that_is_delinquent_and_still_due()
			{
				TaxRecordDto.TaxYear = 2009;
				TaxRecordDto.DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2009);
				TaxRecordDto.CurrentDueDate = TaxRecordDto.DelinquencyDate;
			}

			private void with_TaxRecordDto_that_is_not_delinquent()
			{
				TaxRecordDto.TaxYear = 2009;
				TaxRecordDto.DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(TaxRecordDto.TaxYear);
				TaxRecordDto.CurrentDueDate = new DateTime(2010, 1, 31);
			}
		}

		[TestFixture]
		public class When_asked_to_apply_suit_fees : FeeApplicationTestsBase
		{
			private bool _result;
			private SuitFeeApplication _suitFee;

			[SetUp]
			public void BeforeEachTest()
			{
				var mocker = new RhinoAutoMocker<SuitFeeApplication>();
				_suitFee = mocker.ClassUnderTest;
				with_a_TaxRecord_for__DefaultTaxRecordDtoKey();
			}

			[Test][Retry(2)]
			public void Given__SuitFeeApplication__should_set_fee_source_to_suit_and_fee_rate_to_expected_suit_fee_rate()
			{
				ExpectedFeeSource = FeeType.SuitFee;
				ExpectedFeeRate = 0.15M;
				Test.Verify(
					with_a_ratePerYear,
					when_applying_attorney_fee,
					should_return_expected_fee_type,
					should_return_expected_fee_rate
					);
			}

			[Test][Retry(2)]
			public void Given_tax_that_is_under_suit_attorney_fee_should_match()
			{
				Test.Verify(
					with_TaxRecordDto_that_is_under_suit,
					when_asked_if_matches,
					result_should_be_true
					);
			}

			private void result_should_be_true()
			{
				_result.ShouldBeTrue();
			}

			private void when_applying_attorney_fee()
			{
				_suitFee.ApplyFee(TaxRecordDto, RateForYear);
			}

			private void when_asked_if_matches()
			{
				_result = _suitFee.IsMatch(TaxRecordDto, RateForYear);
			}

			private void with_TaxRecordDto_that_is_under_suit()
			{
				TaxRecordDto.UnderSuit = true;
			}
		}

		[TestFixture]
		public class When_asked_to_if_a_collection_is_applicable : FeeApplicationTestsBase
		{
			private IFeeApplication _collectionFee;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				var mocker = new RhinoAutoMocker<CollectionFeeApplication>();
				_collectionFee = mocker.ClassUnderTest;
				with_a_TaxRecord_for__DefaultTaxRecordDtoKey();
			}

			[Test][Retry(2)]
			public void Given_tax_delinquent_Feb1stAfterTaxYear_still_due_1_year_later__CollectionFee__should_apply()
			{
				Test.Verify(
					with_a_ratePerYear,
					with_TaxRecordDto_that_went_delinquent_Feb1stAfterTaxYear,
					that_is_still_due_1_year_later,
					when_asked_is_match,
					result_should_be_true
					);
			}

			[Test][Retry(2)]
			public void Given_tax_delinquent_Feb1stAfterTaxYear_still_due_after_July1stAfterTaxYear__CollectionFee__should_apply()
			{
				Test.Verify(
					with_a_ratePerYear,
					with_TaxRecordDto_that_went_delinquent_Feb1stAfterTaxYear,
					July1stOfDelinquencyYear,
					when_asked_is_match,
					result_should_be_true
					);
			}

			[Test][Retry(2)]
			public void Given_tax_delinquent_May1stAfterTaxYear_still_due_after_July1stAfterTaxYear__CollectionFee__should_apply()
			{
				Test.Verify(
					with_a_ratePerYear,
					with_TaxRecordDto_that_went_delinquent_May1stAfterTaxYear,
					July1stOfDelinquencyYear,
					when_asked_is_match,
					result_should_be_true
					);
			}

			[Test][Retry(2)]
			public void Given_tax_still_due_July1stAfterTaxYear_but_less_than_month_after_delinquency_date__CollectionFee__should_not_apply()
			{
				Test.Verify(
					with_a_ratePerYear,
					with_TaxRecordDto_that_went_delinquent_July1stAfterTaxYear,
					July1stOfDelinquencyYear,
					that_is_still_due_less_than_month_after_delinquency_date,
					when_asked_is_match,
					result_should_be_false
					);
			}

			[Test][Retry(2)]
			public void Given_tax_still_due_before_July1stAfterTaxYear__CollectionFee__should_not_apply()
			{
				Test.Verify(
					with_a_ratePerYear,
					that_is_still_due_before_July1stAfterTaxYear,
					when_asked_is_match,
					result_should_be_false
					);
			}

			[Test][Retry(2)]
			public void Given_CollectionFeeApplicable_is_false__CollectionFee__should_not_apply()
			{
				Test.Verify(
					any_TaxRecordDto,
					with_a_ratePerYear_where_CollectionFeeApplicable_is_false,
					when_asked_is_match,
					result_should_be_false
					);
			}

			private void result_should_be_false()
			{
				_result.ShouldBeFalse();
			}

			private void result_should_be_true()
			{
				_result.ShouldBeTrue();
			}

			private void that_is_still_due_1_year_later()
			{
				TaxRecordDto.CurrentDueDate = TaxRecordDto.DelinquencyDate.AddYears(1);
			}

			private void that_is_still_due_less_than_month_after_delinquency_date()
			{
				TaxRecordDto.CurrentDueDate = TaxRecordDto.DelinquencyDate;
			}

			private void when_asked_is_match()
			{
				_result = _collectionFee.IsMatch(TaxRecordDto, RateForYear);
			}

			private void with_a_ratePerYear_where_CollectionFeeApplicable_is_false()
			{
				with_a_ratePerYear(false);
				RateForYear.CollectionFeeRateApplicable = false;
			}


			private void with_TaxRecordDto_that_went_delinquent_Feb1stAfterTaxYear()
			{
				TaxRecordDto.TaxYear = 2009;
				TaxRecordDto.DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(TaxRecordDto.TaxYear);
			}

			private void with_TaxRecordDto_that_went_delinquent_July1stAfterTaxYear()
			{
				TaxRecordDto.DelinquencyDate = new DateTime(TaxRecordDto.TaxYear + 1, 7, 1);
			}

			private void with_TaxRecordDto_that_went_delinquent_May1stAfterTaxYear()
			{
				TaxRecordDto.TaxYear = 2009;
				TaxRecordDto.DelinquencyDate = new DateTime(2010, 5, 1);
			}
		}
	}
}