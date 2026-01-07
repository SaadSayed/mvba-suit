using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class TaxRecordListToTaxRecordSummaryConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_Business_TaxRecord
		{
			private const string EntityName = "Foo County";
			private const string SubjurisdictionName = "Clifton Independent School District";
			private string _expectedName;
			private decimal _expectedTotalAmountDue;
			private string _expectedYearsDue;
			private PlaintiffTaxRecordSummaryModelForTemplates _result;
			private List<IConvertibleToTaxRecordDto> _tractTaxRecords;

			[SetUp]
			public void BeforeEachTest()
			{
				_expectedName = null;
				_expectedYearsDue = null;
				_expectedTotalAmountDue = 0;

				var jurisdiction = new Jurisdiction
				                   {
					                   TaxCollectorName = "Tax Collector Name",
					                   TaxCollectorTitle = "Tax Collector Title",
					                   SuitContactOffice = new Office
					                                       {
						                                       MailingAddress = new Address
						                                                        {
							                                                        City = "Midland",
							                                                        State = State.Texas,
							                                                        Street = "P.O. Box 908002",
							                                                        ZipCode = "79708"
						                                                        }
					                                       }
				                   };
				var tractTaxRecord1 = new TractTaxRecord
				                      {
					                      BaseTax = 4.0m,
					                      Subjurisdiction = new Subjurisdiction
					                                        {
						                                        SuitName = SubjurisdictionName,
						                                        Entity = new Entity
						                                                 {
							                                                 ContractLongName = EntityName
						                                                 },
						                                        Jurisdiction = jurisdiction
					                                        },
					                      TaxYear = 2003
				                      };
				tractTaxRecord1.CalculatedAmounts.CurrentMonth.TotalDue = 5.0m;
				var tractTaxRecord2 = new TractTaxRecord
				                      {
					                      BaseTax = 5.0m,
					                      Subjurisdiction = new Subjurisdiction
					                                        {
						                                        SuitName = SubjurisdictionName,
						                                        Entity = new Entity
						                                                 {
							                                                 ContractLongName = EntityName
						                                                 },
						                                        Jurisdiction = jurisdiction
					                                        },
					                      TaxYear = 2004
				                      };
				tractTaxRecord2.CalculatedAmounts.CurrentMonth.TotalDue = 5.0m;
				_tractTaxRecords = new List<IConvertibleToTaxRecordDto>
				                   {
					                   tractTaxRecord1,
					                   tractTaxRecord2
				                   };
			}

			[Test][Retry(2)]
			public void Given_a_name()
			{
				Test.Verify(
					with_a_name,
					when_asked_to_convert_tax_records_to_a_tax_record_summary,
					should_use_the_name
					);
			}

			[Test][Retry(2)]
			public void Should_populate_TotalAmountDue_with_the_sum_of_CurrentTotalDue_in_the_TaxRecords_list()
			{
				_expectedTotalAmountDue = 10.0m;
				Test.Verify(
					when_asked_to_convert_tax_records_to_a_tax_record_summary,
					should_get_the_expected_total_amount_due
					);
			}

			[Test][Retry(2)]
			public void Should_populate_YearsDue_with_the_TaxYear_in_the_TaxRecords_list()
			{
				_expectedYearsDue = "2003-2004";
				Test.Verify(
					when_asked_to_convert_tax_records_to_a_tax_record_summary,
					should_get_the_expected_years_due
					);
			}

			private void should_get_the_expected_total_amount_due()
			{
				_result.TotalAmountDue.ShouldBeEqualTo(_expectedTotalAmountDue);
			}

			private void should_get_the_expected_years_due()
			{
				_result.YearsDue.ShouldBeEqualTo(_expectedYearsDue);
			}

			private void should_use_the_name()
			{
				_result.Name.ShouldBeEqualTo(_expectedName);
			}

			private void when_asked_to_convert_tax_records_to_a_tax_record_summary()
			{
				_result = ConvertToPlaintiffTaxRecordSummaryModelForTemplates.Convert(_expectedName, _tractTaxRecords);
			}

			private void with_a_name()
			{
				_expectedName = "Foo";
			}
		}
	}
}