using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_DataColumnContentType_IsValid
    {
        // The DecimalWithDot content type being tested
        private DataColumnContentType _decimalWithDot;

        [SetUp]
        public void Setup()
        {
            // Get the static instance we want to test
            _decimalWithDot = DataColumnContentType.DecimalWithDot;
        }

        // --- Valid Cases ---

        [Test]
        [TestCase("123")]          // Integer value (0 dots)
        [TestCase("0")]            // Single digit
        [TestCase("123.45")]       // Standard decimal format (1 dot)
        [TestCase("0.0")]          // Zero point zero
        [TestCase("1000000.0000")] // Large number
        [TestCase("0.1")]          // Fraction starting with zero
        [TestCase(".123")]         // Implicit zero (dot leading)
        [TestCase("123.")]         // Trailing dot
        public void DecimalWithDot_ShouldReturnTrueForValidDecimals(string input)
        {
            // Act
            var result = _decimalWithDot.IsValid(input);

            // Assert
            Assert.That(result, Is.True, $"Input: \"{input}\" should be valid.");
        }

        // --- Invalid Cases (Testing the 'Improvements' - These should all fail) ---

        [Test]
        [TestCase("")]             // Empty string
        [TestCase(" ")]            // Whitespace
        [TestCase(".")]            // Only dot (rejected by .Any(IsDigit))
        [TestCase("..")]           // Multiple dots (rejected by .Count(.) <= 1)
        [TestCase("1.2.3")]        // Multiple dots (rejected by .Count(.) <= 1)
        [TestCase("1,23")]         // Comma separator (rejected by .All(IsDigit || .))
        [TestCase("123a")]         // Contains non-digit, non-dot character
        [TestCase("a123")]         // Contains non-digit, non-dot character
        [TestCase("1e3")]          // Scientific notation
        [TestCase("0x12")]         // Hexadecimal
        [TestCase("-.5")]          // Negative sign (since parsing is avoided, we stick to the positive/unsigned format)
        public void DecimalWithDot_ShouldReturnFalseForInvalidDecimals(string input)
        {
            // Act
            var result = _decimalWithDot.IsValid(input);

            // Assert
            Assert.That(result, Is.False, $"Input: \"{input}\" should be invalid.");
        }
    }
}