using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Tests.Core.Common.Xpertdoc.Extensions
{
	[UsedImplicitly]
	public class NumberExtensionsTests
	{
		[TestFixture]
		public class When_asked_for_ordinal_of_a_number
		{
			[Test][Retry(2)]
			public void Given_a_number_ending_with_0()
			{
				0.ToOrdinal().ShouldBeEqualTo("0th");
				400.ToOrdinal().ShouldBeEqualTo("400th");
			}

			[Test][Retry(2)]
			public void Given_a_number_ending_with_11()
			{
				11.ToOrdinal().ShouldBeEqualTo("11th");
				211.ToOrdinal().ShouldBeEqualTo("211th");
			}

			[Test][Retry(2)]
			public void Given_a_number_ending_with_12()
			{
				12.ToOrdinal().ShouldBeEqualTo("12th");
				212.ToOrdinal().ShouldBeEqualTo("212th");
			}

			[Test][Retry(2)]
			public void Given_a_number_ending_with_13()
			{
				13.ToOrdinal().ShouldBeEqualTo("13th");
				313.ToOrdinal().ShouldBeEqualTo("313th");
			}

			[Test][Retry(2)]
			public void Given_a_number_ending_with_1_that_does_not_end_with_11()
			{
				1.ToOrdinal().ShouldBeEqualTo("1st");
				41.ToOrdinal().ShouldBeEqualTo("41st");
			}

			[Test][Retry(2)]
			public void Given_a_number_ending_with_2_that_does_not_end_with_12()
			{
				2.ToOrdinal().ShouldBeEqualTo("2nd");
				42.ToOrdinal().ShouldBeEqualTo("42nd");
			}

			[Test][Retry(2)]
			public void Given_a_number_ending_with_3_that_does_not_end_with_13()
			{
				3.ToOrdinal().ShouldBeEqualTo("3rd");
				43.ToOrdinal().ShouldBeEqualTo("43rd");
			}

			[Test][Retry(2)]
			public void Given_a_number_ending_with_4()
			{
				4.ToOrdinal().ShouldBeEqualTo("4th");
				404.ToOrdinal().ShouldBeEqualTo("404th");
			}

			[Test][Retry(2)]
			public void Given_a_number_ending_with_5()
			{
				5.ToOrdinal().ShouldBeEqualTo("5th");
				505.ToOrdinal().ShouldBeEqualTo("505th");
			}

			[Test][Retry(2)]
			public void Given_a_number_ending_with_6()
			{
				6.ToOrdinal().ShouldBeEqualTo("6th");
				606.ToOrdinal().ShouldBeEqualTo("606th");
			}

			[Test][Retry(2)]
			public void Given_a_number_ending_with_7()
			{
				7.ToOrdinal().ShouldBeEqualTo("7th");
				707.ToOrdinal().ShouldBeEqualTo("707th");
			}

			[Test][Retry(2)]
			public void Given_a_number_ending_with_8()
			{
				8.ToOrdinal().ShouldBeEqualTo("8th");
				808.ToOrdinal().ShouldBeEqualTo("808th");
			}

			[Test][Retry(2)]
			public void Given_a_number_ending_with_9()
			{
				9.ToOrdinal().ShouldBeEqualTo("9th");
				909.ToOrdinal().ShouldBeEqualTo("909th");
			}
		}

		[TestFixture]
		public class When_asked_for_ordinal_text
		{
			[Test][Retry(2)]
			public void Should_return_the_word_another_for_any_number_above_10()
			{
				11.ToOrdinalText().ShouldBeEqualTo("Another");
			}

			[Test][Retry(2)]
			public void Should_return_the_word_representation_of_the_number_for_a_number_below_10()
			{
				7.ToOrdinalText().ShouldBeEqualTo("Seventh");
				1.ToOrdinalText().ShouldBeEqualTo("First");
			}
		}

		[TestFixture]
		public class When_asked_to_Round_up_to_nearest_penny
		{
			[Test][Retry(2)]
			public void Should_round_the_value_up_to_the_nearest_penny_given_difference_less_than_a_penny()
			{
				var result = 5.010001m.RoundUpToNearestPenny();
				result.ShouldBeEqualTo(5.02m);
			}

			[Test][Retry(2)]
			public void Should_round_the_value_up_to_the_nearest_penny_given_value_near_but_greater_than_midpoint()
			{
				var result = 5.5000001m.RoundUpToNearestPenny();
				result.ShouldBeEqualTo(5.51m);
			}

			[Test][Retry(2)]
			public void Should_round_the_value_up_to_the_nearest_penny_given_value_near_but_less_than_midpoint()
			{
				var result = 5.499999m.RoundUpToNearestPenny();
				result.ShouldBeEqualTo(5.50m);
			}
		}

		[TestFixture]
		public class When_asked_to_convert_an_integer_to_empty_if_it_does_not_contain_non_zero_digits
		{
			[Test][Retry(2)]
			public void Should_return_empty_if_the_input_contains_no_digits_in_the_range_1_through_9()
			{
				const int input = 0;
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_1()
			{
				const int input = 10;
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input.ToString());
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_2()
			{
				const int input = 200;
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input.ToString());
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_3()
			{
				const int input = 3000;
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input.ToString());
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_4()
			{
				const int input = 40000;
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input.ToString());
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_5()
			{
				const int input = 500000;
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input.ToString());
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_6()
			{
				const int input = 6000000;
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input.ToString());
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_7()
			{
				const int input = 70000000;
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input.ToString());
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_8()
			{
				const int input = 800000000;
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input.ToString());
			}

			[Test][Retry(2)]
			public void Should_return_the_original_value_if_it_contains_a_9()
			{
				const int input = 900000000;
				var result = input.ToEmptyIfDoesNotContainNonZeroDigits();
				result.ShouldBeEqualTo(input.ToString());
			}
		}

		[TestFixture]
		public class When_asked_to_format_a_decimal_value_as_a_dollar_value
		{
			[Test][Retry(2)]
			public void Should_return_a_value_that_contains_comma_separating_groups_of_thousands()
			{
				const decimal input = 123456789.78m;
				var result = input.FormatAsDollarValue();
				result.ShouldBeEqualTo("$123,456,789.78");
			}

			[Test][Retry(2)]
			public void Should_return_a_value_that_starts_with_a_dollar_sign()
			{
				const decimal input = 123m;
				var result = input.FormatAsDollarValue();
				result.ShouldBeEqualTo("$123.00");
			}
		}

		[TestFixture]
		public class When_asked_to_format_a_decimal_value_as_a_two_digit_decimal_value
		{
			[Test][Retry(2)]
			public void Should_return_a_value_that_contains_comma_separating_groups_of_thousands()
			{
				const decimal input = 123456789.78m;
				var result = input.FormatAsTwoDigitDecimalValue();
				result.ShouldBeEqualTo("123,456,789.78");
			}
		}

		[TestFixture]
		public class When_asked_to_format_a_decimal_value_as_a_verbal_dollar_value
		{
			[Test][Retry(2)]
			public void Given_100000_should_return__one_hundred_thousand_and_00_slash_100s_dollars()
			{
				const decimal input = 100000.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("ONE HUNDRED THOUSAND AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_a_value_larger_than_Int32_max_and_smaller_than_Int64_max__should_convert_the_number()
			{
				const decimal input = 640168802362653885m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("SIX HUNDRED FORTY QUADRILLION ONE HUNDRED SIXTY-EIGHT TRILLION EIGHT HUNDRED TWO BILLION THREE HUNDRED SIXTY-TWO MILLION SIX HUNDRED FIFTY-THREE THOUSAND EIGHT HUNDRED EIGHTY-FIVE AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_a_value_larger_than_Int64_max__should_convert_the_number()
			{
				const decimal input = 9223372036854775808m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("NINE QUINTILLION TWO HUNDRED TWENTY-THREE QUADRILLION THREE HUNDRED SEVENTY-TWO TRILLION THIRTY-SIX BILLION EIGHT HUNDRED FIFTY-FOUR MILLION SEVEN HUNDRED SEVENTY-FIVE THOUSAND EIGHT HUNDRED EIGHT AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_10000_should_return__ten_thousand_and_00_slash_100s_dollars()
			{
				const decimal input = 10000.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("TEN THOUSAND AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_1000_should_return__one_thousand_and_00_slash_100s_dollars()
			{
				const decimal input = 1000.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("ONE THOUSAND AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_100_should_return__one_hundred_and_00_slash_100s_dollars()
			{
				const decimal input = 100.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("ONE HUNDRED AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_101_should_return__one_hundred_one_and_00_slash_100s_dollars()
			{
				const decimal input = 101.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("ONE HUNDRED ONE AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_10_should_return__ten_and_00_slash_100s_dollars()
			{
				const decimal input = 10.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("TEN AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_110_should_return__one_hundred_ten_and_00_slash_100s_dollars()
			{
				const decimal input = 110.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("ONE HUNDRED TEN AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_113_should_return__one_hundred_thirteen_and_00_slash_100s_dollars()
			{
				const decimal input = 113.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("ONE HUNDRED THIRTEEN AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_11_should_return__eleven_and_00_slash_100s_dollars()
			{
				const decimal input = 11.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("ELEVEN AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_123456_78_should_return__one_hundred_twenty_three_thousand_four_hundred_fifty_six__and_78_slash_100s_dollars()
			{
				const decimal input = 123456.78m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("ONE HUNDRED TWENTY-THREE THOUSAND FOUR HUNDRED FIFTY-SIX AND 78/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_12_should_return__twelve_and_00_slash_100s_dollars()
			{
				const decimal input = 12.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("TWELVE AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_13_should_return__thirteen_and_00_slash_100s_dollars()
			{
				const decimal input = 13.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("THIRTEEN AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_14_should_return__fourteen_and_00_slash_100s_dollars()
			{
				const decimal input = 14.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("FOURTEEN AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_15_should_return__fifteen_and_00_slash_100s_dollars()
			{
				const decimal input = 15.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("FIFTEEN AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_16_should_return__sixteen_and_00_slash_100s_dollars()
			{
				const decimal input = 16.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("SIXTEEN AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_17_should_return__seventeen_and_00_slash_100s_dollars()
			{
				const decimal input = 17.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("SEVENTEEN AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_18_should_return__eighteen_and_00_slash_100s_dollars()
			{
				const decimal input = 18.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("EIGHTEEN AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_19_should_return__nineteen_and_00_slash_100s_dollars()
			{
				const decimal input = 19.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("NINETEEN AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_1_should_return__one_and_00_slash_100s_dollar()
			{
				const decimal input = 1.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("ONE AND 00/100s Dollar");
			}

			[Test][Retry(2)]
			public void Given_20_should_return__twenty_and_00_slash_100s_dollars()
			{
				const decimal input = 20.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("TWENTY AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_21_should_return__twenty_one_and_00_slash_100s_dollars()
			{
				const decimal input = 21.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("TWENTY-ONE AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_2_should_return__two_and_00_slash_100s_dollars()
			{
				const decimal input = 2.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("TWO AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_30_should_return__thirty_and_00_slash_100s_dollars()
			{
				const decimal input = 30.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("THIRTY AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_40_should_return__forty_and_00_slash_100s_dollars()
			{
				const decimal input = 40.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("FORTY AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_50_should_return__fifty_and_00_slash_100s_dollars()
			{
				const decimal input = 50.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("FIFTY AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_60_should_return__sixty_and_00_slash_100s_dollars()
			{
				const decimal input = 60.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("SIXTY AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_70_should_return__seventy_and_00_slash_100s_dollars()
			{
				const decimal input = 70.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("SEVENTY AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_80_should_return__eighty_and_00_slash_100s_dollars()
			{
				const decimal input = 80.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("EIGHTY AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_90_should_return__ninety_and_00_slash_100s_dollars()
			{
				const decimal input = 90.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("NINETY AND 00/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_negative_1_should_return__minus_one_and_00_slash_100s_dollar()
			{
				const decimal input = -1.00m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("MINUS ONE AND 00/100s Dollar");
			}

			[Test][Retry(2)]
			public void Given_point_01_should_return__zero_and_01_slash_100s_dollars()
			{
				const decimal input = .01m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("ZERO AND 01/100s Dollars");
			}

			[Test][Retry(2)]
			public void Given_point_12_should_return__zero_and_12_slash_100s_dollars()
			{
				const decimal input = .12m;
				var result = input.FormatAsVerbalDollarValue();
				result.ShouldBeEqualTo("ZERO AND 12/100s Dollars");
			}
		}

		[TestFixture]
		public class When_asked_to_format_a_nullable_decimal_value_as_a_dollar_value
		{
			[Test][Retry(2)]
			public void Should_return_a_value_that_contains_comma_separating_groups_of_thousands()
			{
				decimal? input = 123456789.78m;
				var result = input.FormatAsDollarValue();
				result.ShouldBeEqualTo("$123,456,789.78");
			}

			[Test][Retry(2)]
			public void Should_return_a_value_that_starts_with_a_dollar_sign()
			{
				decimal? input = 123m;
				var result = input.FormatAsDollarValue();
				result.ShouldBeEqualTo("$123.00");
			}

			[Test][Retry(2)]
			public void Should_return_an_empty_value_if_the_input_is_null()
			{
				decimal? input = null;
// ReSharper disable ConditionIsAlwaysTrueOrFalse
				// ReSharper disable once ExpressionIsAlwaysNull
				var result = input.FormatAsDollarValue();
// ReSharper restore ConditionIsAlwaysTrueOrFalse
				result.ShouldBeEqualTo("");
			}
		}
	}
}