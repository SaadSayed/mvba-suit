using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using Rhino.Mocks;
using Rhino.Mocks.Constraints;

using StructureMap.AutoMocking;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Tests.Core.TaxCalculation
{
	[UsedImplicitly]
	public class RateScheduleServiceTests
	{
		[TestFixture]
		public class When_asked_to_AddCollectionFeeRates
		{
			private List<KeyValuePair<int, SubjurisdictionCollectionFee>> _collectionFeeRates;
			private int _endYear;
			private RateSchedule _rateSchedule;
			private int _startYear;

			[Test][Retry(2)]
			public void Given_set_of_collection_fee_rates_outside_start_and_end_year_range()
			{
				Test.Verify(
					with_a_set_of_collection_fee_rates_from_2005_to_2007,
					with_a_rate_schedule_for_2006_only,
					with_a_start_year_of_2006,
					with_end_year_equal_to_start_year,
					when_asked_to_add_the_collection_fee_rates_to_the_rate_schedule,
					should_map_the_collection_fee_rates_to_record_for_2006
					);
			}

			private static void VerifySourceMatchesExpected(SubjurisdictionCollectionFee source, RateSchedule.RatePerYear actual)
			{
				var tester = new MappingTester<RateSchedule.RatePerYear>();
				var expected = new RateSchedule.RatePerYear
				               {
									CollectionFeeRateApplicable = true,
									CollectionFeeRate = source.CollectionFeeRate
				               };
				var notification = tester.Verify(actual, expected);
				notification.IsValid.ShouldBeTrue(notification.ToString());
			}

			private void should_map_the_collection_fee_rates_to_record_for_2006()
			{
				VerifySourceMatchesExpected(_collectionFeeRates.First(x => x.Key == 2006).Value, _rateSchedule.RatesPerYear[2006]);
			}

			private void when_asked_to_add_the_collection_fee_rates_to_the_rate_schedule()
			{
				GetRateSchedule.AddCollectionFeeRates(_rateSchedule, _collectionFeeRates, _startYear, _endYear);
			}

			private void with_a_rate_schedule_for_2006_only()
			{
				_rateSchedule = new RateSchedule("", 0, false, 0, 0);
				_rateSchedule.RatesPerYear.Add(2006, new RateSchedule.RatePerYear());
			}

			private void with_a_set_of_collection_fee_rates_from_2005_to_2007()
			{
				_collectionFeeRates = new List<KeyValuePair<int, SubjurisdictionCollectionFee>>
				                      {
					                      new KeyValuePair<int, SubjurisdictionCollectionFee>(2005, new SubjurisdictionCollectionFee
					                                                                                {
						                                                                                CollectionFeeRate = 5.1m
					                                                                                }),
					                      new KeyValuePair<int, SubjurisdictionCollectionFee>(2006, new SubjurisdictionCollectionFee
					                                                                                {
						                                                                                CollectionFeeRate = 6.1m
					                                                                                }),
					                      new KeyValuePair<int, SubjurisdictionCollectionFee>(2007, new SubjurisdictionCollectionFee
					                                                                                {
						                                                                                CollectionFeeRate = 7.1m
					                                                                                })
				                      };
			}

			private void with_a_start_year_of_2006()
			{
				_startYear = 2006;
			}

			private void with_end_year_equal_to_start_year()
			{
				_endYear = _startYear;
			}
		}

		[TestFixture]
		public class When_asked_to_AddPenaltyAndInterestRates
		{
			private int _endYear;
			private List<KeyValuePair<int, PenaltyAndInterestRate>> _penaltyAndInterestRates;
			private RateSchedule _rateSchedule;
			private int _startYear;

			[Test][Retry(2)]
			public void Given_set_of_penalty_and_interest_rates_outside_start_and_end_year_range()
			{
				Test.Verify(
					with_a_set_of_penalty_and_interest_rates_from_2005_to_2007,
					with_a_rate_schedule_for_2006_only,
					with_a_start_year,
					with_end_year_equal_to_start_year,
					when_asked_to_add_the_penalty_and_interest_rates_to_the_rate_schedule,
					should_map_the_penalty_and_interest_rates_to_record_for_2006
					);
			}

			private static void VerifySourceMatchesExpected(PenaltyAndInterestRate source, RateSchedule.RatePerYear actual)
			{
				var tester = new MappingTester<RateSchedule.RatePerYear>();
				var expected = new RateSchedule.RatePerYear
				               {
					               PenaltyMonthlyRate = source.PenaltyMonthlyRate,
					               PenaltyMaxRate = source.PenaltyMaxRate,
					               PenaltyRateOffset = source.PenaltyRateOffset,
					               InterestCalcType = source.InterestCalcType,
					               OldInterestMonthlyRate = source.OldInterestMonthlyRate,
					               NewInterestMonthlyRate = source.NewInterestMonthlyRate,
								   ExcludeFees = !source.CalculateFees
				               };
				var notification = tester.Verify(actual, expected);
				notification.IsValid.ShouldBeTrue(notification.ToString());
			}

			private void should_map_the_penalty_and_interest_rates_to_record_for_2006()
			{
				VerifySourceMatchesExpected(_penaltyAndInterestRates.First(x => x.Key == 2006).Value, _rateSchedule.RatesPerYear[2006]);
			}

			private void when_asked_to_add_the_penalty_and_interest_rates_to_the_rate_schedule()
			{
				GetRateSchedule.AddPenaltyAndInterestRates(_rateSchedule, _penaltyAndInterestRates, _startYear, _endYear);
			}

			private void with_a_rate_schedule_for_2006_only()
			{
				_rateSchedule = new RateSchedule("", 0, false, 0, 0);
				_rateSchedule.RatesPerYear.Add(2006, new RateSchedule.RatePerYear());
			}

			private void with_a_set_of_penalty_and_interest_rates_from_2005_to_2007()
			{
				_penaltyAndInterestRates = new List<KeyValuePair<int, PenaltyAndInterestRate>>
				                           {
					                           new KeyValuePair<int, PenaltyAndInterestRate>(2005, new PenaltyAndInterestRate
					                                                                               {
						                                                                               PenaltyMonthlyRate = 5.1m,
						                                                                               PenaltyMaxRate = 5.2m,
						                                                                               PenaltyRateOffset = 5.3m,
						                                                                               InterestCalcType = InterestCalcType.Simple,
						                                                                               OldInterestMonthlyRate = 5.4m,
						                                                                               NewInterestMonthlyRate = 5.5m
					                                                                               }),
					                           new KeyValuePair<int, PenaltyAndInterestRate>(2006, new PenaltyAndInterestRate
					                                                                               {
						                                                                               PenaltyMonthlyRate = 6.1m,
						                                                                               PenaltyMaxRate = 6.2m,
						                                                                               PenaltyRateOffset = 6.3m,
						                                                                               InterestCalcType = InterestCalcType.Simple,
						                                                                               OldInterestMonthlyRate = 6.4m,
						                                                                               NewInterestMonthlyRate = 6.5m
					                                                                               }),
					                           new KeyValuePair<int, PenaltyAndInterestRate>(2007, new PenaltyAndInterestRate
					                                                                               {
						                                                                               PenaltyMonthlyRate = 7.1m,
						                                                                               PenaltyMaxRate = 7.2m,
						                                                                               PenaltyRateOffset = 7.3m,
						                                                                               InterestCalcType = InterestCalcType.Compound,
						                                                                               OldInterestMonthlyRate = 7.4m,
						                                                                               NewInterestMonthlyRate = 7.5m
					                                                                               })
				                           };
			}

			private void with_a_start_year()
			{
				_startYear = 2006;
			}

			private void with_end_year_equal_to_start_year()
			{
				_endYear = _startYear;
			}
		}

		[TestFixture]
		[Ignore("manual")]
		public class When_asked_to_GetCollectionFeeRatesPerYear
		{
			private int _endYear;
			private int _expectedRecords;
			private IRepository _repository;
			private List<KeyValuePair<int, SubjurisdictionCollectionFee>> _result;
			private Subjurisdiction _subjurisdiction;
			private string _subjurisdictionCode;

			[SetUp]
			public void BeforeEachTest()
			{
				var mocker = new RhinoAutoMocker<GetRateSchedule>();
				_repository = mocker.Get<IRepository>();
			}

			[TearDown]
			public void AfterEachTest()
			{
				_repository.VerifyAllExpectations();
			}

			[Test][Retry(2)]
			public void Given_a_SubjurisdictionCode_with_2_CollectionFees()
			{
				_expectedRecords = 19;

				Test.Verify(
					with_a_Subjurisdiction_and_a_Jurisdiction_Code,
					having_a_CollectionFee_with_year_1945_and_rate_1_21,
					having_a_CollectionFee_with_year_1957_and_rate_0_18,
					with_end_year_six_years_after_the_last_collectionFee,
					expect_call_to_repository_to_get_Subjurisdiction,
					when_asked_to_get_the_collection_fee_rates,
					should_return_expected_number_of_records,
					each_having_the_expected_rate
					);
			}

			[Test][Retry(2)]
			public void Given_a_SubjurisdictionCode_with_2_CollectionFees_that_were_returned_by_the_repository_out_of_date_order()
			{
				_expectedRecords = 19;

				Test.Verify(
					with_a_Subjurisdiction_and_a_Jurisdiction_Code,
					having_a_CollectionFee_with_year_1957_and_rate_0_18,
					having_a_CollectionFee_with_year_1945_and_rate_1_21,
					with_end_year_six_years_after_the_last_collectionFee,
					expect_call_to_repository_to_get_Subjurisdiction,
					when_asked_to_get_the_collection_fee_rates,
					should_return_expected_number_of_records,
					each_having_the_expected_rate
					);
			}

			[Test][Retry(2)]
			public void Given_a_SubjurisdictionCode_with_no_CollectionFees()
			{
				_expectedRecords = 0;
				Test.Verify(
					with_a_Subjurisdiction_and_a_Jurisdiction_Code,
					with_any_end_year,
					expect_call_to_repository_to_get_Subjurisdiction,
					when_asked_to_get_the_collection_fee_rates,
					should_return_expected_number_of_records
					);
			}

			[Test][Retry(2)]
			public void Given_a_SubjurisdictionCode_with_only_one_CollectionFee()
			{
				_expectedRecords = 7;
				Test.Verify(
					with_a_Subjurisdiction_and_a_Jurisdiction_Code,
					having_a_CollectionFee_with_year_1945_and_rate_1_21,
					with_end_year_six_years_after_the_last_collectionFee,
					expect_call_to_repository_to_get_Subjurisdiction,
					when_asked_to_get_the_collection_fee_rates,
					should_return_expected_number_of_records,
					each_having_the_expected_rate
					);
			}

			private void each_having_the_expected_rate()
			{
				var rates = _result
					.Select(x => x.Value)
					.Select(x => x.CollectionFeeRate)
					.Distinct()
					.ToList();
				rates.Count.ShouldBeEqualTo(_subjurisdiction.SubjurisdictionCollectionFees.Count);
				rates.First().ShouldBeEqualTo(_subjurisdiction.SubjurisdictionCollectionFees.OrderBy(x => x.EffectiveYear).First().CollectionFeeRate);
				rates.Last().ShouldBeEqualTo(_subjurisdiction.SubjurisdictionCollectionFees.OrderBy(x => x.EffectiveYear).Last().CollectionFeeRate);
			}

			private void expect_call_to_repository_to_get_Subjurisdiction()
			{
				_subjurisdictionCode = "theSubjurisdictionCode";
				_repository.Expect(x => x.TryGet(Arg<GetSubjurisdictionBySubjurisdictionCodeQuery>
					.Matches(Property.Value("SubjurisdictionCode", _subjurisdictionCode))))
					.Return(_subjurisdiction);
			}

			private void having_a_CollectionFee_with_year_1945_and_rate_1_21()
			{
				var collectionFee = new SubjurisdictionCollectionFee
				                    {
					                    EffectiveYear = 1945,
					                    CollectionFeeRate = 1.21m
				                    };
				_subjurisdiction.SubjurisdictionCollectionFees.Add(collectionFee);
			}

			private void having_a_CollectionFee_with_year_1957_and_rate_0_18()
			{
				var collectionFee = new SubjurisdictionCollectionFee
				                    {
					                    EffectiveYear = 1957,
					                    CollectionFeeRate = 0.18m
				                    };
				_subjurisdiction.SubjurisdictionCollectionFees.Add(collectionFee);
			}

			private void should_return_expected_number_of_records()
			{
				_result.Count.ShouldBeEqualTo(_expectedRecords);
			}

			private void when_asked_to_get_the_collection_fee_rates()
			{
				_result = GetRateSchedule.GetCollectionFeeRatesPerYear(_subjurisdiction, _endYear)
					.ToList();
			}

			private void with_a_Subjurisdiction_and_a_Jurisdiction_Code()
			{
				_subjurisdiction = new Subjurisdiction();
			}

			private void with_any_end_year()
			{
				_endYear = 2011;
			}

			private void with_end_year_six_years_after_the_last_collectionFee()
			{
				_endYear = _subjurisdiction.SubjurisdictionCollectionFees.Last().EffectiveYear + 6;
			}
		}

		[TestFixture]
		[Ignore("manual")]
		public class When_asked_to_GetPenaltyAndInterestRatesPerYear
		{
			private const string PenaltyAndInterestRateName = "R";
			private int _endYear;
			private int _expectedRecords;
			private IRepository _repository;
			private IList<PenaltyAndInterestRate> _repositoryPenaltyAndInterestRates;
			private List<KeyValuePair<int, PenaltyAndInterestRate>> _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_repositoryPenaltyAndInterestRates = new List<PenaltyAndInterestRate>();
				var mocker = new RhinoAutoMocker<GetRateSchedule>();
				_repository = mocker.Get<IRepository>();
			}

			[TearDown]
			public void AfterEachTest()
			{
				_repository.VerifyAllExpectations();
			}

			[Test][Retry(2)]
			public void Given_an_end_year_and_one_penalty_and_interest_rate_in_the_repository()
			{
				_expectedRecords = 7;

				Test.Verify(
					with_a_penalty_and_interest_rate_having_year_2000,
					with_an_end_year_six_years_after_the_last_penalty_and_interest_rate,
					expect_call_to_repository_to_get_PenaltyAndInterest_records,
					when_asked_to_get_the_penalty_and_interest_rates,
					should_return_expected_number_of_records,
					each_having_the_expected_rate
					);
			}

			[Test][Retry(2)]
			public void Given_an_end_year_and_two_penalty_and_interest_rates_in_the_repository()
			{
				_expectedRecords = 27;

				Test.Verify(
					with_a_penalty_and_interest_rate_having_year_1980,
					with_a_penalty_and_interest_rate_having_year_2000,
					with_an_end_year_six_years_after_the_last_penalty_and_interest_rate,
					expect_call_to_repository_to_get_PenaltyAndInterest_records,
					when_asked_to_get_the_penalty_and_interest_rates,
					should_return_expected_number_of_records,
					each_having_the_expected_rate
					);
			}

			[Test][Retry(2)]
			public void Given_an_end_year_and_two_penalty_and_interest_rates_returned_by_the_repository_unsorted()
			{
				_expectedRecords = 27;

				Test.Verify(
					with_a_penalty_and_interest_rate_having_year_2000,
					with_a_penalty_and_interest_rate_having_year_1980,
					with_an_end_year_six_years_after_the_last_penalty_and_interest_rate,
					expect_call_to_repository_to_get_PenaltyAndInterest_records,
					when_asked_to_get_the_penalty_and_interest_rates,
					should_return_expected_number_of_records,
					each_having_the_expected_rate
					);
			}

			[Test][Retry(2)]
			public void Given_an_end_year_but_no_penalty_and_interest_rates_in_the_repository()
			{
				_expectedRecords = 0;
				Test.Verify(
					with_an_end_year,
					with_no_penalty_and_interest_rates,
					expect_call_to_repository_to_get_PenaltyAndInterest_records,
					when_asked_to_get_the_penalty_and_interest_rates,
					should_return_expected_number_of_records
					);
			}

			private void each_having_the_expected_rate()
			{
				_result.First().Value.Name.ShouldBeEqualTo(_repositoryPenaltyAndInterestRates.OrderBy(x => x.EffectiveTaxYear).First().Name);
				_result.Last().Value.Name.ShouldBeEqualTo(_repositoryPenaltyAndInterestRates.OrderBy(x => x.EffectiveTaxYear).Last().Name);
			}

			private void expect_call_to_repository_to_get_PenaltyAndInterest_records()
			{
				_repository.Expect(x => x.GetAll(Arg<GetPenaltyAndInterestRateByNameQuery>.Matches(y => y.Name == "R")))
					.Return(_repositoryPenaltyAndInterestRates.ToList());
			}

			private void should_return_expected_number_of_records()
			{
				_result.Count.ShouldBeEqualTo(_expectedRecords);
			}

			private void when_asked_to_get_the_penalty_and_interest_rates()
			{
				_result = IoCUtility.GetInstance<GetRateSchedule>().GetPenaltyAndInterestRatesPerYear(_endYear, PenaltyAndInterestRateName)
					.ToList();
			}

			private void with_a_penalty_and_interest_rate_having_year_1980()
			{
				_repositoryPenaltyAndInterestRates.Add(new PenaltyAndInterestRate
				                                       {
					                                       EffectiveTaxYear = 1980,
					                                       Name = "NineteenEighty"
				                                       });
			}

			private void with_a_penalty_and_interest_rate_having_year_2000()
			{
				_repositoryPenaltyAndInterestRates.Add(new PenaltyAndInterestRate
				                                       {
					                                       EffectiveTaxYear = 2000,
					                                       Name = "TwoThousand"
				                                       });
			}

			private void with_an_end_year()
			{
				_endYear = 2011;
			}

			private void with_an_end_year_six_years_after_the_last_penalty_and_interest_rate()
			{
				_endYear = 6 + _repositoryPenaltyAndInterestRates.OrderBy(x => x.EffectiveTaxYear).Last().EffectiveTaxYear;
			}

			private void with_no_penalty_and_interest_rates()
			{
				_repositoryPenaltyAndInterestRates.Clear();
			}
		}

		[TestFixture]
		public class When_asked_to_PopulateRateScheduleYears
		{
			private const string JurisdictionCode = "a";
			private const decimal SubjurisdictionAttorneyFeeRate = 0.15m;
			private const string SubjurisdictionCode = "b";
			private int _endYear;
			private RateSchedule _rateSchedule;
			private IRepository _repository;
			private int _startYear;

			[SetUp]
			public void BeforeEachTest()
			{
				var mocker = new RhinoAutoMocker<GetRateSchedule>();
				_repository = mocker.Get<IRepository>();
				_repository.Expect(x => x.Get(new GetSubjurisdictionBySubjurisdictionCodeQuery(SubjurisdictionCode, JurisdictionCode)))
					.IgnoreArguments()
					.Return(new Subjurisdiction
					        {
						        AttorneyFeeRate = SubjurisdictionAttorneyFeeRate
					        });
			}

			[Test][Retry(2)]
			public void Given_end_year_higher_than_start_year()
			{
				Test.Verify(
					with_a_rate_schedule,
					with_min_start_year,
					with_a_higher_end_year,
					when_asked_to_populate_the_rate_schedule_years,
					should_add_a_record_for_each_year_in_the_range,
					should_map_the_suit_fee_rates_to_0_15
					);
			}

			[Test][Retry(2)]
			public void Given_matching_start_and_end_years()
			{
				Test.Verify(
					with_a_rate_schedule,
					with_1950_start_year,
					with_a_matching_end_year,
					when_asked_to_populate_the_rate_schedule_years,
					should_add_a_record_for_each_year_in_the_range,
					should_map_the_suit_fee_rates_to_0_15
					);
			}

			private void should_add_a_record_for_each_year_in_the_range()
			{
				_rateSchedule.RatesPerYear.Select(x => x.Key).Distinct().ShouldContainAllInOrder(Enumerable.Range(_startYear, 1 + _endYear - _startYear));
			}

			private void should_map_the_suit_fee_rates_to_0_15()
			{
				_rateSchedule.RatesPerYear
					.Select(x => x.Value.SuitFeeRate)
					.ToList()
					.ForEach(x => x.ShouldBeEqualTo(SubjurisdictionAttorneyFeeRate));
			}

			private void when_asked_to_populate_the_rate_schedule_years()
			{
				GetRateSchedule.PopulateRateScheduleYears(_rateSchedule, _startYear, _endYear);
			}

			private void with_a_higher_end_year()
			{
				_endYear = _startYear + 10;
			}

			private void with_a_matching_end_year()
			{
				_endYear = _startYear;
			}

			private void with_a_rate_schedule()
			{
				_rateSchedule = new RateSchedule(Subjurisdiction.CreateKey(JurisdictionCode, SubjurisdictionCode), SubjurisdictionAttorneyFeeRate, false, 0, 0);
			}

			private void with_min_start_year()
			{
				_startYear = SuitSystem.Core.Constants.Years.MinDateYear;
			}
			private void with_1950_start_year()
			{
				_startYear = 1950;
			}
		}
	}
}