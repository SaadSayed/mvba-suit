using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_OptionallyNegativeDecimalWithDot_IsValid
    {
        private DataColumnContentType _optionallyNegativeDecimalWithDot;

        [SetUp]
        public void Setup()
        {
            // Initialize the static content type instance for testing
            _optionallyNegativeDecimalWithDot = DataColumnContentType.OptionallyNegativeDecimalWithDot;
        }

        // Test cases covering all valid positive forms
        [Test]
        [TestCase("123")]          // Positive integer
        [TestCase("0")]            // Zero
        [TestCase("123.45")]       // Positive standard decimal
        [TestCase("0.0")]          // Zero point zero
        [TestCase(".123")]         // Positive implicit zero (dot leading)
        [TestCase("123.")]         // Positive trailing dot
        public void ShouldReturnTrueForValidPositives(string input)
        {
            // Act
            var result = _optionallyNegativeDecimalWithDot.IsValid(input);

            // Assert
            Assert.That(result, Is.True, $"Input: \"{input}\" should be valid positive.");
        }

        // Test cases covering all valid negative forms
        [Test]
        [TestCase("-123")]         // Negative integer
        [TestCase("-0")]           // Negative zero
        [TestCase("-123.45")]      // Negative standard decimal
        [TestCase("-0.0")]         // Negative zero point zero
        [TestCase("-.123")]        // Negative implicit zero (dot leading)
        [TestCase("-123.")]        // Negative trailing dot
        public void ShouldReturnTrueForValidNegatives(string input)
        {
            // Act
            var result = _optionallyNegativeDecimalWithDot.IsValid(input);

            // Assert
            Assert.That(result, Is.True, $"Input: \"{input}\" should be valid negative.");
        }

        // Test cases for strings that should fail validation
        [Test]
        [TestCase(null)]           // Null input
        [TestCase("")]             // Empty string
        [TestCase(" ")]            // Whitespace
        [TestCase("-")]            // Only negative sign (must contain a digit/dot)
        [TestCase(".")]            // Only dot (must contain a digit)
        [TestCase("-.")]           // Negative sign followed by only dot (must contain a digit)
        [TestCase("--1.2")]        // Multiple negative signs
        [TestCase("1-2")]          // Dash not at start
        [TestCase("1.2.3")]        // Multiple dots (positive)
        [TestCase("-1.2.3")]       // Multiple dots (negative)
        [TestCase("1,23")]         // Comma separator
        [TestCase("-1e3")]         // Scientific notation
        [TestCase("123a")]         // Contains non-digit, non-dot character
        public void ShouldReturnFalseForInvalidValues(string input)
        {
            // Act
            var result = _optionallyNegativeDecimalWithDot.IsValid(input);

            // Assert
            Assert.That(result, Is.False, $"Input: \"{input}\" should be invalid.");
        }
    }
}