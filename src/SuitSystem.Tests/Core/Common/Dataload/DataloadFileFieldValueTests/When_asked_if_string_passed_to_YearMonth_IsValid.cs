using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_YearMonth_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            _target = DataColumnContentType.YearMonth;
        }

        [TestCase("199912", TestName = "Valid: Max month")]
        [TestCase("202401", TestName = "Valid: Min month")]
        [TestCase("205006", TestName = "Valid: Mid month")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        [TestCase("", TestName = "Invalid: Empty string (Not optional)")]
        [TestCase("19991", TestName = "Invalid: Too short")]
        [TestCase("200000", TestName = "Invalid: Month 00")]
        [TestCase("200013", TestName = "Invalid: Month 13")]
        [TestCase("180001", TestName = "Invalid: Century prefix 18XX")]
        [TestCase("210001", TestName = "Invalid: Century prefix 21XX")]
        [TestCase("20240A", TestName = "Invalid: Non-digit month")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}