using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_OptionalDate_MMDDYYYY_IsValid
    {
        private DataColumnContentType _optionalDate;

        [SetUp]
        public void Setup()
        {
            // Initialize the static content type instance for testing
            _optionalDate = DataColumnContentType.OptionalDate_MMDDYYYY;
        }

        [Test]
        [TestCase("")]             // Valid: Optional (empty string)
        public void ShouldReturnTrueForValidOptionalEmptyValue(string input)
        {
            Assert.That(_optionalDate.IsValid(input), Is.True, $"Input: \"{input}\" should be valid as an optional date.");
        }

        [Test]
        [TestCase("01152024")]     // Valid: Standard Date (MMDDYYYY)
        [TestCase("12311999")]     // Valid: Last day of the year
        [TestCase("03102025")]     // Valid: March 10
        [TestCase("02282023")]     // Valid: Non-leap February day
        public void ShouldReturnTrueForValid8CharacterDates(string input)
        {
            Assert.That(_optionalDate.IsValid(input), Is.True, $"Input: \"{input}\" should be valid 8-char date.");
        }

        [Test]
        [TestCase("13152024")]     // Invalid: Month too high (13)
        [TestCase("00152024")]     // Invalid: Month too low (00)
        [TestCase("01322024")]     // Invalid: Day too high (32)
        [TestCase("01002024")]     // Invalid: Day too low (00)
        [TestCase("0115202")]      // Invalid: 7 characters (short)
        [TestCase("011520240")]    // Invalid: 9 characters (long)
        [TestCase("0115202A")]     // Invalid: Non-digit in year
        [TestCase("011A2024")]     // Invalid: Non-digit in day
        [TestCase("1A152024")]     // Invalid: Non-digit in month
        [TestCase("1231")]         // Invalid: Missing Year
        [TestCase("12")]           // Invalid: Missing Day and Year
        [TestCase("01/15/2024")]   // Invalid: Contains separators
        public void ShouldReturnFalseForInvalidValues(string input)
        {
            Assert.That(_optionalDate.IsValid(input), Is.False, $"Input: \"{input}\" should be invalid.");
        }
    }
}