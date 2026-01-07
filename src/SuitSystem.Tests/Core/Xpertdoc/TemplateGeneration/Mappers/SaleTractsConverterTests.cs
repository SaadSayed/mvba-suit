using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class SaleTractsConverterTests
	{
		[TestFixture]
		public class When_asked_for_the_judgment_through_tax_year
		{
			[Test][Retry(2)]
			public void Given_a_judgment_date_month_of_January_should_return_judgment_year_minus_2()
			{
				DateTime? judgmentDate = new DateTime(2011, 1, 31);
				var result = ConvertToSaleTractModelForTemplatesList.GetJudgmentThroughTaxYear(judgmentDate);
				result.ShouldBeEqualTo("2009");
			}

			[Test][Retry(2)]
			public void Given_a_judgment_date_month_other_than_January_should_return_judgment_year_year_minus_1()
			{
				for (var month = 2; month <= 12; month++)
				{
					DateTime? judgmentDate = new DateTime(2011, month, 1);
					var result = ConvertToSaleTractModelForTemplatesList.GetJudgmentThroughTaxYear(judgmentDate);
					result.ShouldBeEqualTo("2010");
				}
			}

			[Test][Retry(2)]
			public void Given_a_null_judgment_date_should_return_an_empty_string()
			{
				var result = ConvertToSaleTractModelForTemplatesList.GetJudgmentThroughTaxYear(null);
				result.ShouldBeEqualTo("");
			}
		}

		[TestFixture]
		public class When_asked_for_the_post_judgment_tax_year
		{
			[Test][Retry(2)]
			public void Given_a_judgment_date_month_of_January_should_return_judgment_year_minus_1()
			{
				DateTime? judgmentDate = new DateTime(2011, 1, 31);
				var result = ConvertToSaleTractModelForTemplatesList.GetPostJudgmentTaxYear(judgmentDate);
				result.ShouldBeEqualTo("2010");
			}

			[Test][Retry(2)]
			public void Given_a_judgment_date_month_other_than_January_should_return_judgment_year()
			{
				for (var month = 2; month <= 12; month++)
				{
					DateTime? judgmentDate = new DateTime(2011, month, 1);
					var result = ConvertToSaleTractModelForTemplatesList.GetPostJudgmentTaxYear(judgmentDate);
					result.ShouldBeEqualTo("2011");
				}
			}

			[Test][Retry(2)]
			public void Given_a_null_judgment_date_should_return_an_empty_string()
			{
				var result = ConvertToSaleTractModelForTemplatesList.GetPostJudgmentTaxYear(null);
				result.ShouldBeEqualTo("");
			}
		}
	}
}