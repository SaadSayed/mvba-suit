using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_DateOrZeroes_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            _target = DataColumnContentType.Date_YYYYMMDD_OrZeroes;
        }

        [TestCase("00000000", TestName = "Valid: Eight zeroes")]
        [TestCase("0", TestName = "Valid: Single zero")]
        [TestCase("20240101", TestName = "Valid: Standard date")]
        [TestCase("19501231", TestName = "Valid: Standard date")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        [TestCase("", TestName = "Invalid: Empty string")]
        [TestCase("18990101", TestName = "Invalid: Year prefix 18XX")]
        [TestCase("20240132", TestName = "Invalid: Day 32")]
        [TestCase("00000001", TestName = "Invalid: Fails both Zeroes and Date validation")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}