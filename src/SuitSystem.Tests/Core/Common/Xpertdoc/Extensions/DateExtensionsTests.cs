using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Tests.Core.Common.Xpertdoc.Extensions
{
	public class DateExtensionsTests
	{
		[TestFixture]
		public class When_asked_for_the_day_in_a_date
		{
			[Test][Retry(2)]
			public void Should_return_the_day_of_the_date()
			{
				DateTime? date = Convert.ToDateTime("08/20/2009");
                Assert.That(date.GetDay(), Is.EqualTo("20"));

				date = Convert.ToDateTime("08/21/2009");
                Assert.That(date.GetDay(), Is.EqualTo("21"));

				date = Convert.ToDateTime("08/22/2009");
                Assert.That(date.GetDay(), Is.EqualTo("22"));

				date = Convert.ToDateTime("08/23/2009");
                Assert.That(date.GetDay(), Is.EqualTo("23"));
			}

			[Test][Retry(2)]
			public void Should_return_the_empty_string_as_day_of_the_date()
			{
				DateTime? date = null;
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(date.GetDay(), Is.EqualTo(""));
			}
		}

		[TestFixture]
		public class When_asked_for_the_month_in_a_date
		{
			[Test][Retry(2)]
			public void Should_return_the_empty_string_as_month_of_the_date()
			{
				DateTime? date = null;
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(date.GetMonth(), Is.EqualTo(""));
			}

			[Test][Retry(2)]
			public void Should_return_the_month_of_the_date()
			{
				DateTime? date = Convert.ToDateTime("08/20/2009");
                Assert.That(date.GetMonth(), Is.EqualTo("August"));

				date = Convert.ToDateTime("01/20/2009");
                Assert.That(date.GetMonth(), Is.EqualTo("January"));
			}
		}

		[TestFixture]
		public class When_asked_for_the_year_in_a_date
		{
			[Test][Retry(2)]
			public void Should_return_the_empty_string_as_year_of_the_date()
			{
				DateTime? date = null;
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(date.GetYear(), Is.EqualTo(""));
			}

			[Test][Retry(2)]
			public void Should_return_the_year_of_the_date()
			{
				DateTime? date = Convert.ToDateTime("08/20/2009");
                Assert.That(date.GetYear(), Is.EqualTo("2009"));
			}
		}

		[TestFixture]
		public class When_asked_to_display_date_as_09_1976
		{
			[Test][Retry(2)]
			public void Should_display_the_date()
			{
				var fileDate = Convert.ToDateTime("4/15/2009");
				fileDate.DisplayAs_09_1976().ShouldBeEqualTo("04/2009");
			}

			[Test][Retry(2)]
			public void Should_display_the_default_filler_format_if_the_date_is_null()
			{
				DateTime? fileDate = null;
				// ReSharper disable once ExpressionIsAlwaysNull
				fileDate.DisplayAs_09_1976().ShouldBeEqualTo(DateExtensions.DefaultDateEmptyString);
			}
		}

		[TestFixture]
		public class When_asked_to_display_date_as_23rd_day_of_September_1976
		{
			[Test][Retry(2)]
			public void Should_display_the_date()
			{
				DateTime? fileDate = Convert.ToDateTime("4/5/2009");
                Assert.That(fileDate.DisplayAs_23rd_day_of_September_1976(), Is.EqualTo("5th day of April, 2009"));
			}

			[Test][Retry(2)]
			public void Should_display_the_default_filler_format_if_the_date_is_null()
			{
				DateTime? fileDate = null;
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(fileDate.DisplayAs_23rd_day_of_September_1976(), Is.EqualTo(DateExtensions.DefaultDateEmptyString));
			}
		}

		[TestFixture]
		public class When_asked_to_display_date_as_9_23_1976
		{
			[Test][Retry(2)]
			public void Should_display_the_date()
			{
				DateTime? fileDate = Convert.ToDateTime("4/15/2009");
                Assert.That(fileDate.DisplayAs_9_23_1976(), Is.EqualTo("4/15/2009"));
			}

			[Test][Retry(2)]
			public void Should_display_the_default_filler_format_if_the_date_is_null()
			{
				DateTime? fileDate = null;
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(fileDate.DisplayAs_9_23_1976(), Is.EqualTo(DateExtensions.DefaultDateEmptyString));
			}
		}

		[TestFixture]
		public class When_asked_to_display_date_as_Monday_September_23_1976
		{
			[Test][Retry(2)]
			public void Should_display_the_date()
			{
				DateTime? fileDate = Convert.ToDateTime("4/15/2009");
                Assert.That(fileDate.DisplayAs_Monday_September_23_1976(), Is.EqualTo("Wednesday, April 15, 2009"));
			}

			[Test][Retry(2)]
			public void Should_display_the_default_filler_format_if_the_date_is_null()
			{
				DateTime? fileDate = null;
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(fileDate.DisplayAs_Monday_September_23_1976(), Is.EqualTo(DateExtensions.DefaultDateEmptyString));
			}
		}

		[TestFixture]
		public class When_asked_to_display_date_as_September_23_1976
		{
			[Test][Retry(2)]
			public void Should_display_the_date()
			{
				DateTime? fileDate = Convert.ToDateTime("4/15/2009");
                Assert.That(fileDate.DisplayAs_September_23_1976(), Is.EqualTo("April 15, 2009"));
			}

			[Test][Retry(2)]
			public void Should_display_the_default_filler_format_if_the_date_is_null()
			{
				DateTime? fileDate = null;
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(fileDate.DisplayAs_September_23_1976(), Is.EqualTo(DateExtensions.DefaultDateEmptyString));
			}
		}

        [TestFixture]
        public class When_asked_to_GetTotalMonthsBetween
        {
            [Test][Retry(2)]
            public void Given_same_year_and_same_month_and_higher_day__should_return_0()
            {
                var startDate = new DateTime(2022, 1, 1);
                foreach (var day in Enumerable.Range(2, 30))
                {
                    var endDate = new DateTime(2022, 1, day);

                    var result = startDate.GetTotalMonthsBetween(endDate);
                    result.ShouldBeEqualTo(0);
                }
            }

            [Test][Retry(2)]
            public void Given_same_year_different_month_and_same_day__should_return_correct_result()
            {
                var startDate = new DateTime(2022, 1, 1);
                foreach (var i in Enumerable.Range(1, 11))
                {
                    var endDate = new DateTime(2022, startDate.Month + i, 1);

                    var result = startDate.GetTotalMonthsBetween(endDate);

                    result.ShouldBeEqualTo(i);
                }
            }

            [Test][Retry(2)]
            public void Given_same_year_different_month_and_lower_day__should_return_correct_result()
            {
                var startDate = new DateTime(2022, 1, 2); // day 2
                foreach (var i in Enumerable.Range(1, 11))
                {
                    var endDate = new DateTime(2022, startDate.Month + i, 1); // day 1

                    var result = startDate.GetTotalMonthsBetween(endDate);

                    result.ShouldBeEqualTo(i - 1); // b/c lower day value
                }
            }

            [Test][Retry(2)]
            public void Given_different_year_same_month_and_same_day__should_return_correct_result()
            {
                var startDate = new DateTime(2022, 1, 1);
                foreach (var i in Enumerable.Range(1, 5))
                {
                    var endDate = new DateTime(startDate.Year + i, 1, 1);

                    var result = startDate.GetTotalMonthsBetween(endDate);

                    result.ShouldBeEqualTo(i * 12);
                }
            }
            
            [Test][Retry(2)]
            public void Given_different_year_and_different_month_and_same_day__should_return_correct_result()
            {
                var startDate = new DateTime(2021, 1, 1);
                var endDate = new DateTime(2023, 5, 1);

                var result = startDate.GetTotalMonthsBetween(endDate);
                result.ShouldBeEqualTo(28);
            }

            [Test][Retry(2)]
            public void Given_different_year_different_month_and_lower_day_number__should_return_correct_result()
            {
                var startDate = new DateTime(2022, 1, 15);
                var endDate = new DateTime(2023, 2, 14);

                var result = startDate.GetTotalMonthsBetween(endDate);
                result.ShouldBeEqualTo(12);
            }

            [Test][Retry(2)]
            public void Given_end_date_before_start_date__should_throw()
            {
                var startDate = new DateTime(2022, 1, 1);
                var endDate = new DateTime(2021, 12, 31);

                Assert.Throws<ArgumentException>(() => startDate.GetTotalMonthsBetween(endDate));
            }
        }
	}
}