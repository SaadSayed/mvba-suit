using System;
using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class BankruptcyPropertyAccountTests
	{
		[TestFixture]
		public class When_asked_for_its_tract_tax_records
		{
			private IList<BankruptcyTaxRecord> _result;
			private BankruptcyPropertyAccount _propertyAccount;

			[SetUp]
			public void Before_each_test()
			{
				_propertyAccount = NewTestObject.BankruptcyPropertyAccount();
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

			private void AddTaxRecord(BankruptcyTaxRecord taxRecord)
			{
				var countBefore = _propertyAccount.BankruptcyTaxRecords.Count;
				_propertyAccount.BankruptcyTaxRecords.Add(taxRecord);
				var countAfter = _propertyAccount.BankruptcyTaxRecords.Count;
				(countAfter - countBefore).ShouldBeEqualTo(1, "Failed to added the tax record");
			}

			private void add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_10()
			{
				var taxRecord = NewTestObject.BankruptcyTaxRecord(
					x => x.TaxYear = 2011,
					x => x.Subjurisdiction.DisplayOrderNumber = 10
					);
				AddTaxRecord(taxRecord);
			}

			private void add_a_TaxRecord_with_Subjurisdiction_DisplayOrderNumber_20()
			{
				var taxRecord = NewTestObject.BankruptcyTaxRecord(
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
				_result = _propertyAccount.BankruptcyTaxRecords;
			}
		}

		[TestFixture]
		public class When_asked_to_add_a_tract_tax_record
		{
			private int _preCallTractTaxRecordCount;
			private BankruptcyPropertyAccount _propertyAccount;
			private BankruptcyTaxRecord _taxRecord;

			[SetUp]
			public void BeforeEachTest()
			{
				_propertyAccount = NewTestObject.BankruptcyPropertyAccount();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_tract_tax_record()
			{
				Test.Given(_propertyAccount)
					.When(Adding_a_tract_tax_record)
					.With(A_non_null_tract_tax_record)
					.Should(Add_the_tract_tax_record_to_the_tract_tax_record_list)
					.Should(Set_the_TractPropertyAccount_property_to_the_containing_tract_property_account)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_tract_tax_record()
			{
				Test.Given(_propertyAccount)
					.When(Adding_a_tract_tax_record)
					.With(A_null_tract_tax_record)
					.Should(Not_add_the_tract_tax_record_to_the_tract_tax_record_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_tract_tax_record_that_is_already_in_the_tract_tax_record_list()
			{
				Test.Given(_propertyAccount)
					.When(Adding_a_tract_tax_record)
					.With(A_non_null_tract_tax_record)
					.With(The_tract_tax_record_already_in_the_tract_tax_record_list)
					.Should(Not_add_the_tract_tax_record_to_the_tract_tax_record_list)
					.Verify();
			}

			private void A_non_null_tract_tax_record()
			{
				_taxRecord = NewTestObject.BankruptcyTaxRecord(x => x.TaxYear = new Random().Next(SuitSystem.Core.Constants.Years.MinDateYear, SuitSystem.Core.Constants.Years.MaxDateYear));
			}

			private void A_null_tract_tax_record()
			{
				_taxRecord = null;
			}

			private void Add_the_tract_tax_record_to_the_tract_tax_record_list()
			{
				_propertyAccount.BankruptcyTaxRecords.Count.ShouldBeEqualTo(_preCallTractTaxRecordCount + 1);
			}

			private void Adding_a_tract_tax_record()
			{
				_preCallTractTaxRecordCount = _propertyAccount.BankruptcyTaxRecords.Count;
				_propertyAccount.BankruptcyTaxRecords.Add(_taxRecord);
			}

			private void Not_add_the_tract_tax_record_to_the_tract_tax_record_list()
			{
				_propertyAccount.BankruptcyTaxRecords.Count.ShouldBeEqualTo(_preCallTractTaxRecordCount);
			}

			private void Set_the_TractPropertyAccount_property_to_the_containing_tract_property_account()
			{
				_propertyAccount.BankruptcyTaxRecords.ForEach(x => x.BankruptcyPropertyAccount.ShouldBeSameInstanceAs(_propertyAccount));
			}

			private void The_tract_tax_record_already_in_the_tract_tax_record_list()
			{
				_propertyAccount.BankruptcyTaxRecords.Add(_taxRecord);
				_propertyAccount.BankruptcyTaxRecords.Count.ShouldBeEqualTo(1);
			}
		}
	}
}