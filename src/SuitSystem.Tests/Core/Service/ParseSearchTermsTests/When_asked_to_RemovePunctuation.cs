using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Service;

namespace SuitSystem.Tests.Core.Service.ParseSearchTermsTests
{
    [TestFixture]
    public class When_asked_to_RemovePunctuation
    {
        [Test][Retry(2)]
        public void Given__O_APOSTROPHE_Neal__should_NOT_remove_the_apostrophe()
        {
            const string input = "O'Neal";
            var result = ParseSearchTerms.RemovePunctuation(input);
            result.ShouldBeEqualTo(input);
        }

        [Test][Retry(2)]
        public void Given__3_DASH_d__should_remove_the_dash()
        {
            const string input = "3d";
            var result = ParseSearchTerms.RemovePunctuation(input);
            result.ShouldBeEqualTo(input);
        }
    }
}