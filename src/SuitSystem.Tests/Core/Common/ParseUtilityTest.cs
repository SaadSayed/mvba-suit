using System.ComponentModel;
using System.Globalization;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common;

namespace SuitSystem.Tests.Core.Common
{
	public class ParseUtilityTest
	{
		[TestFixture]
		public class When_asked_to_parse_a_string_to_a_ListSortDirection
		{
			[Test][Retry(2)]
			public void Should_return_Ascending_if_no_other_option_takes_precedence()
			{
				const string input = "grub";
				var result = ParseUtility.ParseSortDirection(input);
                Assert.That(result, Is.EqualTo(ListSortDirection.Ascending));
			}

			[Test][Retry(2)]
			public void Should_return_Ascending_if_the_input_is_null()
			{
				const string input = null;
				var result = ParseUtility.ParseSortDirection(input);
                Assert.That(result, Is.EqualTo(ListSortDirection.Ascending));
			}

			[Test][Retry(2)]
			public void Should_return_Descending_if_the_input_is__desc__when_converted_to_lower_case()
			{
				const string input = "DeSc";
				var result = ParseUtility.ParseSortDirection(input);
                Assert.That(result, Is.EqualTo(ListSortDirection.Descending));
			}

			[Test][Retry(2)]
			public void Should_return_Descending_if_the_input_is__descending__when_converted_to_lower_case()
			{
				const string input = "Descending";
				var result = ParseUtility.ParseSortDirection(input);
                Assert.That(result, Is.EqualTo(ListSortDirection.Descending));
			}
		}

		[TestFixture]
		public class When_asked_to_parse_a_string_to_an_integer
		{
			[Test][Retry(2)]
			public void Should_return_null_if_the_input_is_not_an_integer()
			{
				const string input = "ab2%";
				var result = ParseUtility.Parse(input);
				Assert.That(result, Is.Null);
			}

			[Test][Retry(2)]
			public void Should_return_null_if_the_input_is_null()
			{
				const string input = null;
				var result = ParseUtility.Parse(input);
				Assert.That(result, Is.Null);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_negative_integer()
			{
				const string input = "-121";
				var result = ParseUtility.Parse(input);
                Assert.That(result, Is.EqualTo(-121));
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_positive_integer()
			{
				const string input = "121";
				var result = ParseUtility.Parse(input);
                Assert.That(result, Is.EqualTo(121));
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_zero()
			{
				const string input = "0";
				var result = ParseUtility.Parse(input);
                Assert.That(result, Is.EqualTo(0));
			}
		}

		[TestFixture]
		public class When_asked_to_parse_a_string_with_NumberStyle_and_default_value_to_a_decimal_value
		{
			[Test][Retry(2)]
			public void Should_return_null_if_the_input_is_not_a_decimal()
			{
				const string input = "ab2%";
				const decimal defaultValue = 3.25m;
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency, defaultValue);
				result.ShouldBeEqualTo(defaultValue);
			}

			[Test][Retry(2)]
			public void Should_return_the_defaultValue_if_the_input_is_null()
			{
				const string input = null;
				const decimal defaultValue = 3.25m;
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency, defaultValue);
				result.ShouldBeEqualTo(defaultValue);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_negative_decimal()
			{
				const string input = "-121.5";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency, 3.25m);
				result.ShouldBeEqualTo(-121.5m);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_negative_decimal_with_dollar_sign()
			{
				const string input = "$-121.5";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency, 3.25m);
				result.ShouldBeEqualTo(-121.5m);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_negative_integer()
			{
				const string input = "-121";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency, 3.25m);
				result.ShouldBeEqualTo(-121);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_positive_decimal()
			{
				const string input = "121.5";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency, 3.25m);
				result.ShouldBeEqualTo(121.5m);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_positive_decimal_with_dollar_sign()
			{
				const string input = "$121.5";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency, 3.25m);
				result.ShouldBeEqualTo(121.5m);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_positive_integer()
			{
				const string input = "121";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency, 3.25m);
				result.ShouldBeEqualTo(121);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_zero()
			{
				const string input = "0";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency, 3.25m);
				result.ShouldBeEqualTo(0m);
			}
		}

		[TestFixture]
		public class When_asked_to_parse_a_string_with_NumberStyle_to_a_decimal_value
		{
			[Test][Retry(2)]
			public void Should_return_null_if_the_input_is_not_a_decimal()
			{
				const string input = "ab2%";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Should_return_null_if_the_input_is_null()
			{
				const string input = null;
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_negative_decimal()
			{
				const string input = "-121.5";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency);
				result.ShouldBeEqualTo(-121.5m);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_negative_decimal_with_dollar_sign()
			{
				const string input = "$-121.5";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency);
				result.ShouldBeEqualTo(-121.5m);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_negative_integer()
			{
				const string input = "-121";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency);
				result.ShouldBeEqualTo(-121m);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_positive_decimal()
			{
				const string input = "121.5";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency);
				result.ShouldBeEqualTo(121.5m);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_positive_decimal_with_dollar_sign()
			{
				const string input = "$121.5";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency);
				result.ShouldBeEqualTo(121.5m);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_a_positive_integer()
			{
				const string input = "121";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency);
				result.ShouldBeEqualTo(121m);
			}

			[Test][Retry(2)]
			public void Should_return_the_value_if_the_input_is_zero()
			{
				const string input = "0";
				var result = ParseUtility.ParseDecimal(input, NumberStyles.Currency);
				result.ShouldBeEqualTo(0m);
			}
		}
	}
}