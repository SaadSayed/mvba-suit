using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_OptionalYearMonthOrZero_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            _target = DataColumnContentType.OptionalYearMonthOrZero;
        }

        [TestCase("199912", TestName = "Valid: Standard YYYYMM")]
        [TestCase("", TestName = "Valid: Empty string (Optional)")]
        [TestCase("0", TestName = "Valid: Single zero")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        [TestCase("200000", TestName = "Invalid: Month 00")]
        [TestCase("180001", TestName = "Invalid: Century prefix 18XX")]
        [TestCase("00", TestName = "Invalid: Two zeroes (Must be exactly '0')")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}