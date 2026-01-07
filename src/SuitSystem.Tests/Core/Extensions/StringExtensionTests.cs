using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Tests.Core.Extensions
{
	[UsedImplicitly]
	public class StringExtensionTests
	{
		[TestFixture]
		public class When_asked_to_escape_lucene_specials
		{
			[Test][Retry(2)]
			public void Given_a_string_containing__PLUS__should_escape_the_special()
			{
				Verify("+");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__MINUS__should_escape_the_special()
			{
				Verify("-");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__AMPERSAND__should_escape_the_special()
			{
				Verify("&");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__PIPE__should_escape_the_special()
			{
				Verify("|");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__NOT__should_escape_the_special()
			{
				Verify("!");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__LPAREN__should_escape_the_special()
			{
				Verify("(");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__RPAREN__should_escape_the_special()
			{
				Verify(")");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__L_SQUARE_BRACKET__should_escape_the_special()
			{
				Verify("[");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__R_SQUARE_BRACKET__should_escape_the_special()
			{
				Verify("]");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__L_CURLY_BRACKET__should_escape_the_special()
			{
				Verify("{");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__R_CURLY_BRACKET__should_escape_the_special()
			{
				Verify("}");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__CARET__should_escape_the_special()
			{
				Verify("^");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__DOUBLE_QUOTE__should_escape_the_special()
			{
				Verify("\"");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__TILDE__should_escape_the_special()
			{
				Verify("~");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__HOOK__should_escape_the_special()
			{
				Verify("?");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__COLON__should_escape_the_special()
			{
				Verify(":");
			}

			[Test][Retry(2)]
			public void Given_a_string_containing__BACKSLASH__should_escape_the_special()
			{
				Verify("\\");
			}

			private static void Verify(string special)
			{
				var input = $"abc{special}def";
				var escaped = input.EscapeLuceneSpecials();
				escaped.ShouldBeEqualTo(input.Substring(0, 3) + "\\" + input.Substring(3));
			}
		}

		[TestFixture]
		public class When_asked_to_convert_a_base_21_number_to_a_base_10_number
		{
			[Test][Retry(2)]
			public void Should_get_the_correct_value_for_the_highest_possible_single_digit_number()
			{
				var input = "" + Int32Extensions.Base21Tokens.Last();
				var result = input.ToBase10FromBase21();
				result.ShouldBeEqualTo(Int32Extensions.Base21Tokens.Length - 1);
			}

			[Test][Retry(2)]
			public void Should_get_the_correct_value_for_the_lowest_possible_single_digit_number()
			{
				var input = "" + Int32Extensions.Base21Tokens.First();
				var result = input.ToBase10FromBase21();
				result.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Should_get_the_correct_value_for_the_lowest_possible_two_digit_number()
			{
				var input = "" + Int32Extensions.Base21Tokens.Skip(1).First() + Int32Extensions.Base21Tokens.First();
				var result = input.ToBase10FromBase21();
				result.ShouldBeEqualTo(Int32Extensions.Base21Tokens.Length);
			}
		}

		[TestFixture]
		public class When_asked_to_convert_a_unique_key_to_a_base_10_number
		{
			[Test][Retry(2)]
			public void Given_the_highest_possible_unique_key()
			{
				var input = "".PadRight(Repository.ControlNumberLength, Int32Extensions.Base21Tokens.Last());
				var result = input.ToBase10FromUniqueKey();
				var value = (int)(Math.Pow(Int32Extensions.Base21Tokens.Length, Repository.ControlNumberLength) - 1);
				result.ShouldBeEqualTo(value);
			}

			[Test][Retry(2)]
			public void Given_the_lowest_possible_unique_key()
			{
				var input = "".PadRight(Repository.ControlNumberLength, Int32Extensions.Base21Tokens.First());
				var result = input.ToBase10FromUniqueKey();
				result.ShouldBeEqualTo(0);
			}
		}
	}
}