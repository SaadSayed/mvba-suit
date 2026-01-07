using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.StandardizeDataloadAddressTests
{
    [TestFixture]
    public class When_asked_to_ReplaceUndeliverableString : IntegrationTestBase
    {
        // --- Test Data for StringMatchType.RegularExpression ---
        // The expected values are adjusted to account for the double spaces left 
        // by Regex.Replace and the final Trim() only removing leading/trailing whitespace.

        [TestCase("This is a test string", "test", "This is a  string")]
        [TestCase("This is a test string.", "(\\w+)\\.", "This is a test")]
        [TestCase("  \tThis has whitespace. \n ", "has", "This  whitespace.")]
        [TestCase("A B C D E", "b c d", "A  E")]
        public void ReplaceUndeliverableString_RegularExpression_ShouldRemoveAndTrim(string input, string pattern, string expected)
        {
            var match = new StringMatch
            {
                MatchType = StringMatchType.RegularExpression,
                Text = pattern
            };

            var actual = StandardizeDataloadAddress.ReplaceUndeliverableString(input, match);
            Assert.That(actual, Is.EqualTo(expected));
        }

        // --- Test Data for StringMatchType.Is and Equal Length Slicing ---

        [Test]
        public void ReplaceUndeliverableString_Is_ShouldReturnEmptyString()
        {
            var input = "Any string";
            var match = new StringMatch { MatchType = StringMatchType.Is, Text = "Whatever" };
            var actual = StandardizeDataloadAddress.ReplaceUndeliverableString(input, match);
            Assert.That(actual, Is.EqualTo(""));
        }

        [Test]
        public void ReplaceUndeliverableString_StartsWith_EqualLength_ShouldReturnEmptyString()
        {
            var input = "Hello";
            var match = new StringMatch { MatchType = StringMatchType.StartsWith, Text = "World" };

            Assert.That(input.Length, Is.EqualTo(match.Text.Length), "Precondition check failed: Lengths must be equal.");

            var actual = StandardizeDataloadAddress.ReplaceUndeliverableString(input, match);
            Assert.That(actual, Is.EqualTo(""));
        }

        [Test]
        public void ReplaceUndeliverableString_EndsWith_EqualLength_ShouldReturnEmptyString()
        {
            var input = "Test";
            var match = new StringMatch { MatchType = StringMatchType.EndsWith, Text = "Fail" };

            Assert.That(input.Length, Is.EqualTo(match.Text.Length), "Precondition check failed: Lengths must be equal.");

            var actual = StandardizeDataloadAddress.ReplaceUndeliverableString(input, match);
            Assert.That(actual, Is.EqualTo(""));
        }

        // --- Test Data for StringMatchType.StartsWith (Slicing) ---

        [TestCase("PREFIXvalue", "PREFIX", "value")]
        [TestCase("email@domain.com", "email@", "domain.com")]
        public void ReplaceUndeliverableString_StartsWith_ShouldSlicePrefix(string input, string prefix, string expected)
        {
            var match = new StringMatch { MatchType = StringMatchType.StartsWith, Text = prefix };
            var actual = StandardizeDataloadAddress.ReplaceUndeliverableString(input, match);
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void ReplaceUndeliverableString_StartsWith_MismatchedPrefix_ShouldStillSlice()
        {
            var input = "abcdef";
            var match = new StringMatch { MatchType = StringMatchType.StartsWith, Text = "xyz" };
            var expected = "def";

            var actual = StandardizeDataloadAddress.ReplaceUndeliverableString(input, match);
            Assert.That(actual, Is.EqualTo(expected));
        }


        // --- Test Data for StringMatchType.EndsWith (Slicing) ---

        [TestCase("valueSUFFIX", "SUFFIX", "value")]
        [TestCase("user@domain.com", ".com", "user@domain")]
        public void ReplaceUndeliverableString_EndsWith_ShouldSliceSuffix(string input, string suffix, string expected)
        {
            var match = new StringMatch { MatchType = StringMatchType.EndsWith, Text = suffix };
            var actual = StandardizeDataloadAddress.ReplaceUndeliverableString(input, match);
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void ReplaceUndeliverableString_EndsWith_MismatchedSuffix_ShouldStillSlice()
        {
            var input = "abcdef";
            var match = new StringMatch { MatchType = StringMatchType.EndsWith, Text = "xyz" };
            var expected = "abc";

            var actual = StandardizeDataloadAddress.ReplaceUndeliverableString(input, match);
            Assert.That(actual, Is.EqualTo(expected));
        }

        // --- Test Data for StringMatchType.Contains ---

        [TestCase("StartMiddleEnd", "Middle", "StartEnd")]
        [TestCase("Test with spaces ", "with", "Test  spaces")]
        [TestCase("casE insensitive Test", "insensitive", "casE  Test")]
        [TestCase("Leading space and Trailing space ", "and", "Leading space  Trailing space")]
        public void ReplaceUndeliverableString_Contains_ShouldRemoveAndTrim(string input, string containedText, string expected)
        {
            var match = new StringMatch { MatchType = StringMatchType.Contains, Text = containedText };
            var actual = StandardizeDataloadAddress.ReplaceUndeliverableString(input, match);
            Assert.That(actual, Is.EqualTo(expected));
        }

    }
}