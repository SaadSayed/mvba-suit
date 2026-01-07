using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Pacer;

namespace SuitSystem.Tests.Core
{
	[UsedImplicitly]
	public class PacerDataPhoneParserTests
	{
		[TestFixture]
		public class Given_214_DASH_767_DASH_8967
		{
			[Test][Retry(2)]
			public void Should_correctly_parse_the_phone_number()
			{
				const string input = "214-767-8967 ";
				var result = ParsePacerDataPhone.Parse(input);
				result.ToString().ShouldBeEqualTo("(214) 767-8967");
			}
		}

		[TestFixture]
		public class Given_214_DOT_767_DOT_8967
		{
			[Test][Retry(2)]
			public void Should_correctly_parse_the_phone_number()
			{
				const string input = "214.767.8967 ";
				var result = ParsePacerDataPhone.Parse(input);
				result.ToString().ShouldBeEqualTo("(214) 767-8967");
			}
		}

		[TestFixture]
		public class Given_302_SPACE_651_DASH_7700
		{
			[Test][Retry(2)]
			public void Should_correctly_parse_the_phone_number()
			{
				const string input = "302 651-7700";
				var result = ParsePacerDataPhone.Parse(input);
				result.ToString().ShouldBeEqualTo("(302) 651-7700");
			}
		}

		[TestFixture]
		public class Given_NULL
		{
			[Test][Retry(2)]
			public void Should_return_empty()
			{
				const string input = null;
				var result = ParsePacerDataPhone.Parse(input);
				result.Number.ShouldBeEqualTo("");
			}
		}

		[TestFixture]
		public class Given_PAREN_214_PAREN_942_DASH_5502
		{
			[Test][Retry(2)]
			public void Should_correctly_parse_the_phone_number()
			{
				const string input = "(214)942-5502";
				var result = ParsePacerDataPhone.Parse(input);
				result.ToString().ShouldBeEqualTo("(214) 942-5502");
			}
		}

		[TestFixture]
		public class Given_PAREN_402_PAREN_SPACE_223_DASH_4071
		{
			[Test][Retry(2)]
			public void Should_correctly_parse_the_phone_number()
			{
				const string input = "(402) 223-4017";
				var result = ParsePacerDataPhone.Parse(input);
				result.ToString().ShouldBeEqualTo("(402) 223-4017");
			}
		}

		[TestFixture]
		public class Given_WHITESPACE_214_DASH_767_DASH_8967_WHITESPACE
		{
			[Test][Retry(2)]
			public void Should_correctly_parse_the_phone_number()
			{
				const string input = "	214-767-8967 	  	  ";
				var result = ParsePacerDataPhone.Parse(input);
				result.ToString().ShouldBeEqualTo("(214) 767-8967");
			}
		}
	}
}