using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Tests.Core.Extensions
{
	[UsedImplicitly]
	public class Int32ExtensionsTests
	{
		[TestFixture]
		public class When_asked_to_convert_an_integer_to_a_unique_key
		{
			[Test][Retry(2)]
			public void Should_get_the_correct_value_if_the_input_is_0()
			{
				const string expected = "Q";
				const int input = 0;
				var result = input.ToUniqueKey();
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Should_get_the_correct_value_if_the_input_is_the_maximum_single_character_value()
			{
				const string expected = "PZCPN";
				var input = Int32Extensions.Base21Tokens.Length - 1;
				var result = input.ToUniqueKey();
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Should_get_the_correct_value_if_the_input_is_the_minimum_triple_character_value()
			{
				const string expected = "SPRMSMR";
				var input = Int32Extensions.Base21Tokens.Length * Int32Extensions.Base21Tokens.Length + 1;
				var result = input.ToUniqueKey();
				result.ShouldBeEqualTo(expected);
			}
		}

		[TestFixture]
		public class When_asked_to_convert_an_integer_to_base_21
		{
			[Test][Retry(2)]
			public void Should_get_the_correct_value_if_the_input_is_the_maximum_single_character_value()
			{
				const string expected = "M";
				var input = Int32Extensions.Base21Tokens.Length - 1;
				var result = input.ToBase21();
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Should_get_the_correct_value_if_the_input_is_the_minimum_double_character_Value()
			{
				const string expected = "WQ";
				var input = Int32Extensions.Base21Tokens.Length;
				var result = input.ToBase21();
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Should_get_the_correct_value_if_the_input_is_zero()
			{
				const string expected = "Q";
				const int input = 0;
				var result = input.ToBase21();
				result.ShouldBeEqualTo(expected);
			}
		}
	}
}