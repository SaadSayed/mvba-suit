using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_OptionalYearMonth_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            _target = DataColumnContentType.OptionalYearMonth;
        }

        [TestCase("199912", TestName = "Valid: Standard YYYYMM")]
        [TestCase("202401", TestName = "Valid: Standard YYYYMM")]
        [TestCase("", TestName = "Valid: Empty string (Optional)")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        [TestCase("200000", TestName = "Invalid: Month 00")]
        [TestCase("180001", TestName = "Invalid: Century prefix 18XX")]
        [TestCase("0", TestName = "Invalid: Single zero (Not OptionalYearMonthOrZero)")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}