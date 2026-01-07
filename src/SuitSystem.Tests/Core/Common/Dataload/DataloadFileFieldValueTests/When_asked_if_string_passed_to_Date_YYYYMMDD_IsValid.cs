using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_Date_YYYYMMDD_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            _target = DataColumnContentType.Date_YYYYMMDD;
        }

        // --- Positive Test Cases (Should be valid) ---
        [TestCase("19991231", TestName = "Valid: Max 19XX Date")]
        [TestCase("20240101", TestName = "Valid: Typical 20XX Date")]
        [TestCase("20250615", TestName = "Valid: Mid-range Date")]
        [TestCase("19501001", TestName = "Valid: Earlier 19XX Date")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        // --- Negative Test Cases (Should be invalid) ---
        [TestCase("", TestName = "Invalid: Empty string (Not optional)")]
        [TestCase("1999123", TestName = "Invalid: Too short (7 digits)")]
        [TestCase("199912310", TestName = "Invalid: Too long (9 digits)")]
        [TestCase("18991231", TestName = "Invalid: Year prefix 18XX")]
        [TestCase("21000101", TestName = "Invalid: Year prefix 21XX")]
        [TestCase("20241301", TestName = "Invalid: Month 13")]
        [TestCase("20240001", TestName = "Invalid: Month 00")]
        [TestCase("20241232", TestName = "Invalid: Day 32")]
        [TestCase("20241200", TestName = "Invalid: Day 00")]
        [TestCase("202401A1", TestName = "Invalid: Non-digit character")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}