using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.NamedConstants
{
	[UsedImplicitly]
	public class TaxYearFilterTypeTests
	{
		[TestFixture]
		public class When_asked_if_a_tax_record_IsInFilteredDateRange
		{
			[Test][Retry(2)]
			public void Given_All_and_tax_record_year_is_2015_and_currentYear_is_2016__Should_return_true()
			{
				var type = TaxYearFilterType.All;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2015
				};
				const int currentYear = 2016;
				int? startYear = null;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_All_and_tax_record_year_is_2016_and_currentYear_is_2016__Should_return_true()
			{
				var type = TaxYearFilterType.All;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2016
				};
				const int currentYear = 2016;
				int? startYear = null;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_BetweenYearsInclusive_and_tax_record_year_is_2016_and_startYear_is_2015_and_endYear_is_null__Should_return_true()
			{
				var type = TaxYearFilterType.BetweenYearsInclusive;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2016
				};
				const int currentYear = 0;
				int? startYear = 2015;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_BetweenYearsInclusive_and_tax_record_year_is_2016_and_startYear_is_2016_and_endYear_is_null__Should_return_true()
			{
				var type = TaxYearFilterType.BetweenYearsInclusive;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2016
				};
				const int currentYear = 0;
				int? startYear = 2016;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_BetweenYearsInclusive_and_tax_record_year_is_2016_and_startYear_is_2017_and_endYear_is_null__Should_return_false()
			{
				var type = TaxYearFilterType.BetweenYearsInclusive;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2016
				};
				const int currentYear = 0;
				int? startYear = 2017;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_BetweenYearsInclusive_and_tax_record_year_is_2016_and_startYear_is_null_and_endYear_is_2015__Should_return_false()
			{
				var type = TaxYearFilterType.BetweenYearsInclusive;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2016
				};
				const int currentYear = 0;
				int? startYear = null;
				int? endYear = 2015;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_BetweenYearsInclusive_and_tax_record_year_is_2016_and_startYear_is_null_and_endYear_is_2016__Should_return_true()
			{
				var type = TaxYearFilterType.BetweenYearsInclusive;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2016
				};
				const int currentYear = 0;
				int? startYear = null;
				int? endYear = 2016;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_BetweenYearsInclusive_and_tax_record_year_is_2016_and_startYear_is_null_and_endYear_is_2017__Should_return_true()
			{
				var type = TaxYearFilterType.BetweenYearsInclusive;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2016
				};
				const int currentYear = 0;
				int? startYear = null;
				int? endYear = 2017;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_BetweenYearsInclusive_and_tax_record_year_is_2016_and_startYear_is_null_and_endYear_is_null__Should_return_true()
			{
				var type = TaxYearFilterType.BetweenYearsInclusive;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2016
				};
				const int currentYear = 0;
				int? startYear = null;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_ForCurrentYear_and_tax_record_year_is_2015_and_currentYear_is_2016__Should_return_false()
			{
				var type = TaxYearFilterType.ForCurrentYear;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2015
				};
				const int currentYear = 2016;
				int? startYear = null;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_ForCurrentYear_and_tax_record_year_is_2016_and_currentYear_is_2016__Should_return_true()
			{
				var type = TaxYearFilterType.ForCurrentYear;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2016
				};
				const int currentYear = 2016;
				int? startYear = null;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_PriorToAndIncludingCurrentYear_and_tax_record_year_is_2015_and_currentYear_is_2016__Should_return_true()
			{
				var type = TaxYearFilterType.PriorToAndIncludingCurrentYear;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2015
				};
				const int currentYear = 2016;
				int? startYear = null;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_PriorToAndIncludingCurrentYear_and_tax_record_year_is_2016_and_currentYear_is_2016__Should_return_true()
			{
				var type = TaxYearFilterType.PriorToAndIncludingCurrentYear;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2016
				};
				const int currentYear = 2016;
				int? startYear = null;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_PriorToAndIncludingCurrentYear_and_tax_record_year_is_2017_and_currentYear_is_2016__Should_return_false()
			{
				var type = TaxYearFilterType.PriorToAndIncludingCurrentYear;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2017
				};
				const int currentYear = 2016;
				int? startYear = null;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_PriorToCurrentYear_and_tax_record_year_is_2015_and_currentYear_is_2016__Should_return_true()
			{
				var type = TaxYearFilterType.PriorToCurrentYear;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2015
				};
				const int currentYear = 2016;
				int? startYear = null;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_PriorToCurrentYear_and_tax_record_year_is_2016_and_currentYear_is_2016__Should_return_false()
			{
				var type = TaxYearFilterType.PriorToCurrentYear;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2016
				};
				const int currentYear = 2016;
				int? startYear = null;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_PriorToCurrentYear_and_tax_record_year_is_2017_and_currentYear_is_2016__Should_return_false()
			{
				var type = TaxYearFilterType.PriorToCurrentYear;
				var taxRecord = new TaxRecord
				{
					TaxYear = 2017
				};
				const int currentYear = 2016;
				int? startYear = null;
				int? endYear = null;
				var result = type.IsInFilteredDateRange(taxRecord, currentYear, startYear, endYear);
				result.ShouldBeFalse();
			}
		}
	}
}