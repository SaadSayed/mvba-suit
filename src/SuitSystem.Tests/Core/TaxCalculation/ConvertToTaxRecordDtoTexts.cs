using System;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Tests.Core.TaxCalculation
{
	[UsedImplicitly]
	public class ConvertToTaxRecordDtoTexts
	{
		[TestFixture]
		public class When_asked_to_convert_bankruptcy_tax_record_to_tax_record_dto
		{
			private const int CalculationMonth = 1;
			private const int CalculationYear = 2011;
			private const decimal DefaultBaseTax = 123.4m;
			private const string DefaultJurisdictionCode = "L246";
			private const string DefaultSubjurisdictionCode = "000";
			private const int DefaultTaxYear = 2001;
			private static readonly BaseTaxType DefaultBaseTaxType = BaseTaxType.Total;
			private static readonly DateTime DefaultDelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2000);
			private BankruptcyTaxRecord _taxRecord;
			private TaxRecordDto _taxRecordDto;

			private void should_map_the_properties()
			{
				var expectedTaxRecordDto = new TaxRecordDto
                {
                    BankruptcyFileDate = null,
                    BaseTax = DefaultBaseTax,
                    BaseTaxType = DefaultBaseTaxType,
					CurrentDueDate = new DateTime(CalculationYear, CalculationMonth, 1),
					DelinquencyDate = DefaultDelinquencyDate,
					JurisdictionCode = DefaultJurisdictionCode,
                    PropertyType = PropertyAccountType.Real,
					SubjurisdictionCode = DefaultSubjurisdictionCode,
                    TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero,
                    TaxYear = DefaultTaxYear,
					UnderSuit = false,
					UnderBankruptcy = true
				};
				var tester = new MappingTester<TaxRecordDto>();
				var notification = tester.Verify(_taxRecordDto, expectedTaxRecordDto);
				notification.IsValid.ShouldBeTrue(notification.ToString());
			}

			private void that_has_been_populated_from_defaults()
			{
				_taxRecord.BaseTax = DefaultBaseTax;
				_taxRecord.DelinquencyDate = DefaultDelinquencyDate; // Note: How can this ever be null?
				_taxRecord.Subjurisdiction = new Subjurisdiction
				{
					Jurisdiction = NewTestObject.Jurisdiction
					(
						x => x.JurisdictionCode = DefaultJurisdictionCode,
						x => x.BaseTaxType = DefaultBaseTaxType
					),
					SubjurisdictionCode = DefaultSubjurisdictionCode
				};
				_taxRecord.TaxYear = DefaultTaxYear;
				_taxRecord.BankruptcyPropertyAccount = NewTestObject.BankruptcyPropertyAccount();
			}

			private void when_asked_to_convert_to_a_tax_record_dto()
			{
				_taxRecordDto = ConvertToTaxRecordDto.Convert(_taxRecord, new CalculationDate(year: CalculationYear, month: CalculationMonth));
			}

			private void with_a_tax_record()
			{
				_taxRecord = NewTestObject.BankruptcyTaxRecord();
			}

			[Test][Retry(2)]
			public void Given_populated_tax_record_should_map_to_tax_record_dto()
			{
				Test.Verify(
					with_a_tax_record,
					that_has_been_populated_from_defaults,
					when_asked_to_convert_to_a_tax_record_dto,
					should_map_the_properties
				);
			}
		}

		[TestFixture]
		public class When_asked_to_convert_tract_tax_record_to_tax_record_dto
		{
			private const int CalculationMonth = 1;
			private const int CalculationYear = 2011;
			private const decimal DefaultBaseTax = 123.4m;
			private const string DefaultJurisdictionCode = "L246";
			private const string DefaultSubjurisdictionCode = "000";
			private const int DefaultTaxYear = 2001;
			private static readonly BaseTaxType DefaultBaseTaxType = BaseTaxType.Total;
			private static readonly DateTime DefaultDelinquencyDate = new DateTime(2001, 2, 2);
			private TractTaxRecord _taxRecord;
			private TaxRecordDto _taxRecordDto;

			private void should_map_the_properties()
			{
				var expectedTaxRecordDto = new TaxRecordDto
				{
					BaseTaxType = DefaultBaseTaxType,
					CurrentDueDate = new DateTime(CalculationYear, CalculationMonth, 1),
					DelinquencyDate = new DateTime(DefaultDelinquencyDate.Year, DefaultDelinquencyDate.Month, 1), // bugz: 48639
					DisplayDelinquencyDate = DefaultDelinquencyDate,
					BaseTax = DefaultBaseTax,
					JurisdictionCode = DefaultJurisdictionCode,
					SubjurisdictionCode = DefaultSubjurisdictionCode,
					TaxYear = DefaultTaxYear,
					UnderSuit = true,
					TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero
				};
				var tester = new MappingTester<TaxRecordDto>();
				var notification = tester.Verify(_taxRecordDto, expectedTaxRecordDto);
				notification.IsValid.ShouldBeTrue(notification.ToString());
			}

			private void that_has_been_populated_from_defaults()
			{
				_taxRecord.BaseTax = DefaultBaseTax;
				_taxRecord.DelinquencyDate = DefaultDelinquencyDate; // Note: How can this ever be null?
				_taxRecord.Subjurisdiction = new Subjurisdiction
				{
					Jurisdiction = NewTestObject.Jurisdiction
					(
						x => x.JurisdictionCode = DefaultJurisdictionCode,
						x => x.BaseTaxType = DefaultBaseTaxType,
						x => x.TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero
					),
					SubjurisdictionCode = DefaultSubjurisdictionCode
				};
				_taxRecord.TaxYear = DefaultTaxYear;
				_taxRecord.TractPropertyAccount = NewTestObject.TractPropertyAccount();
			}

			private void when_asked_to_convert_to_a_tax_record_dto()
			{
				_taxRecordDto = ConvertToTaxRecordDto.Convert(_taxRecord, true, new CalculationDate(year: CalculationYear, month: CalculationMonth), null);
			}

			private void with_a_tax_record()
			{
				_taxRecord = NewTestObject.TractTaxRecord();
			}

			[Test][Retry(2)]
			public void Given_populated_tax_record_should_map_to_tax_record_dto()
			{
				Test.Verify(
					with_a_tax_record,
					that_has_been_populated_from_defaults,
					when_asked_to_convert_to_a_tax_record_dto,
					should_map_the_properties
				);
			}
		}
	}
}