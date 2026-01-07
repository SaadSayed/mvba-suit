using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

namespace SuitSystem.Tests.Core.Extensions
{
	[UsedImplicitly]
	public class TimeExtensionTests
	{
		[TestFixture]
		public class Given_a_2_digit_time_with_no_colon_separator
		{
			[Test][Retry(2)]
			public void Should_return_time_in_hh_mm_format()
			{
				const string formattedTime = "07";
				var result = formattedTime.GetTime();
				result.Item1.ShouldBeEqualTo(727);
			}
		}

		[TestFixture]
		public class Given_a_3_digit_time_with_no_colon_separator
		{
			[Test][Retry(2)]
			public void Should_return_time_in_hh_mm_format()
			{
				const string formattedTime = "730";
				var result = formattedTime.GetTime();
				result.Item1.ShouldBeEqualTo(450);
			}
		}

		[TestFixture]
		public class Given_a_4_digit_time_with_no_colon_separator
		{
			[Test][Retry(2)]
			public void Should_return_time_in_hh_mm_format()
			{
				const string formattedTime = "1030";
				var result = formattedTime.GetTime();
				result.Item1.ShouldBeEqualTo(630);
			}
		}

		[TestFixture]
		public class Given_a_null_int
		{
			[Test][Retry(2)]
			public void Should_return_empty_string()
			{
				var time = (int?)null;
// ReSharper disable once ExpressionIsAlwaysNull
				var result = time.GetDisplayTime();
				result.ShouldBeEqualTo("");
			}
		}

		[TestFixture]
		public class Given_a_null_string
		{
			[Test][Retry(2)]
			public void Should_return_empty_string()
			{
				string time = null;
// ReSharper disable once ExpressionIsAlwaysNull
				var result = time.GetTime();
				result.Item1.ShouldBeNull();
			}
		}

		[TestFixture]
		public class Given_a_string_3_00_without_am_pm_qualifier
		{
			[Test][Retry(2)]
			public void Should_return_time_in_hh_mm_format()
			{
				const string formattedTime = "03:00";
				var result = formattedTime.GetTime();
				result.Item1.ShouldBeEqualTo(900);
			}
		}

		[TestFixture]
		public class Given_a_string_after_12_noon
		{
			[Test][Retry(2)]
			public void Should_return_time_in_hh_mm_format()
			{
				const string formattedTime = "05:10 P.M.";
				var result = formattedTime.GetTime();
				result.Item1.ShouldBeEqualTo(1030);
			}
		}

		[TestFixture]
		public class Given_a_string_after_12_noon_without_pm_qualifier
		{
			[Test][Retry(2)]
			public void Should_return_time_in_hh_mm_format()
			{
				const string formattedTime = "05:10";
				var result = formattedTime.GetTime();
				result.Item1.ShouldBeEqualTo(310);
			}
		}

		[TestFixture]
		public class Given_a_string_before_12_noon
		{
			[Test][Retry(2)]
			public void Should_return_time_in_hh_mm_format()
			{
				const string formattedTime = "10:40a.m";
				var result = formattedTime.GetTime();
				result.Item1.ShouldBeEqualTo(640);
			}
		}

		[TestFixture]
		public class Given_a_string_of_12_noon
		{
			[Test][Retry(2)]
			public void Should_return_time_in_hh_mm_format()
			{
				const string formattedTime = "12:00 P.M.";
				var result = formattedTime.GetTime();
				result.Item1.ShouldBeEqualTo(720);
			}
		}

		[TestFixture]
		public class Given_a_time_after_12_noon
		{
			[Test][Retry(2)]
			public void Should_return_time_in_hh_mm_format()
			{
				var time = (int?)1030;
				var result = time.GetDisplayTime();
				result.ShouldBeEqualTo("5:10 PM");
			}
		}

		[TestFixture]
		public class Given_a_time_before_12_noon
		{
			[Test][Retry(2)]
			public void Should_return_time_in_hh_mm_format()
			{
				var time = (int?)640;
				var result = time.GetDisplayTime();
				result.ShouldBeEqualTo("10:40 AM");
			}
		}

		[TestFixture]
		public class Given_a_time_of_12_noon
		{
			[Test][Retry(2)]
			public void Should_return_time_in_hh_mm_format()
			{
				var time = (int?)720;
				var result = time.GetDisplayTime();
				result.ShouldBeEqualTo("12:00 PM");
			}
		}

		[TestFixture]
		public class Given_an_invalid_time_format_string
		{
			[Test][Retry(2)]
			public void Should_return_time_in_hh_mm_format()
			{
				const string formattedTime = "03asd:00";
				var notification = formattedTime.GetTime();
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item2.ToString().ShouldBeEqualTo("Not a valid time format!");
			}
		}
	}
}