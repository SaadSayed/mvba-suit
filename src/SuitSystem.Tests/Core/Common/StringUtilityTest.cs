using System;

using NUnit.Framework;

using SuitSystem.Core.Common;

namespace SuitSystem.Tests.Core.Common
{
	public class StringUtilityTest
	{
		[TestFixture]
		public class When_asked_to_NullTrim
		{
			[Test][Retry(2)]
			public void Should_return_null_if_the_input_is_null()
			{
				const string input = null;
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(StringUtility.NullTrim(input), Is.Null);
			}

			[Test][Retry(2)]
			public void Should_return_the_input_trimmed_if_not_null()
			{
				const string input = " Foo ";
                Assert.That(StringUtility.NullTrim(input), Is.EqualTo("Foo"));
			}
		}

		[TestFixture]
		public class When_asked_to_change_a_string_ToCamelCase
		{
			[Test][Retry(2)]
			public void Should_make_the_first_character_lower_case_but_not_change_the_case_of_the_rest()
			{
				const string test = "TEST";
                Assert.That(StringUtility.ToCamelCase(test), Is.EqualTo("tEST"));
			}

			[Test][Retry(2)]
			public void Should_make_the_first_character_lower_case_if_the_string_is_only_one_character_long()
			{
				const string test = "A";
                Assert.That(StringUtility.ToCamelCase(test), Is.EqualTo("a"));
			}

			[Test][Retry(2)]
			public void Should_return_empty_if_the_input_is_empty()
			{
				const string test = "";
                Assert.That(StringUtility.ToCamelCase(test), Is.Empty);
			}

			[Test][Retry(2)]
			public void Should_return_null_if_the_input_is_null()
			{
				const string test = null;
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(StringUtility.ToCamelCase(test), Is.Null);
			}
		}

		[TestFixture]
		public class When_asked_to_change_a_string_ToTitleCase
		{
			[Test][Retry(2)]
			public void Should_make_all_lower_case_if_the_first_character_is_not_a_letter()
			{
				const string test = " abC";
                Assert.That(StringUtility.ToTitleCase(test), Is.EqualTo(" abc"));
			}

			[Test][Retry(2)]
			public void Should_make_the_first_character_upper_case_and_the_rest_lower_case()
			{
				const string test = "TEST";
                Assert.That(StringUtility.ToTitleCase(test), Is.EqualTo("Test"));
			}

			[Test][Retry(2)]
			public void Should_make_the_first_character_upper_case_if_the_string_is_only_one_character_long()
			{
				const string test = "a";
                Assert.That(StringUtility.ToTitleCase(test), Is.EqualTo("A"));
			}

			[Test][Retry(2)]
			public void Should_return_empty_if_the_input_is_empty()
			{
				const string test = "";
                Assert.That(StringUtility.ToTitleCase(test), Is.Empty);
			}

			[Test][Retry(2)]
			public void Should_return_null_if_the_input_is_null()
			{
				const string test = null;
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(StringUtility.ToTitleCase(test), Is.Null);
			}
		}

		[TestFixture]
		public class When_asked_to_convert_Nullable_DateTime_to_ShortDateString
		{
			[Test][Retry(2)]
			public void Should_return_the_ShortDateString_if_input_is_not_null()
			{
				var dateTime = DateTime.Now;
                Assert.That(StringUtility.ToShortDateString(dateTime), Is.EqualTo(dateTime.ToShortDateString()));
			}

			[Test][Retry(2)]
			public void Should_return_the_empty_string_if_input_is_null()
			{
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(StringUtility.ToShortDateString(null), Is.EqualTo(""));
			}
		}

		[TestFixture]
		public class When_asked_to_convert_empty_strings_to_null
		{
			[Test][Retry(2)]
			public void Should_return_null_if_the_input_contains_only_whitespace_and_trimFirst_is_requested()
			{
				const string input = " \r\n\t ";
                Assert.That(StringUtility.EmptyToNull(input, true), Is.Null);
			}

			[Test][Retry(2)]
			public void Should_return_null_if_the_input_is_null()
			{
				const string input = null;
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(StringUtility.EmptyToNull(input, true), Is.Null,"trimmed");
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(StringUtility.EmptyToNull(input, false), Is.Null, "not trimmed");
			}

			[Test][Retry(2)]
			public void Should_return_the_input_if_it_contains_any_non_whitespace()
			{
				const string input = " Foo ";
                Assert.That(StringUtility.EmptyToNull(input, true), Is.EqualTo(input), "trimmed");
                Assert.That(StringUtility.EmptyToNull(input, false), Is.EqualTo(input), "not trimmed");
			}

			[Test][Retry(2)]
			public void Should_return_the_input_if_it_contains_only_whitespace_and_trimFirst_is_not_requested()
			{
				const string input = " \r\n\t ";
                Assert.That(StringUtility.EmptyToNull(input, false), Is.EqualTo(input));
			}
		}

		[TestFixture]
		public class When_asked_to_convert_null_to_empty
		{
			[Test][Retry(2)]
			public void Should_return_an_empty_string_if_the_input_is_null()
			{
				const string input = null;
                Assert.That(StringUtility.NullToEmpty(input), Is.Empty);
			}

			[Test][Retry(2)]
			public void Should_return_the_input_if_not_null()
			{
				const string input = " \r\n\t ";
                Assert.That(StringUtility.NullToEmpty(input), Is.EqualTo(input));
			}
		}
	}
}