using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_YearOrZeroes_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            // Get the constant instance defined in the mock class
            _target = DataColumnContentType.YearOrZeroes;
        }

        // --- Positive Test Cases (Year and Zeroes) ---

        // Valid Zeroes cases (Zeroes.IsValid(x) = true)
        [TestCase("0", TestName = "Valid: Single zero")]
        [TestCase("0000", TestName = "Valid: Four zeroes (Year length)")]
        [TestCase("00000000", TestName = "Valid: Many zeroes")]

        // Valid Year cases (Must be 4 digits, start with 19 or 20)
        [TestCase("1900", TestName = "Valid: Min 19XX year")]
        [TestCase("1999", TestName = "Valid: Max 19XX year")]
        [TestCase("2000", TestName = "Valid: Min 20XX year")]
        [TestCase("2050", TestName = "Valid: Typical 20XX year")]
        [TestCase("2099", TestName = "Valid: Max 20XX year")]
        public void IsValid_ShouldReturnTrue_ForYearOrZeroes(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        // --- Negative Test Cases ---

        [TestCase("", TestName = "Invalid: Empty string (Not optional)")]
        [TestCase("123", TestName = "Invalid: Too short (3 digits)")]
        [TestCase("12345", TestName = "Invalid: Too long (5 digits)")]
        [TestCase("1899", TestName = "Invalid: Year before 1900")]
        [TestCase("2100", TestName = "Invalid: Year after 2099")]
        [TestCase("199A", TestName = "Invalid: Contains non-digit char")]
        [TestCase("1", TestName = "Invalid: Single digit, not '0' (Length 1, fails Zeroes)")]
        [TestCase("0001", TestName = "Invalid: Four digits, not all zeroes, fails year check (19/20)")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}