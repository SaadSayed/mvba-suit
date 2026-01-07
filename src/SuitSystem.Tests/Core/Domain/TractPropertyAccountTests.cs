using System;
using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain
{
    [UsedImplicitly]
    public class TractPropertyAccountTests
    {
        [TestFixture]
        public class When_asked_for_its_judgment_tax_records
        {
            private IList<JudgmentTaxRecord> _result;
            private TractPropertyAccount _tractPropertyAccount;

            [SetUp]
            public void Before_each_test()
            {
                _tractPropertyAccount = NewTestObject.TractPropertyAccount();
            }

            [Test][Retry(2)]
            public void Given_two_judgment_tax_records_in_Subjurisdiction_DisplayOrderNumber_order()
            {
                Test.Verify(
                    add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_10,
                    add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_20,
                    when_asked_for_its_judgment_tax_records,
                    should_return_two_tax_records,
                    should_return_them_ordered_by_Subjurisdiction_DisplayOrderNumber_ascending
                    );
            }

            [Test][Retry(2)]
            public void Given_two_judgment_tax_records_out_of_Subjurisdiction_DisplayOrderNumber_order()
            {
                Test.Verify(
                    add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_20,
                    add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_10,
                    when_asked_for_its_judgment_tax_records,
                    should_return_two_tax_records,
                    should_return_them_ordered_by_Subjurisdiction_DisplayOrderNumber_ascending
                    );
            }

            private void AddTaxRecord(JudgmentTaxRecord taxRecord)
            {
                var countBefore = _tractPropertyAccount.JudgmentTaxRecords.Count;
                _tractPropertyAccount.JudgmentTaxRecords.Add(taxRecord);
                var countAfter = _tractPropertyAccount.JudgmentTaxRecords.Count;
                (countAfter - countBefore).ShouldBeEqualTo(1, "Failed to added the tax record");
            }

            private void add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_10()
            {
                var taxRecord = NewTestObject.JudgmentTaxRecord(
                    x => x.TaxYear = 2011,
                    x => x.Subjurisdiction.DisplayOrderNumber = 10
                    );
                AddTaxRecord(taxRecord);
            }

            private void add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_20()
            {
                var taxRecord = NewTestObject.JudgmentTaxRecord(
                    x => x.TaxYear = 2011,
                    x => x.Subjurisdiction.DisplayOrderNumber = 20
                    );
                AddTaxRecord(taxRecord);
            }

            private void should_return_them_ordered_by_Subjurisdiction_DisplayOrderNumber_ascending()
            {
                _result[0].Subjurisdiction.DisplayOrderNumber.ShouldBeEqualTo(10);
                _result[1].Subjurisdiction.DisplayOrderNumber.ShouldBeEqualTo(20);
            }

            private void should_return_two_tax_records()
            {
                _result.Count.ShouldBeEqualTo(2);
            }

            private void when_asked_for_its_judgment_tax_records()
            {
                _result = _tractPropertyAccount.JudgmentTaxRecords;
            }
        }

        [TestFixture]
        public class When_asked_for_its_tract_tax_records
        {
            private IList<TractTaxRecord> _result;
            private TractPropertyAccount _tractPropertyAccount;

            [SetUp]
            public void Before_each_test()
            {
                _tractPropertyAccount = NewTestObject.TractPropertyAccount();
            }

            [Test][Retry(2)]
            public void Given_two_tract_tax_records_in_Subjurisdiction_DisplayOrderNumber_order()
            {
                Test.Verify(
                    add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_10,
                    add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_20,
                    when_asked_for_its_tract_tax_records,
                    should_return_two_tax_records,
                    should_return_them_ordered_by_Subjurisdiction_DisplayOrderNumber_ascending
                    );
            }

            [Test][Retry(2)]
            public void Given_two_tract_tax_records_out_of_Subjurisdiction_DisplayOrderNumber_order()
            {
                Test.Verify(
                    add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_20,
                    add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_10,
                    when_asked_for_its_tract_tax_records,
                    should_return_two_tax_records,
                    should_return_them_ordered_by_Subjurisdiction_DisplayOrderNumber_ascending
                    );
            }

            private void AddTaxRecord(TractTaxRecord taxRecord)
            {
                var countBefore = _tractPropertyAccount.TractTaxRecords.Count;
                _tractPropertyAccount.TractTaxRecords.Add(taxRecord);
                var countAfter = _tractPropertyAccount.TractTaxRecords.Count;
                (countAfter - countBefore).ShouldBeEqualTo(1, "Failed to added the tax record");
            }

            private void add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_10()
            {
                var taxRecord = NewTestObject.TractTaxRecord(
                    x => x.TaxYear = 2011,
                    x => x.Subjurisdiction.DisplayOrderNumber = 10
                    );
                AddTaxRecord(taxRecord);
            }

            private void add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_20()
            {
                var taxRecord = NewTestObject.TractTaxRecord(
                    x => x.TaxYear = 2011,
                    x => x.Subjurisdiction.DisplayOrderNumber = 20
                    );
                AddTaxRecord(taxRecord);
            }

            private void should_return_them_ordered_by_Subjurisdiction_DisplayOrderNumber_ascending()
            {
                _result[0].Subjurisdiction.DisplayOrderNumber.ShouldBeEqualTo(10);
                _result[1].Subjurisdiction.DisplayOrderNumber.ShouldBeEqualTo(20);
            }

            private void should_return_two_tax_records()
            {
                _result.Count.ShouldBeEqualTo(2);
            }

            private void when_asked_for_its_tract_tax_records()
            {
                _result = _tractPropertyAccount.TractTaxRecords;
            }
        }

        [TestFixture]
        public class When_asked_for_judgment_from_year
        {
            private const int MinTaxYear = 2007;
            private Case _case;
            private int? _expectedResult;
            private int? _judgmentFromYear;
            private TractPropertyAccount _tractPropertyAccount;

            [SetUp]
            public void Before_each_test()
            {
                _case = new Case
                {
                    Id = 1,
                    CauseNumber = "C2143",
                    FileDate = new DateTime(2014, 2, 1),
                    FilingCounty = NewTestObject.County()
                };

                _tractPropertyAccount = NewTestObject.TractPropertyAccount(
	                x => x.Tract = new Tract
	                               {
		                               Id = 1,
		                               AccountNumber = x.AccountNumber
	                               },
	                x => { x.Tract.Case = _case; },
	                x => x.JudgmentTaxRecords.Add(new JudgmentTaxRecord
	                                              {
		                                              Id = 2,
		                                              BaseTax = 10m,
		                                              TaxYear = MinTaxYear
	                                              }),
	                x => x.JudgmentTaxRecords.Add(new JudgmentTaxRecord
	                                              {
		                                              Id = 3,
		                                              BaseTax = 12m,
		                                              TaxYear = 2010
	                                              }));
            }

            [Test][Retry(2)]
            public void Given_a_case_that_has_court_costs_judgment__Should_return_null()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Asked_to_get_a_judgment_from_year)
                    .With(Tract_property_account_on_a_case_with_court_costs_judgment)
                    .Should(Return_judgment_from_year);
            }

            [Test][Retry(2)]
            public void Given_a_case_that_has_no_judgment_date__Should_return_null()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Asked_to_get_a_judgment_from_year)
                    .With(Tract_property_account_on_a_case_with_no_judgment_date)
                    .Should(Return_judgment_from_year);
            }

            [Test][Retry(2)]
            public void Given_a_case_that_has_suit_judgment__Should_return_min_judgment_tax_year()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Asked_to_get_a_judgment_from_year)
                    .With(Tract_property_account_on_a_case_with_suit_judgment)
                    .Should(Return_judgment_from_year);
            }

            [Test][Retry(2)]
            public void Given_a_case_that_has_suit_judgment_and_inactive_property_account__Should_return_null()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Asked_to_get_a_judgment_from_year)
                    .With(Inactive_tract_property_account_on_a_case_with_suit_judgment)
                    .Should(Return_judgment_from_year);
            }

            [Test][Retry(2)]
            public void Given_a_case_that_has_take_nothing_judgment__Should_return_null()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Asked_to_get_a_judgment_from_year)
                    .With(Tract_property_account_on_a_case_with_take_nothing_judgment)
                    .Should(Return_judgment_from_year);
            }

            private void Asked_to_get_a_judgment_from_year()
            {
                _judgmentFromYear = _tractPropertyAccount.JudgmentFromYear();
            }

            private void Return_judgment_from_year()
            {
                _judgmentFromYear.ShouldBeEqualTo(_expectedResult);
            }

            private void Tract_property_account_on_a_case_with_court_costs_judgment()
            {
                _case.JudgmentDate = new DateTime(2014, 2, 3);
                _case.JudgmentType = JudgmentType.CourtCostsJudgment;
                _expectedResult = null;
            }

            private void Tract_property_account_on_a_case_with_no_judgment_date()
            {
                _expectedResult = null;
            }

            private void Tract_property_account_on_a_case_with_suit_judgment()
            {
                _case.JudgmentDate = new DateTime(2014, 2, 3);
                _case.JudgmentType = JudgmentType.Judgment;
                _expectedResult = MinTaxYear;
            }

            private void Inactive_tract_property_account_on_a_case_with_suit_judgment()
            {
                _case.JudgmentDate = new DateTime(2014, 2, 3);
                _case.JudgmentType = JudgmentType.Judgment;
                _tractPropertyAccount.Inactive = true;
                _expectedResult = null;
            }

            private void Tract_property_account_on_a_case_with_take_nothing_judgment()
            {
                _case.JudgmentDate = new DateTime(2014, 2, 3);
                _case.JudgmentType = JudgmentType.TakeNothingJudgment;
                _expectedResult = null;
            }
        }

        [TestFixture]
        public class When_asked_for_judgment_to_year
        {
            private const int MaxTaxYear = 2010;
            private Case _case;
            private int? _expectedResult;
            private int? _judgmentToYear;
            private TractPropertyAccount _tractPropertyAccount;

            [SetUp]
            public void Before_each_test()
            {
                _case = new Case
                {
                    Id = 1,
                    CauseNumber = "C2143",
                    FileDate = new DateTime(2014, 2, 1),
                    FilingCounty = NewTestObject.County()
                };

                _tractPropertyAccount = NewTestObject.TractPropertyAccount(
                    x => x.Tract = new Tract
                    {
                        Id = 1,
                        AccountNumber = x.AccountNumber
                    },
                    x => { x.Tract.Case = _case; },
                    x => x.JudgmentTaxRecords.Add(new JudgmentTaxRecord
                    {
                        Id = 2,
                        BaseTax = 10m,
                        TaxYear = 2007
                    }),
                    x => x.JudgmentTaxRecords.Add(new JudgmentTaxRecord
                    {
                        Id = 3,
                        BaseTax = 12m,
                        TaxYear = MaxTaxYear
                    })
                );
            }

            [Test][Retry(2)]
            public void Given_a_case_that_has_court_costs_judgment__Should_return_null()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Asked_to_get_a_judgment_to_year)
                    .With(Tract_property_account_on_a_case_with_court_costs_judgment)
                    .Should(Return_judgment_to_year);
            }

            [Test][Retry(2)]
            public void Given_a_case_that_has_no_judgment_date__Should_return_null()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Asked_to_get_a_judgment_to_year)
                    .With(Tract_property_account_on_a_case_with_no_judgment_date)
                    .Should(Return_judgment_to_year);
            }

            [Test][Retry(2)]
            public void Given_a_case_that_has_suit_judgment__Should_return_max_judgment_tax_year()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Asked_to_get_a_judgment_to_year)
                    .With(Tract_property_account_on_a_case_with_suit_judgment)
                    .Should(Return_judgment_to_year);
            }

            [Test][Retry(2)]
            public void Given_a_case_that_has_suit_judgment_and_inactive_property_account__Should_return_null()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Asked_to_get_a_judgment_to_year)
                    .With(Inactive_tract_property_account_on_a_case_with_suit_judgment)
                    .Should(Return_judgment_to_year);
            }

            [Test][Retry(2)]
            public void Given_a_case_that_has_take_nothing_judgment__Should_return_null()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Asked_to_get_a_judgment_to_year)
                    .With(Tract_property_account_on_a_case_with_take_nothing_judgment)
                    .Should(Return_judgment_to_year);
            }

            private void Asked_to_get_a_judgment_to_year()
            {
                _judgmentToYear = _tractPropertyAccount.JudgmentToYear();
            }

            private void Return_judgment_to_year()
            {
                _judgmentToYear.ShouldBeEqualTo(_expectedResult);
            }

            private void Tract_property_account_on_a_case_with_court_costs_judgment()
            {
                _case.JudgmentDate = new DateTime(2014, 2, 3);
                _case.JudgmentType = JudgmentType.CourtCostsJudgment;
                _expectedResult = null;
            }

            private void Tract_property_account_on_a_case_with_no_judgment_date()
            {
                _expectedResult = null;
            }

            private void Tract_property_account_on_a_case_with_suit_judgment()
            {
                _case.JudgmentDate = new DateTime(2014, 2, 3);
                _case.JudgmentType = JudgmentType.Judgment;
                _expectedResult = MaxTaxYear;
            }

            private void Inactive_tract_property_account_on_a_case_with_suit_judgment()
            {
                _case.JudgmentDate = new DateTime(2014, 2, 3);
                _case.JudgmentType = JudgmentType.Judgment;
                _tractPropertyAccount.Inactive = true;
                _expectedResult = null;
            }

            private void Tract_property_account_on_a_case_with_take_nothing_judgment()
            {
                _case.JudgmentDate = new DateTime(2014, 2, 3);
                _case.JudgmentType = JudgmentType.TakeNothingJudgment;
                _expectedResult = null;
            }
        }

        [TestFixture]
        public class When_asked_to_add_a_tract_tax_record
        {
            private int _preCallTractTaxRecordCount;
            private TractPropertyAccount _tractPropertyAccount;
            private TractTaxRecord _tractTaxRecord;

            [SetUp]
            public void BeforeEachTest()
            {
                _tractPropertyAccount = NewTestObject.TractPropertyAccount();
            }

            [Test][Retry(2)]
            public void Given_a_non_null_tract_tax_record()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Adding_a_tract_tax_record)
                    .With(A_non_null_tract_tax_record)
                    .Should(Add_the_tract_tax_record_to_the_tract_tax_record_list)
                    .Should(Set_the_TractPropertyAccount_property_to_the_containing_tract_property_account)
                    .Verify();
            }

            [Test][Retry(2)]
            public void Given_a_null_tract_tax_record()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Adding_a_tract_tax_record)
                    .With(A_null_tract_tax_record)
                    .Should(Not_add_the_tract_tax_record_to_the_tract_tax_record_list)
                    .Verify();
            }

            [Test][Retry(2)]
            public void Given_a_tract_tax_record_that_is_already_in_the_tract_tax_record_list()
            {
                Test.Given(_tractPropertyAccount)
                    .When(Adding_a_tract_tax_record)
                    .With(A_non_null_tract_tax_record)
                    .With(The_tract_tax_record_already_in_the_tract_tax_record_list)
                    .Should(Not_add_the_tract_tax_record_to_the_tract_tax_record_list)
                    .Verify();
            }

            private void A_non_null_tract_tax_record()
            {
				_tractTaxRecord = NewTestObject.TractTaxRecord(x => x.TaxYear = new Random().Next(SuitSystem.Core.Constants.Years.MinDateYear, SuitSystem.Core.Constants.Years.MaxDateYear));
            }

            private void A_null_tract_tax_record()
            {
                _tractTaxRecord = null;
            }

            private void Add_the_tract_tax_record_to_the_tract_tax_record_list()
            {
                _tractPropertyAccount.TractTaxRecords.Count.ShouldBeEqualTo(_preCallTractTaxRecordCount + 1);
            }

            private void Adding_a_tract_tax_record()
            {
                _preCallTractTaxRecordCount = _tractPropertyAccount.TractTaxRecords.Count;
                _tractPropertyAccount.TractTaxRecords.Add(_tractTaxRecord);
            }

            private void Not_add_the_tract_tax_record_to_the_tract_tax_record_list()
            {
                _tractPropertyAccount.TractTaxRecords.Count.ShouldBeEqualTo(_preCallTractTaxRecordCount);
            }

            private void Set_the_TractPropertyAccount_property_to_the_containing_tract_property_account()
            {
                _tractPropertyAccount.TractTaxRecords.ForEach(x => x.TractPropertyAccount.ShouldBeSameInstanceAs(_tractPropertyAccount));
            }

            private void The_tract_tax_record_already_in_the_tract_tax_record_list()
            {
                _tractPropertyAccount.TractTaxRecords.Add(_tractTaxRecord);
                _tractPropertyAccount.TractTaxRecords.Count.ShouldBeEqualTo(1);
            }
        }
    }
}