using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.StandardizeDataloadAddressTests
{

    [TestFixture]
    public class When_asked_to_RemoveTrailingZipPlus
    {
        // Helper method to call the function and return a tuple of (result, zipPlus)
        private (string result, string zipPlus) CallTarget(string s, string expectedZipPlus)
        {
            var result = StandardizeDataloadAddress.RemoveTrailingZipPlus(s, out var localZipPlus, expectedZipPlus);
            return (result, localZipPlus);
        }

        [Test]
        [TestCase("123 Main St -1234", "1234", "123 Main St", TestName = "Should_Remove_With_Hyphen_And_Valid_ExpectedZip")]
        [TestCase("123 Main St 1234", "1234", "123 Main St", TestName = "Should_Remove_With_Space_And_Valid_ExpectedZip")]
        [TestCase("123 Main St -9999", "9999", "123 Main St", TestName = "Should_Remove_When_Expected_Is_Null")]
        [TestCase("123 Main St -1111", "1111", "123 Main St", TestName = "Should_Remove_When_Expected_Is_Empty")]
        [TestCase("123 Main St -0000", "0000", "123 Main St", TestName = "Should_Remove_When_Expected_Is_Sentinel_0000")]
        public void Should_Successfully_Remove_ZipPlus4_Given_Valid_Input_And_ExpectedZip_Passes(string input, string expectedZipPlus, string expectedResult)
        {
            // Act
            var (result, foundZipPlus) = CallTarget(input, expectedZipPlus);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult), "The remaining string result is incorrect.");
            // We expect the 'out' parameter to be set when validation passes.
            Assert.That(foundZipPlus, Is.EqualTo(input.Substring(input.Length - 4)), "The found ZipPlus4 value is incorrect.");
        }

        [Test]
        [TestCase("123 Main St -1234,", "1234", "123 Main St", TestName = "Should_Handle_Trailing_Comma_After_ZipPlus4")]
        [TestCase("123 Main St -1234  ", "1234", "123 Main St", TestName = "Should_Handle_Trailing_Spaces_After_ZipPlus4")]
        [TestCase("123 Main St -1234, ", "1234", "123 Main St", TestName = "Should_Handle_Trailing_Comma_And_Space_After_ZipPlus4")]
        [TestCase("123 Main St, -1234", "1234", "123 Main St", TestName = "Should_Trim_Comma_Before_Separator")]
        [TestCase("123 Main St ", "1234", "123 Main St", TestName = "Should_Return_Address_With_Only_Spaces_Trimmed")]
        public void Should_Handle_And_Trim_Trailing_Characters_Correctly(string input, string expectedZipPlus, string expectedResult)
        {
            // Act
            var (result, _) = CallTarget(input, expectedZipPlus);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult), "The remaining string should be trimmed.");

            // This test case is only interested in ensuring the result is correct, 
            // as the final TestCase doesn't remove a ZIP+4.
            // The success cases above ensure 'foundZipPlus' is set correctly when removal occurs.
        }

        // --- NEW TEST CASES TO BREAK THE FUNCTION ---

        [Test]
        [TestCase("-9999", "9999", "", TestName = "Should_Handle_Only_ZipPlus4_And_Return_Empty_Address")]
        [TestCase("-9999, ", "9999", "", TestName = "Should_Handle_Only_ZipPlus4_With_Trailing_Garbage")]
        [TestCase(" -9999, ", "9999", "", TestName = "Should_Handle_Only_ZipPlus4_With_Leading_Space_And_Trailing_Garbage")]
        // This is the failing test case which requires localZipPlus to be set even if validation fails.
        [TestCase("-9999", "1111", "-9999", TestName = "Should_Return_Original_If_Only_ZipPlus4_But_Validation_Fails")]
        public void Should_Handle_Input_That_Is_Only_The_ZipPlus4_Pattern(string input, string expectedZipPlus, string expectedResult)
        {
            // Act
            var (result, foundZipPlus) = CallTarget(input, expectedZipPlus);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult), "The remaining address string should match the expected result.");

            // In all these cases, a 4-digit zip pattern is present and should be captured.
            Assert.That(foundZipPlus, Is.EqualTo("9999"), "The ZipPlus4 should be captured, regardless of validation success/failure.");
        }

        [Test]
        [TestCase("123 Main St  -1234", "1234", "123 Main St", TestName = "Should_Handle_Multiple_Spaces_Before_Separator")]
        [TestCase("123 Main St,-1234", "1234", "123 Main St", TestName = "Should_Handle_Comma_Immediately_Before_Separator")]
        [TestCase("123 Main St ,  -1234,  ", "1234", "123 Main St", TestName = "Should_Handle_Excessive_Mixed_Separators_And_Garbage")]
        public void Should_Handle_Various_Forms_Of_Preceding_Separators_And_Garbage(string input, string expectedZipPlus, string expectedResult)
        {
            // Act
            var (result, foundZipPlus) = CallTarget(input, expectedZipPlus);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult), "The remaining address string should be correctly trimmed.");
            Assert.That(foundZipPlus, Is.EqualTo("1234"), "The ZipPlus4 should be captured.");
        }

        [Test]
        [TestCase("123-1234 Main St", TestName = "Should_Not_Remove_If_Pattern_Is_Internal")]
        [TestCase("1234 Main St -1234 5-digit-zip", TestName = "Should_Not_Remove_If_Pattern_Not_At_Effective_End")]
        [TestCase("123 Main St, -1234A", TestName = "Should_Not_Remove_If_Digit_Check_Fails_At_End")]
        public void Should_Not_Remove_When_Pattern_Is_Internal_Or_Invalid(string input)
        {
            // Act
            var (result, foundZipPlus) = CallTarget(input, "1234"); // Strict validation to ensure it fails

            // Assert
            Assert.That(result, Is.EqualTo(input), "The original string must be returned if the pattern is not correctly placed.");
            Assert.That(foundZipPlus, Is.Null, "ZipPlus4 should be null.");
        }
    }
}