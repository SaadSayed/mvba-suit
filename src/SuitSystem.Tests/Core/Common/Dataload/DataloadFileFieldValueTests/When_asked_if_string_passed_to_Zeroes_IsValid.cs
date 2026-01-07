using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_Zeroes_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            // Get the constant instance defined in the mock class
            _target = DataColumnContentType.Zeroes;
        }

        // --- Positive Test Cases (Should be valid) ---

        [TestCase("0", TestName = "Valid: Single zero")]
        [TestCase("000", TestName = "Valid: Three zeroes")]
        [TestCase("000000", TestName = "Valid: Six zeroes")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        // --- Negative Test Cases (Should be invalid) ---

        [TestCase("", TestName = "Invalid: Empty string")] // Confirms the fix added to the Zeroes definition
        [TestCase("1", TestName = "Invalid: Single non-zero digit")]
        [TestCase("01", TestName = "Invalid: Contains non-zero digit at end")]
        [TestCase("10", TestName = "Invalid: Contains non-zero digit at start")]
        [TestCase("0A0", TestName = "Invalid: Contains non-digit character")]
        [TestCase(" ", TestName = "Invalid: Space")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}