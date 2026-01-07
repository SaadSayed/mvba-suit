using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_Date_YYMMDD_OrZeroes_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            _target = DataColumnContentType.Date_YYMMDD_OrZeroes;
        }

        [TestCase("000000", TestName = "Valid: Six zeroes")]
        [TestCase("0", TestName = "Valid: Single zero")]
        [TestCase("991231", TestName = "Valid: Max date (Year 99)")]
        [TestCase("500101", TestName = "Valid: Min date (Year 50)")]
        [TestCase("240615", TestName = "Valid: Mid date")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        [TestCase("", TestName = "Invalid: Empty string")]
        [TestCase("991301", TestName = "Invalid: Month 13")]
        [TestCase("990001", TestName = "Invalid: Month 00")]
        [TestCase("991232", TestName = "Invalid: Day 32")]
        [TestCase("991200", TestName = "Invalid: Day 00")]
        [TestCase("A91231", TestName = "Invalid: Non-digit year")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}