using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_OptionalSlashDelimitedDate_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            _target = DataColumnContentType.OptionalSlashDelimitedDate;
        }

        // --- Positive Test Cases (Should be valid) ---
        [TestCase("", TestName = "Valid: Empty string (Optional)")]
        [TestCase("1/1/2000", TestName = "Valid: Shortest valid M/D/YYYY")]
        [TestCase("12/31/2099", TestName = "Valid: Longest valid MM/DD/YYYY")]
        [TestCase("6/15/2024", TestName = "Valid: Single digit M, Double digit D")]
        [TestCase("10/1/2024", TestName = "Valid: Double digit M, Single digit D")]
        [TestCase("12/31/1950", TestName = "Valid: 19XX year")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        // --- Negative Test Cases (Should be invalid) ---
        [TestCase("0", TestName = "Invalid: Single zero")]
        [TestCase("13/01/2024", TestName = "Invalid: Month 13")]
        [TestCase("1/32/2024", TestName = "Invalid: Day 32")]
        [TestCase("1/1/1899", TestName = "Invalid: Year 18XX (Out of range)")]
        [TestCase("1/1/2100", TestName = "Invalid: Year 21XX (Out of range)")]
        [TestCase("1/1/24", TestName = "Invalid: Two-digit year")]
        [TestCase("1/1", TestName = "Invalid: Missing year part")]
        [TestCase("1/1/2024/5", TestName = "Invalid: Too many slashes")]
        [TestCase("1/1/2024A", TestName = "Invalid: Non-digit in year")]
        [TestCase("1//2024", TestName = "Invalid: Missing day part")]
        [TestCase("1.1.2024", TestName = "Invalid: Wrong delimiter")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}