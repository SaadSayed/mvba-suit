using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Service;

namespace SuitSystem.Tests.Core.Service.ParseSearchTermsTests
{
	[TestFixture]
	public class When_asked_to_RemoveStopWords
	{
		[Test][Retry(2)]
		public void Given__MIDCOAST_G_AMPERSAND_P__should_keep_the_ampersand()
		{
			const string input = "MIDCOAST G&P";
			var result = ParseSearchTerms.RemoveStopWords(input);
			result.ShouldBeEqualTo(input);
		}

		[Test][Retry(2)]
		public void Given__Midcoast_G_STAR__should_keep_the_star()
		{
			const string input = "Midcoast G*";
			var result = ParseSearchTerms.RemoveStopWords(input);
			result.ShouldBeEqualTo(input);
		}

		[Test][Retry(2)]
		public void Given__GATOR_OIL_AMPERSAND_GAS_SERVICE__should_remove_the_ampersand()
		{
			const string input = "GATOR OIL & GAS SERVICE";
			var result = ParseSearchTerms.RemoveStopWords(input);
			result.ShouldBeEqualTo("GATOR OIL GAS SERVICE");
		}
	}
}
