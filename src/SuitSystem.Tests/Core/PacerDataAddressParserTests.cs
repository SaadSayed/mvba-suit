using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Pacer;

namespace SuitSystem.Tests.Core
{
	[UsedImplicitly]
	public class PacerDataAddressParserTests
	{
		[TestFixture]
		public class Given_an_address_with_mixed_case_state_code : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_correctly_parse_the_address()
			{
				var input = new[]
					{
						"2643 Centinela Ave",
						"Santa Monica, Ca 90405"
					};

				var result = IoCUtility.GetInstance<ParsePacerDataAddress>().Parse(input);
				result.Street.ShouldBeEqualTo(input[0]);
				result.City.ShouldBeEqualTo("Santa Monica");
				result.State.ShouldBeEqualTo(State.California);
				result.ZipCode.ShouldBeEqualTo("90405");
				result.ZipPlus.ShouldBeNull();
			}
		}		
		
		[TestFixture]
		public class Given_an_address_with_state_code_that_collides_with_a_non_US_state_code : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_correctly_parse_the_address_using_the_US_State()
			{
				var input = new[]
					{
						"2643 Centinela Ave",
						"Seattle, Wa 90405" // collides with Western Australia (WA)
					};

				var result = IoCUtility.GetInstance<ParsePacerDataAddress>().Parse(input);
				result.Street.ShouldBeEqualTo(input[0]);
				result.City.ShouldBeEqualTo("Seattle");
				result.State.ShouldBeEqualTo(State.Washington);
				result.ZipCode.ShouldBeEqualTo("90405");
				result.ZipPlus.ShouldBeNull();
			}
		}

		[TestFixture]
		public class Given_an_address_with_one_street_line : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_correctly_parse_the_address()
			{
				var input = new[]
					{
						"241 West Wieuca road, NE",
						"Atlanta, GA 30342-3300"
					};

				var result = IoCUtility.GetInstance<ParsePacerDataAddress>().Parse(input);
				result.Street.ShouldBeEqualTo(input[0]);
				result.City.ShouldBeEqualTo("Atlanta");
				result.State.ShouldBeEqualTo(State.Georgia);
				result.ZipCode.ShouldBeEqualTo("30342");
				result.ZipPlus.ShouldBeEqualTo("3300");
			}
		}

		[TestFixture]
		public class Given_an_address_with_three_street_lines : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_correctly_parse_the_address()
			{
				var input = new[]
					{
						"Jeffrey K. Kerr & Company, LLC",
						"Suite 130",
						"241 West Wieuca road, NE",
						"Atlanta, GA 30342-3300"
					};

				var result = IoCUtility.GetInstance<ParsePacerDataAddress>().Parse(input);
				result.Street.ShouldBeEqualTo(input[0] + " " + input[1] + " " + input[2]);
				result.City.ShouldBeEqualTo("Atlanta");
				result.State.ShouldBeEqualTo(State.Georgia);
				result.ZipCode.ShouldBeEqualTo("30342");
				result.ZipPlus.ShouldBeEqualTo("3300");
			}
		}

		[TestFixture]
		public class Given_an_address_with_two_street_lines : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_correctly_parse_the_address()
			{
				var input = new[]
					{
						"Suite 130",
						"241 West Wieuca road, NE",
						"Atlanta, GA 30342-3300"
					};

				var result = IoCUtility.GetInstance<ParsePacerDataAddress>().Parse(input);
				result.Street.ShouldBeEqualTo(input[0] + " " + input[1]);
				result.City.ShouldBeEqualTo("Atlanta");
				result.State.ShouldBeEqualTo(State.Georgia);
				result.ZipCode.ShouldBeEqualTo("30342");
				result.ZipPlus.ShouldBeEqualTo("3300");
			}
		}
	}
}