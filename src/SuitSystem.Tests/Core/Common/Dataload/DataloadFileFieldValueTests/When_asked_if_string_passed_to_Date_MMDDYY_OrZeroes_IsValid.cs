using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_Date_MMDDYY_OrZeroes_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            _target = DataColumnContentType.Date_MMDDYY_OrZeroes;
        }

        [TestCase("000000", TestName = "Valid: Six zeroes")]
        [TestCase("0", TestName = "Valid: Single zero")]
        [TestCase("123199", TestName = "Valid: Max date")]
        [TestCase("010150", TestName = "Valid: Min date")]
        [TestCase("061524", TestName = "Valid: Mid date")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        [TestCase("", TestName = "Invalid: Empty string")]
        [TestCase("130199", TestName = "Invalid: Month 13")]
        [TestCase("000199", TestName = "Invalid: Month 00")]
        [TestCase("123299", TestName = "Invalid: Day 32")]
        [TestCase("120099", TestName = "Invalid: Day 00")]
        [TestCase("12312A", TestName = "Invalid: Non-digit year")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}