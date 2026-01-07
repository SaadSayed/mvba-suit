using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_OptionalYear_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            // Get the constant instance defined in the mock class
            _target = DataColumnContentType.OptionalYear;
        }

        // --- Positive Test Cases (Should be valid) ---

        [TestCase("", TestName = "Valid: Empty string (Optional)")]
        [TestCase("1900", TestName = "Valid: Min 19XX year")]
        [TestCase("1999", TestName = "Valid: Max 19XX year")]
        [TestCase("2000", TestName = "Valid: Min 20XX year")]
        [TestCase("2050", TestName = "Valid: Typical 20XX year")]
        [TestCase("2099", TestName = "Valid: Max 20XX year")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        // --- Negative Test Cases (Should be invalid) ---

        [TestCase("0", TestName = "Invalid: Single zero (Wrong length)")]
        [TestCase("0000", TestName = "Invalid: Four zeroes (Fails 19/20 prefix)")]
        [TestCase("123", TestName = "Invalid: Too short (3 digits)")]
        [TestCase("12345", TestName = "Invalid: Too long (5 digits)")]
        [TestCase("1899", TestName = "Invalid: Year before 1900")]
        [TestCase("2100", TestName = "Invalid: Year after 2099")]
        [TestCase("199A", TestName = "Invalid: Contains non-digit char")]
        [TestCase(" ", TestName = "Invalid: Space")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}