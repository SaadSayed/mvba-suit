using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class TaxYearSubTotalConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_list_of_CalculatedTaxRecordModel : IntegrationTestBase
		{
			private ConvertToTaxYearSubTotalModelForTemplates _modelForTemplates;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_modelForTemplates = IoCUtility.GetInstance<ConvertToTaxYearSubTotalModelForTemplates>();
			}

			[Test][Retry(2)]
			public void Should_populate_the_AttorneyFees()
			{
				var input = new List<CalculatedTaxRecordModel>
				{
					new CalculatedTaxRecordModel
					{
						FeeDue = 1.11m,
						Subjurisdiction = new SubjurisdictionModel()
					},
					new CalculatedTaxRecordModel
					{
						FeeDue = 2.22m,
						Subjurisdiction = new SubjurisdictionModel()
					}
				};
				var result = _modelForTemplates.Convert(input);
				result.AttorneyFees.ShouldBeEqualTo(input.Sum(x => x.FeeDue));
			}

			[Test][Retry(2)]
			public void Should_populate_the_BaseTax()
			{
				var input = new List<CalculatedTaxRecordModel>
				{
					new CalculatedTaxRecordModel
					{
						BaseTax = 1.11m,
						Subjurisdiction = new SubjurisdictionModel()
					},
					new CalculatedTaxRecordModel
					{
						BaseTax = 2.22m,
						Subjurisdiction = new SubjurisdictionModel()
					}
				};
				var result = _modelForTemplates.Convert(input);
				result.BaseTax.ShouldBeEqualTo(input.Sum(x => x.BaseTax));
			}	

			[Test][Retry(2)]
			public void Should_populate_the_Year_from_the_first_one()
			{
				var input = new List<CalculatedTaxRecordModel>
				{
					new CalculatedTaxRecordModel
					{
						TaxYear = 2016,
						Subjurisdiction = new SubjurisdictionModel()
					},
					new CalculatedTaxRecordModel
					{
						TaxYear = 2011,
						Subjurisdiction = new SubjurisdictionModel()
					}
				};
				var result = _modelForTemplates.Convert(input);
				result.Year.ShouldBeEqualTo(input.First().TaxYear.ToString());
			}

			[Test][Retry(2)]
			public void Should_populate_the_PenaltyAndInterest()
			{
				var input = new List<CalculatedTaxRecordModel>
				{
					new CalculatedTaxRecordModel
					{
						PenaltyDue = 1.11m,
						InterestDue = 2.22m,
						Subjurisdiction = new SubjurisdictionModel()
					},
					new CalculatedTaxRecordModel
					{
						PenaltyDue = 3.33m,
						InterestDue = 4.44m,
						Subjurisdiction = new SubjurisdictionModel()
					}
				};
				var result = _modelForTemplates.Convert(input);
				result.PenaltyAndInterest.ShouldBeEqualTo(input.Sum(x => x.PenaltyDue + x.InterestDue));
			}

			[Test][Retry(2)]
			public void Should_populate_the_HasMultipleRecords_with_True_if_there_are_more_than_one()
			{
				var input = new List<CalculatedTaxRecordModel>
				{
					new CalculatedTaxRecordModel
					{
						Subjurisdiction = new SubjurisdictionModel()
					},
					new CalculatedTaxRecordModel
					{
						Subjurisdiction = new SubjurisdictionModel()
					}
				};
				var result = _modelForTemplates.Convert(input);
				result.HasMultipleTaxRecords.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_populate_the_HasMultipleRecords_with_False_if_there_is_only_one()
			{
				var input = new List<CalculatedTaxRecordModel>
				{
					new CalculatedTaxRecordModel
					{
						Subjurisdiction = new SubjurisdictionModel()
					}
				};
				var result = _modelForTemplates.Convert(input);
				result.HasMultipleTaxRecords.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_populate_the_SubjurisdictionName_from_the_first_one()
			{
				var input = new List<CalculatedTaxRecordModel>
				{
					new CalculatedTaxRecordModel
					{
						Subjurisdiction = new SubjurisdictionModel{ContractSortName = "Bob"}
					},
					new CalculatedTaxRecordModel
					{
						Subjurisdiction = new SubjurisdictionModel{ContractSortName = "not Bob"}
					}
				};
				var result = _modelForTemplates.Convert(input);
				result.SubjurisdictionName.ShouldBeEqualTo(input.First().Subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Should_populate_the_TotalDue()
			{
				var input = new List<CalculatedTaxRecordModel>
				{
					new CalculatedTaxRecordModel
					{
						TotalDue = 1,
						Subjurisdiction = new SubjurisdictionModel()
					},
					new CalculatedTaxRecordModel
					{
						TotalDue = 2,
						Subjurisdiction = new SubjurisdictionModel()
					}
				};
				var result = _modelForTemplates.Convert(input);
				result.TotalAmountDue.ShouldBeEqualTo(input.Sum(x=>x.TotalDue));
			}

			[Test][Retry(2)]
			public void Should_populate_the_TaxRecords()
			{
				var input = new List<CalculatedTaxRecordModel>
				{
					new CalculatedTaxRecordModel
					{
						TotalDue = 1,
						Subjurisdiction = new SubjurisdictionModel()
					},
					new CalculatedTaxRecordModel
					{
						TotalDue = 2,
						Subjurisdiction = new SubjurisdictionModel()
					}
				};
				var result = _modelForTemplates.Convert(input);
				result.TaxRecords.Sum(x=>x.TotalDue).ShouldBeEqualTo(input.Sum(x=>x.TotalDue));
			}
		}

		[TestFixture]
		public class When_asked_to_convert_a_Business_TaxRecord : IntegrationTestBase
		{
			private decimal _expectedBaseTaxDue;
			private decimal _expectedCollectionFeeDue;
			private decimal _expectedPenaltyAndInterest;
			private decimal _expectedSuitFeeDue;
			private decimal _expectedTotalAmountDue;
			private TaxYearSubTotalModelForTemplates _result;
			private ConvertToTaxYearSubTotalModelForTemplates _taxYearSubTotalConverter;
			private IList<IConvertibleToTaxRecordDto> _tractTaxRecords;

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
					                      Subjurisdiction = new Subjurisdiction
					                                        {
						                                        ContractSortName = "C1",
						                                        DisplayOrderNumber = 1
					                                        }
				                      };
				tractTaxRecord1.CalculatedAmounts.CurrentMonth.CollectionFee = 1.0m;
				tractTaxRecord1.CalculatedAmounts.CurrentMonth.InterestDue = 1.5m;
				tractTaxRecord1.CalculatedAmounts.CurrentMonth.PenaltyDue = 1.5m;
				tractTaxRecord1.CalculatedAmounts.CurrentMonth.TotalDue = 8.0m;
				var tractTaxRecord2 = new TractTaxRecord
				                      {
					                      BaseTax = 4.0m,
					                      TaxYear = 2003,
					                      Subjurisdiction = new Subjurisdiction
					                                        {
						                                        ContractSortName = "C1",
						                                        DisplayOrderNumber = 1
					                                        }
				                      };
				tractTaxRecord2.CalculatedAmounts.CurrentMonth.SuitFee = 1.0m;
				tractTaxRecord2.CalculatedAmounts.CurrentMonth.InterestDue = 1.5m;
				tractTaxRecord2.CalculatedAmounts.CurrentMonth.PenaltyDue = 1.5m;
				tractTaxRecord2.CalculatedAmounts.CurrentMonth.TotalDue = 8.0m;
				_tractTaxRecords = new IConvertibleToTaxRecordDto[]
					{
						tractTaxRecord1,
						tractTaxRecord2
					};

				_taxYearSubTotalConverter = IoCUtility.GetInstance<ConvertToTaxYearSubTotalModelForTemplates>();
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
				_result = _taxYearSubTotalConverter.Convert(_tractTaxRecords);
			}
		}
	}
}