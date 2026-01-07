using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[UsedImplicitly]
	public class WriteMassMailReportOptionsFileTests
	{
		[TestFixture]
		public class When_asked_to_GetConnector
		{
			// ReSharper disable SuggestBaseTypeForParameter
			private static string ResultFor(MustMustNotMay currentYearRequirement, MustMustNotMay priorYearRequirement)
			// ReSharper enable SuggestBaseTypeForParameter
			{
				var substantialListQueryModel = new SubstantialListQueryModel();
				var ravenWorkOrder = new RavenWorkOrder
				{
					CurrentYearRequirement = currentYearRequirement.Key,
					PriorYearRequirement = priorYearRequirement.Key,
					CurrentYear = 2017,
					SpecificYearSelection = true
				};
				ConvertToSubstantialListQueryModel.SetMustAndCannotOweValues(substantialListQueryModel, ravenWorkOrder);
				return WriteMassMailReportOptionsFile.GetConnector(substantialListQueryModel.MustOweIn, substantialListQueryModel.CannotOweIn, substantialListQueryModel.MustOweTaxesBefore, substantialListQueryModel.CannotOweAnyTaxesBefore);
			}

			[Test][Retry(2)]
			public void Given__may__may__should_return__and()
			{
				ResultFor(MustMustNotMay.May, MustMustNotMay.May).ShouldBeEqualTo("and");
			}

			[Test][Retry(2)]
			public void Given__may__must__should_return__but()
			{
				ResultFor(MustMustNotMay.May, MustMustNotMay.Must).ShouldBeEqualTo("but");
			}

			[Test][Retry(2)]
			// ReSharper disable once IdentifierTypo
			public void Given__may__mustnot__should_return__but()
			{
				ResultFor(MustMustNotMay.May, MustMustNotMay.MustNot).ShouldBeEqualTo("but");
			}

			[Test][Retry(2)]
			public void Given__must__may__should_return__and()
			{
				ResultFor(MustMustNotMay.Must, MustMustNotMay.May).ShouldBeEqualTo("and");
			}

			[Test][Retry(2)]
			public void Given__must__must__should_return__and()
			{
				ResultFor(MustMustNotMay.Must, MustMustNotMay.Must).ShouldBeEqualTo("and");
			}

			[Test][Retry(2)]
			// ReSharper disable once IdentifierTypo
			public void Given__must__mustnot__should_return__and()
			{
				ResultFor(MustMustNotMay.Must, MustMustNotMay.MustNot).ShouldBeEqualTo("and");
			}

			[Test][Retry(2)]
			// ReSharper disable once IdentifierTypo
			public void Given__mustnot__may__should_return__but()
			{
				ResultFor(MustMustNotMay.MustNot, MustMustNotMay.May).ShouldBeEqualTo("but");
			}

			[Test][Retry(2)]
			// ReSharper disable once IdentifierTypo
			public void Given__mustnot__must__should_return__and()
			{
				ResultFor(MustMustNotMay.MustNot, MustMustNotMay.Must).ShouldBeEqualTo("and");
			}
		}

		[TestFixture]
		public class When_asked_to_GetSpecificYearOptionText
		{
			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesBefore_is_2016_and_CurrentYear_is_2017_and_TaxRecordFilterType_is_ForCurrentYear__should_return_expected_string()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = null,
					CannotOweIn = null,
					MustOweTaxesBefore = null,
					CannotOweAnyTaxesBefore = 2016,
					CurrentYear = 2017,
					TaxRecordFilterType = TaxYearFilterType.ForCurrentYear
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("May owe in 2017 but must not owe in prior years.\r\nInclude only tax records for 2017.\r\n");
			}

			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesBefore_is_2016_and_CurrentYear_is_2017_and_TaxRecordFilterType_is_PriorToAndIncludingCurrentYear__should_return_expected_string()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = null,
					CannotOweIn = null,
					MustOweTaxesBefore = null,
					CannotOweAnyTaxesBefore = 2016,
					CurrentYear = 2017,
					TaxRecordFilterType = TaxYearFilterType.PriorToAndIncludingCurrentYear
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("May owe in 2017 but must not owe in prior years.\r\nInclude only tax records prior to and including 2017.\r\n");
			}

			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesBefore_is_2017_and_CurrentYear_is_2017__should_return_expected_string()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = null,
					CannotOweIn = null,
					MustOweTaxesBefore = null,
					CannotOweAnyTaxesBefore = 2017,
					CurrentYear = 2017
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("May owe in 2017 but must not owe in prior years.\r\nInclude all tax records.\r\n");
			}

			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesBefore_is_2017_and_CurrentYear_is_2017_and_TaxRecordFilterType_is_PriorToCurrentYear__should_return_expected_string()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = null,
					CannotOweIn = null,
					MustOweTaxesBefore = null,
					CannotOweAnyTaxesBefore = 2017,
					CurrentYear = 2017,
					TaxRecordFilterType = TaxYearFilterType.PriorToCurrentYear
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("May owe in 2017 but must not owe in prior years.\r\nInclude only tax records prior to 2017.\r\n");
			}

			[Test][Retry(2)]
			public void Given_CannotOweIn_is_2010_and_CannotOweAnyTaxesBefore_is_2017_and_CurrentYear_is_2017__should_return_expected_string()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = null,
					CannotOweIn = 2010,
					MustOweTaxesBefore = null,
					CannotOweAnyTaxesBefore = 2017,
					CurrentYear = 2017
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("Must not owe in 2017 and must not owe in prior years.\r\nInclude all tax records.\r\n");
			}

			[Test][Retry(2)]
			public void Given_CannotOweIn_is_2016_and_CurrentYear_is_2016__should_return_expected_string()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = null,
					CannotOweIn = 2016,
					MustOweTaxesBefore = null,
					CannotOweAnyTaxesBefore = null,
					CurrentYear = 2016,
					TaxRecordFilterType = null,
					YearRangeFrom = null
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("Must not owe in 2016 but may owe in prior years.\r\nInclude all tax records.\r\n");
			}

			[Test][Retry(2)]
			public void Given_CannotOweIn_is_2016_and_MustOweTaxesBefore_is_2016_and_CannotOweAnyTaxesBefore_is_2017_and_CurrentYear_is_2016_and_TaxRecordFilterType_is_BetweenYearsInclusive_and_YearRangeFrom_is_2016__should_return_expected_string()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = null,
					CannotOweIn = 2016,
					MustOweTaxesBefore = 2016,
					CannotOweAnyTaxesBefore = 2017,
					CurrentYear = 2016,
					TaxRecordFilterType = null,
					YearRangeFrom = null
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("Must not owe in 2016 and must owe in prior years.\r\nInclude all tax records.\r\n");
			}

			[Test][Retry(2)]
			public void Given_MustOweIn_is_2016_and_CannotOweAnyTaxesBefore_is_2017_and_CurrentYear_is_2017__should_return_expected_string()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = 2016,
					CannotOweIn = null,
					MustOweTaxesBefore = null,
					CannotOweAnyTaxesBefore = 2017,
					CurrentYear = 2017,
					TaxRecordFilterType = null,
					YearRangeFrom = null
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("Must owe in 2017 and must not owe in prior years.\r\nInclude all tax records.\r\n");
			}

			[Test][Retry(2)]
			public void Given_MustOweIn_is_null_and_CannotOweIn_is_null_and_MustOweTaxesBefore_is_null_and_CannotOweAnyTaxesBefore_is_null_and_TaxRecordFilterType_is_All__should_return__No_specific_year_selection()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = null,
					CannotOweIn = null,
					MustOweTaxesBefore = null,
					CannotOweAnyTaxesBefore = null,
					TaxRecordFilterType = TaxYearFilterType.All
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("Include all tax records.");
			}

			[Test][Retry(2)]
			public void Given_MustOweTaxesBefore_is_2010_and_CurrentYear_is_2017_and_TaxRecordFilterType_is_BetweenYearsInclusive_and_YearRangeFrom_is_2016__should_return_expected_string()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = null,
					CannotOweIn = null,
					MustOweTaxesBefore = 2010,
					CannotOweAnyTaxesBefore = null,
					CurrentYear = 2017,
					TaxRecordFilterType = TaxYearFilterType.BetweenYearsInclusive,
					YearRangeFrom = 2016
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("May owe in 2017 but must owe in prior years.\r\nInclude only tax records from 2016.\r\n");
			}

			[Test][Retry(2)]
			public void Given_MustOweTaxesBefore_is_2010_and_CurrentYear_is_2017_and_TaxRecordFilterType_is_BetweenYearsInclusive_and_YearRangeTo_is_2014__should_return_expected_string()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = null,
					CannotOweIn = null,
					MustOweTaxesBefore = 2010,
					CannotOweAnyTaxesBefore = null,
					CurrentYear = 2017,
					TaxRecordFilterType = TaxYearFilterType.BetweenYearsInclusive,
					YearRangeTo = 2014
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("May owe in 2017 but must owe in prior years.\r\nInclude only tax records to 2014.\r\n");
			}

			[Test][Retry(2)]
			public void Given_MustOweTaxesBefore_is_2016_and_CannotOweAnyTaxesBefore_is_2017_and_CurrentYear_is_2017__should_return_expected_string()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = null,
					CannotOweIn = null,
					MustOweTaxesBefore = 2016,
					CannotOweAnyTaxesBefore = 2017,
					CurrentYear = 2017
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("May owe in 2017 but must owe in prior years.\r\nInclude all tax records.\r\n");
			}

			[Test][Retry(2)]
			public void Given_MustOweTaxesBefore_is_2016_and_CurrentYear_is_2017_and_TaxRecordFilterType_is_BetweenYearsInclusive__should_return_expected_string()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = null,
					CannotOweIn = null,
					MustOweTaxesBefore = 2016,
					CannotOweAnyTaxesBefore = null,
					CurrentYear = 2017,
					TaxRecordFilterType = TaxYearFilterType.BetweenYearsInclusive
				};
				var result = WriteMassMailReportOptionsFile.GetSpecificYearOptionText(queryModel);
				result.ShouldBeEqualTo("May owe in 2017 but must owe in prior years.\r\nInclude only tax records.\r\n");
			}
		}
	}
}