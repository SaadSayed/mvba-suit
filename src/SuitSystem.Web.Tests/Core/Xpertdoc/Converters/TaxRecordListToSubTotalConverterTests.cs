using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public class TaxRecordListToSubTotalConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_Business_TaxRecord : SubcutaneousIntegrationTestBase
		{
			private decimal _expectedBaseTaxDue;
			private decimal _expectedCollectionFeeDue;
			private decimal _expectedPenaltyAndInterest;
			private decimal _expectedSuitFeeDue;
			private decimal _expectedTotalAmountDue;
			private TaxYearSubTotalModelForTemplates _result;
			private ConvertToTaxYearSubTotalModelForTemplates _taxRecordListToSubTotalConverter;
			private List<IConvertibleToTaxRecordDto> _tractTaxRecords;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_expectedTotalAmountDue = 0;
				_expectedBaseTaxDue = 0;
				_expectedCollectionFeeDue = 0;
				_expectedPenaltyAndInterest = 0;
				_expectedSuitFeeDue = 0;

				_tractTaxRecords = new List<IConvertibleToTaxRecordDto>();
				
				var tractTaxRecord1 = new TractTaxRecord
				                      {
					                      BaseTax = 4.0m,
					                      TaxYear = 2003,
										  Subjurisdiction =TestObjects.AnySubjurisdiction
				                      };
				tractTaxRecord1.CalculatedAmounts.CurrentMonth.CollectionFee = 1.0m;
				tractTaxRecord1.CalculatedAmounts.CurrentMonth.InterestDue = 1.5m;
				tractTaxRecord1.CalculatedAmounts.CurrentMonth.PenaltyDue = 1.5m;
				tractTaxRecord1.CalculatedAmounts.CurrentMonth.TotalDue = 8.0m;
				var tractTaxRecord2 = new TractTaxRecord
				                      {
					                      BaseTax = 4.0m,
					                      TaxYear = 2003,
					                      Subjurisdiction =TestObjects.AnySubjurisdiction
				};
				tractTaxRecord2.CalculatedAmounts.CurrentMonth.SuitFee = 1.0m;
				tractTaxRecord2.CalculatedAmounts.CurrentMonth.InterestDue = 1.5m;
				tractTaxRecord2.CalculatedAmounts.CurrentMonth.PenaltyDue = 1.5m;
				tractTaxRecord2.CalculatedAmounts.CurrentMonth.TotalDue = 8.0m;
				_tractTaxRecords = new List<IConvertibleToTaxRecordDto>
				                   {
					                   tractTaxRecord1,
					                   tractTaxRecord2
				                   };
				_taxRecordListToSubTotalConverter = IoCUtility.GetInstance<ConvertToTaxYearSubTotalModelForTemplates>();
			}

			[Test][Retry(2)]
			public void Should_populate_BaseTax_with_the_sum_of_BaseTax_in_the_TaxRecords_list()
			{
				_expectedBaseTaxDue = 8.0m;
				Test.Verify(
					when_asked_to_convert_calculated_tax_records_to_a_subtotal,
					should_get_the_expected_base_tax_due
					);
			}

			[Test][Retry(2)]
			public void Should_populate_Collection_Fees_with_the_sum_of_Collection_Fees_in_the_TaxRecords_list()
			{
				_expectedCollectionFeeDue = 1.0m;
				Test.Verify(
					when_asked_to_convert_calculated_tax_records_to_a_subtotal,
					should_get_the_expected_collection_fees_due
					);
			}

			[Test][Retry(2)]
			public void Should_populate_PenaltyAndInterest_with_the_sum_of_PenaltyAndInterest_in_the_TaxRecords_list()
			{
				_expectedPenaltyAndInterest = 6.0m;
				Test.Verify(
					when_asked_to_convert_calculated_tax_records_to_a_subtotal,
					should_get_the_expected_penaltyAndInterest_amount_due
					);
			}

			[Test][Retry(2)]
			public void Should_populate_Suit_Fees_with_the_sum_of_Suit_Fees_in_the_TaxRecords_list()
			{
				_expectedSuitFeeDue = 1.0m;
				Test.Verify(
					when_asked_to_convert_calculated_tax_records_to_a_subtotal,
					should_get_the_expected_suit_fees_due
					);
			}

			[Test][Retry(2)]
			public void Should_populate_TotalAmountDue_with_the_sum_of_CurrentTotalDue_in_the_TaxRecords_list()
			{
				_expectedTotalAmountDue = 16.0m;
				Test.Verify(
					when_asked_to_convert_calculated_tax_records_to_a_subtotal,
					should_get_the_expected_total_amount_due
					);
			}

			private void should_get_the_expected_base_tax_due()
			{
				_result.BaseTax.ShouldBeEqualTo(_expectedBaseTaxDue);
			}

			private void should_get_the_expected_collection_fees_due()
			{
				_result.CollectionFees.ShouldBeEqualTo(_expectedCollectionFeeDue);
			}

			private void should_get_the_expected_penaltyAndInterest_amount_due()
			{
				_result.PenaltyAndInterest.ShouldBeEqualTo(_expectedPenaltyAndInterest);
			}

			private void should_get_the_expected_suit_fees_due()
			{
				_result.SuitFees.ShouldBeEqualTo(_expectedSuitFeeDue);
			}

			private void should_get_the_expected_total_amount_due()
			{
				_result.TotalAmountDue.ShouldBeEqualTo(_expectedTotalAmountDue);
			}

			private void when_asked_to_convert_calculated_tax_records_to_a_subtotal()
			{
				_result = _taxRecordListToSubTotalConverter.Convert(_tractTaxRecords);
			}
		}
	}
}