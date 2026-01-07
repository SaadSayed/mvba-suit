using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class ThreePartDateFormatsTests
	{
		[TestFixture]
		public class When_asked_to_generate_a_date
		{
			private string _date;
			private int? _day;
			private string _month;
			private int? _year;

			[SetUp]
			public void BeforeEachTest()
			{
				_day = null;
				_month = null;
				_year = null;
			}

			[Test][Retry(2)]
			public void Given_a_day()
			{
				Test.Static()
					.When(Asked_to_get_date)
					.With(Day)
					.Should(Return_date_with_day_and_placeholder_for_month_and_year)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_day_month_and_year()
			{
				Test.Static()
					.When(Asked_to_get_date)
					.With(Day_Month_and_Year)
					.Should(Return_date_with_day_month_and_year)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_month()
			{
				Test.Static()
					.When(Asked_to_get_date)
					.With(Month)
					.Should(Return_date_with_month_and_placeholder_for_day_and_year)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_year()
			{
				Test.Static()
					.When(Asked_to_get_date)
					.With(Year)
					.Should(Return_date_with_year_and_placeholder_for_day_and_month)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_nothing()
			{
				Test.Static()
					.When(Asked_to_get_date)
					.Should(Return_date_with_placeholder_for_day_and_month_and_year)
					.Verify();
			}

			private void Asked_to_get_date()
			{
				_date = ThreePartDateFormats.GetDate(_day, _month, _year);
			}

			private void Return_date_with_day_and_placeholder_for_month_and_year()
			{
				_date.ShouldBeEqualTo($"{_day.ToString().ToOrdinal()} day of ___________________, ___________");
			}

			private void Return_date_with_day_month_and_year()
			{
				_date.ShouldBeEqualTo($"{_day.ToString().ToOrdinal()} day of {_month}, {_year}");
			}

			private void Return_date_with_month_and_placeholder_for_day_and_year()
			{
				_date.ShouldBeEqualTo($"______ day of {_month}, ___________");
			}

			private void Return_date_with_placeholder_for_day_and_month_and_year()
			{
				_date.ShouldBeEqualTo("______ day of ___________________, ___________");
			}

			private void Return_date_with_year_and_placeholder_for_day_and_month()
			{
				_date.ShouldBeEqualTo($"______ day of ___________________, {_year}");
			}

			private void Day()
			{
				_day = 4;
			}

			private void Day_Month_and_Year()
			{
				Day();
				Month();
				Year();
			}

			private void Month()
			{
				_month = "August";
			}

			private void Year()
			{
				_year = 2010;
			}
		}
	}
}