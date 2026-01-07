using System.Collections.Generic;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Tests.Core.Common.Xpertdoc.Extensions
{
	public class StringExtensionsTests
	{
		[TestFixture]
		public class When_asked_for_ordinal_of_a_number
		{
			[Test][Retry(2)]
			public void Should_append_the_ordinal_at_the_end_of_the_number()
            {
                Assert.That("24".ToOrdinal(), Is.EqualTo("24th"));
            }
		}

		[TestFixture]
		public class When_asked_to_combine_a_list
		{
			[Test][Retry(2)]
			public void Should_return_empty_string_if_the_list_is_empty()
			{
				var list = new List<string>();
                Assert.That(list.CombineAsEnglishSentence(), Is.EqualTo(""));
			}

			[Test][Retry(2)]
			public void Should_return_the_item_if_the_length_of_the_list_is_equal_to_one()
			{
				var list = new List<string>
					{
						"T1"
					};
                    Assert.That(list.CombineAsEnglishSentence(), Is.EqualTo("T1"));
			}

			[Test][Retry(2)]
			public void Should_use__and__to_join_the_list_of_length_equal_to_two()
			{
				var list = new List<string>
					{
						"T1",
						"T2"
					};
                    Assert.That(list.CombineAsEnglishSentence(), Is.EqualTo("T1 and T2"));
			}

			[Test][Retry(2)]
			public void Should_use_comma_and__and__to_join_the_list_of_length_greater_than_two()
			{
				var list = new List<string>
					{
						"T1",
						"T2",
						"T3"
					};
                    Assert.That(list.CombineAsEnglishSentence(), Is.EqualTo("T1, T2 and T3"));
			}
		}

		[TestFixture]
		public class When_asked_to_combine_a_list_with_given_delimiters
		{
			[Test][Retry(2)]
			public void Should_return_empty_string_if_the_list_is_empty()
			{
				var list = new List<string>();
                Assert.That(list.CombineAsEnglishSentence("; ", "; and "), Is.EqualTo(""));
			}

			[Test][Retry(2)]
			public void Should_return_the_item_if_the_length_of_the_list_is_equal_to_one()
			{
				var list = new List<string>
					{
						"T1"
					};
                Assert.That(list.CombineAsEnglishSentence("; ", "; and "), Is.EqualTo("T1"));
			}

			[Test][Retry(2)]
			public void Should_use__and__to_join_the_list_of_length_equal_to_two()
			{
				var list = new List<string>
					{
						"T1",
						"T2"
					};
                Assert.That(list.CombineAsEnglishSentence("; ", "; and "), Is.EqualTo("T1; and T2"));
			}

			[Test][Retry(2)]
			public void Should_use_comma_and__and__to_join_the_list_of_length_greater_than_two()
			{
				var list = new List<string>
					{
						"T1",
						"T2",
						"T3"
					};
                Assert.That(list.CombineAsEnglishSentence("; ", "; and "), Is.EqualTo("T1; T2; and T3"));
			}
		}

		[TestFixture]
		public class When_asked_to_convert_a_string_to_empty_if_it_does_not_contain_non_zero_digits
		{
			[Test][Retry(2)]
			public void Should_return_empty_if_the_input_contains_no_digits_in_the_range_1_through_9()
			{
				const string input = "... $000.00 pokas";
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_1()
			{
				const string input = "... $001.00 pokas";
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_2()
			{
				const string input = "... $002.00 pokas";
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_3()
			{
				const string input = "... $003.00 pokas";
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_4()
			{
				const string input = "... $004.00 pokas";
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_5()
			{
				const string input = "... $005.00 pokas";
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_6()
			{
				const string input = "... $006.00 pokas";
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_7()
			{
				const string input = "... $007.00 pokas";
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_8()
			{
				const string input = "... $008.00 pokas";
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_9()
			{
				const string input = "... $009.00 pokas";
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input);
			}
		}

		[TestFixture]
		public class When_asked_to_use_a_replacement_string_if_has_zero_dollar_value
		{
			private const string Replacement = "foo";

			[Test][Retry(2)]
			public void Should_return_original__given__1()
			{
				const string input = "1";
				var result = input.IfHasZeroDollarValueUse(Replacement);
				result.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Should_return_original__given__1_00()
			{
				const string input = "1.00";
				var result = input.IfHasZeroDollarValueUse(Replacement);
				result.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Should_return_original__given__dollar_sign_1_00()
			{
				const string input = "$1.00";
				var result = input.IfHasZeroDollarValueUse(Replacement);
				result.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Should_return_replacement_given__0()
			{
				const string input = "0";
				var result = input.IfHasZeroDollarValueUse(Replacement);
				result.ShouldBeEqualTo(Replacement);
			}

			[Test][Retry(2)]
			public void Should_return_replacement_given__0_00()
			{
				const string input = "0.00";
				var result = input.IfHasZeroDollarValueUse(Replacement);
				result.ShouldBeEqualTo(Replacement);
			}

			[Test][Retry(2)]
			public void Should_return_replacement_given__dollar_sign_0_00()
			{
				const string input = "$0.00";
				var result = input.IfHasZeroDollarValueUse(Replacement);
				result.ShouldBeEqualTo(Replacement);
			}
		}

		[TestFixture]
		public class When_asked_to_use_an_alternate_value_if_there_is_no_input
		{
			[Test][Retry(2)]
			public void Should_return_the_input_if_not_null_and_not_empty()
			{
				const string input = "Test";
				var result = input.IfThereIsNoneUse("Dog");
				result.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Should_return_the_replacement_if_the_input_contains_no_visible_content()
			{
				const string input = "\n\t \r";
				const string replacement = "Dog";
				var result = input.IfThereIsNoneUse(replacement);
				result.ShouldBeEqualTo(replacement);
			}

			[Test][Retry(2)]
			public void Should_return_the_replacement_if_the_input_is_null()
			{
				const string input = null;
				const string replacement = "Dog";
				var result = input.IfThereIsNoneUse(replacement);
				result.ShouldBeEqualTo(replacement);
			}

			[Test][Retry(2)]
			public void Should_return_the_replacement_if_the_input_is_the_empty_string()
			{
				var input = string.Empty;
				const string replacement = "Dog";
				var result = input.IfThereIsNoneUse(replacement);
				result.ShouldBeEqualTo(replacement);
			}
		}
	}
}