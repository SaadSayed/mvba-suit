using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_Date_YYYYMMDD_OrZeroes_Or99991231_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            _target = DataColumnContentType.Date_YYYYMMDD_OrZeroes_Or99991231;
        }

        // --- Positive Test Cases (Should be valid) ---
        [TestCase("0", TestName = "Valid: Single zero")]
        [TestCase("00000000", TestName = "Valid: Eight zeroes")]
        [TestCase("99991231", TestName = "Valid: Special date 99991231")]
        [TestCase("20240101", TestName = "Valid: Standard date")]
        [TestCase("19991231", TestName = "Valid: Standard date")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        // --- Negative Test Cases (Should be invalid) ---
        [TestCase("", TestName = "Invalid: Empty string")]
        [TestCase("1234567", TestName = "Invalid: Too short (7 digits)")]
        [TestCase("18991231", TestName = "Invalid: Year prefix 18XX")]
        [TestCase("20241301", TestName = "Invalid: Month 13")]
        [TestCase("99991230", TestName = "Invalid: Close to special date but wrong")]
        [TestCase("00000001", TestName = "Invalid: Not all zeroes, fails date check")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}