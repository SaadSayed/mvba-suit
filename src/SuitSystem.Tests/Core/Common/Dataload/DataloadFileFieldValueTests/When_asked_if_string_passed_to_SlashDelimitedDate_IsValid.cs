using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_SlashDelimitedDate_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            _target = DataColumnContentType.SlashDelimitedDate;
        }

        // --- Positive Test Cases (Should be valid) ---
        [TestCase("1/1/2000", TestName = "Valid: Shortest format")]
        [TestCase("12/31/1999", TestName = "Valid: Longest format, 19XX")]
        [TestCase("6/15/2024", TestName = "Valid: Single digit month and day")]
        [TestCase("10/01/2050", TestName = "Valid: Two digit month, single digit day parsed")]
        [TestCase("01/01/2024", TestName = "Valid: Leading zeroes")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        // --- Negative Test Cases (Should be invalid) ---
        [TestCase("", TestName = "Invalid: Empty string (Not optional)")]
        [TestCase("1/1/1899", TestName = "Invalid: Year 18XX (Out of range)")]
        [TestCase("1/1/2100", TestName = "Invalid: Year 21XX (Out of range)")]
        [TestCase("13/01/2024", TestName = "Invalid: Month 13")]
        [TestCase("0/01/2024", TestName = "Invalid: Month 0")]
        [TestCase("12/32/2024", TestName = "Invalid: Day 32")]
        [TestCase("12/0/2024", TestName = "Invalid: Day 0")]
        [TestCase("1/1/24", TestName = "Invalid: Two-digit year")]
        [TestCase("1/1", TestName = "Invalid: Missing year part")]
        [TestCase("1.1.2024", TestName = "Invalid: Wrong delimiter")]
        [TestCase("1/1/2024A", TestName = "Invalid: Non-digit in year")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}