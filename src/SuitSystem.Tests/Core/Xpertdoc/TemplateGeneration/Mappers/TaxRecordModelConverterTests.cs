using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class TaxRecordModelConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_CalculatedTaxRecordModel
		{
			[Test][Retry(2)]
			public void Should_populate_the_SuitFeeDue_if_source_is_not_zero()
			{
				var input = new CalculatedTaxRecordModel
				{
					FeeDue = 12,
					Subjurisdiction = new SubjurisdictionModel()
				};
				var result = ConvertToTaxRecordModelForTemplates.Convert(input);
				result.SuitFeeDue.ShouldBeEqualTo(input.FeeDue);
			}

			[Test][Retry(2)]
			public void Should_set_SuitFeeDue_to_null_if_source_is_zero()
			{
				var input = new CalculatedTaxRecordModel
				{
					FeeDue = 0,
					Subjurisdiction = new SubjurisdictionModel()
				};
				var result = ConvertToTaxRecordModelForTemplates.Convert(input);
				result.SuitFeeDue.ShouldBeNull();
			}	

			[Test][Retry(2)]
			public void Should_populate_the_BaseTax()
			{
				var input = new CalculatedTaxRecordModel
				{
					BaseTax = 12,
					Subjurisdiction = new SubjurisdictionModel()
				};
				var result = ConvertToTaxRecordModelForTemplates.Convert(input);
				result.BaseTax.ShouldBeEqualTo(input.BaseTax);
			}

			[Test][Retry(2)]
			public void Should_populate_the_TaxYear()
			{
				var input = new CalculatedTaxRecordModel
				{
					TaxYear = 1912,
					Subjurisdiction = new SubjurisdictionModel()
				};
				var result = ConvertToTaxRecordModelForTemplates.Convert(input);
				result.TaxYear.ShouldBeEqualTo(input.TaxYear);
			}

			[Test][Retry(2)]
			public void Should_populate_the_PenaltyAndInterestDue()
			{
				var input = new CalculatedTaxRecordModel
				{
					PenaltyDue = 5,
					InterestDue = 7,
					Subjurisdiction = new SubjurisdictionModel()
				};
				var result = ConvertToTaxRecordModelForTemplates.Convert(input);
				result.PenaltyAndInterestDue.ShouldBeEqualTo(input.PenaltyDue+input.InterestDue);
			}

			[Test][Retry(2)]
			public void Should_populate_the_TotalDue()
			{
				var input = new CalculatedTaxRecordModel
				{
					TotalDue = 7,
					Subjurisdiction = new SubjurisdictionModel()
				};
				var result = ConvertToTaxRecordModelForTemplates.Convert(input);
				result.TotalDue.ShouldBeEqualTo(input.TotalDue);
			}

			[Test][Retry(2)]
			public void Should_populate_the_SubjurisdictionName()
			{
				var input = new CalculatedTaxRecordModel
				{
					Subjurisdiction = new SubjurisdictionModel{ContractSortName = "Bob"}
				};
				var result = ConvertToTaxRecordModelForTemplates.Convert(input);
				result.SubjurisdictionName.ShouldBeEqualTo(input.Subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Should_populate_the_Subjurisdiction_DisplayOrderNumber()
			{
				var input = new CalculatedTaxRecordModel
				{
					Subjurisdiction = new SubjurisdictionModel{DisplayOrderNumber = 21}
				};
				var result = ConvertToTaxRecordModelForTemplates.Convert(input);
				result.DisplayOrderNumber.ShouldBeEqualTo(input.Subjurisdiction.DisplayOrderNumber);
			}
		}

		[TestFixture]
		public class When_asked_to_convert_a_Business_TaxRecord
		{
			private decimal _expectedCollectionFeeDue;
			private decimal _expectedSuitFeeDue;
			private TaxRecordModelForTemplates _result;
			private TractTaxRecord _tractTaxRecord1;
			private TractTaxRecord _tractTaxRecord2;

			[SetUp]
			public void BeforeEachTest()
			{
				_expectedCollectionFeeDue = 0;
				_expectedSuitFeeDue = 0;

				_tractTaxRecord1 = new TractTaxRecord
				                   {
					                   BaseTax = 4.0m,
					                   TaxYear = 2003
				                   };
				_tractTaxRecord1.CalculatedAmounts.CurrentMonth.CollectionFee = 1.5m;
				_tractTaxRecord1.CalculatedAmounts.CurrentMonth.InterestDue = 1.5m;
				_tractTaxRecord1.CalculatedAmounts.CurrentMonth.PenaltyDue = 1.5m;
				_tractTaxRecord1.CalculatedAmounts.CurrentMonth.TotalDue = 8.0m;
				_tractTaxRecord1.Subjurisdiction = new Subjurisdiction
				                                   {
					                                   ContractSortName = "C1",
					                                   DisplayOrderNumber = 1
				                                   };
				_tractTaxRecord2 = new TractTaxRecord
				                   {
					                   BaseTax = 4.0m,
					                   TaxYear = 2003
				                   };
				_tractTaxRecord2.CalculatedAmounts.CurrentMonth.SuitFee = 1.0m;
				_tractTaxRecord2.CalculatedAmounts.CurrentMonth.InterestDue = 1.5m;
				_tractTaxRecord2.CalculatedAmounts.CurrentMonth.PenaltyDue = 1.5m;
				_tractTaxRecord2.CalculatedAmounts.CurrentMonth.TotalDue = 8.0m;
				_tractTaxRecord2.Subjurisdiction = new Subjurisdiction
				                                   {
					                                   ContractSortName = "C1",
					                                   DisplayOrderNumber = 1
				                                   };
			}

			[Test][Retry(2)]
			public void Should_populate_Collection_Fees_if_fee_source_is_collection_fees()
			{
				_expectedCollectionFeeDue = 1.5m;
				Test.Verify(
					when_asked_to_convert_calculated_tax_records_to_a_tax_record_model_with_collection_fees,
					should_get_the_expected_collection_fees_due
					);
			}

			[Test][Retry(2)]
			public void Should_populate_Suit_Fees_if_fee_source_is_suit_fees()
			{
				_expectedSuitFeeDue = 1.0m;
				Test.Verify(
					when_asked_to_convert_calculated_tax_records_to_a_tax_record_model_with_suit_fees,
					should_get_the_expected_suit_fees_due
					);
			}

			private void should_get_the_expected_collection_fees_due()
			{
				_result.CollectionFeeDue.ShouldBeEqualTo(_expectedCollectionFeeDue);
			}

			private void should_get_the_expected_suit_fees_due()
			{
				_result.SuitFeeDue.ShouldBeEqualTo(_expectedSuitFeeDue);
			}

			private void when_asked_to_convert_calculated_tax_records_to_a_tax_record_model_with_collection_fees()
			{
				_result = ConvertToTaxRecordModelForTemplates.Convert(_tractTaxRecord1);
			}

			private void when_asked_to_convert_calculated_tax_records_to_a_tax_record_model_with_suit_fees()
			{
				_result = ConvertToTaxRecordModelForTemplates.Convert(_tractTaxRecord2);
			}
		}
	}
}