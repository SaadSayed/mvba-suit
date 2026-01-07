using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_Int_IsValid
    {
        private DataColumnContentType _target;

        [SetUp]
        public void Setup()
        {
            _target = DataColumnContentType.Int;
        }

        // --- Positive Test Cases (Should be valid) ---

        [TestCase("123", TestName = "Valid: Positive integer")]
        [TestCase("0", TestName = "Valid: Single zero")]
        [TestCase("9876543210", TestName = "Valid: Long integer")]
        public void IsValid_ShouldReturnTrue_ForValidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.True, $"Input '{input}' should be valid.");
        }

        // --- Negative Test Cases (Should be invalid) ---

        [TestCase("-1", TestName = "Invalid: Negative sign")]
        [TestCase("1.2", TestName = "Invalid: Decimal point")]
        [TestCase("12A", TestName = "Invalid: Contains letter")]
        [TestCase(" ", TestName = "Invalid: Space")]
        [TestCase("1 2", TestName = "Invalid: Embedded space")]
        [TestCase("", TestName = "Valid: Empty string")]
        public void IsValid_ShouldReturnFalse_ForInvalidInputs(string input)
        {
            Assert.That(_target.IsValid(input), Is.False, $"Input '{input}' should be invalid.");
        }
    }
}