using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_to_TryGetDecimalValue
    {
        // Helper method to create the field object using the constructor
        private DataloadFileFieldValue CreateField(string value, DataColumnContentType type = null)
        {
            // Use a default line number (0) and default content type if not provided
            return new DataloadFileFieldValue(value, 0, type ?? DataColumnContentType.Zeroes);
        }

        // --- Null/Empty/Invalid Input Tests ---

        [Test]
        public void ShouldReturnNull_WhenStringValueIsNull()
        {
            var field = CreateField(null);
            var result = field.TryGetDecimalValue(2);
            Assert.That(result, Is.Null);
        }

        [Test]
        public void ShouldReturnNull_WhenStringValueIsEmpty()
        {
            var field = CreateField("");
            var result = field.TryGetDecimalValue(2);
            Assert.That(result, Is.Null);
        }

        [Test]
        public void ShouldReturnNull_WhenStringValueIsNonNumeric()
        {
            var field = CreateField("abc123");
            var result = field.TryGetDecimalValue(2);
            Assert.That(result, Is.Null);
        }

        // --- No Implicit Scaling Tests (Dot or ContentType prevents scaling) ---

        [Test]
        public void ShouldNotScale_WhenNumDecimalPlacesIsZero()
        {
            var field = CreateField("12345");
            var result = field.TryGetDecimalValue(0);
            Assert.That(result, Is.EqualTo(12345m));
        }

        [Test]
        public void ShouldNotScale_WhenNumDecimalPlacesIsNegative()
        {
            var field = CreateField("98765");
            var result = field.TryGetDecimalValue(-1);
            Assert.That(result, Is.EqualTo(98765m));
        }

        [Test]
        public void ShouldNotScale_WhenContentTypeIsDecimalWithDot()
        {
            var field = CreateField("4567", DataColumnContentType.DecimalWithDot);
            var result = field.TryGetDecimalValue(2); // Should not scale to 45.67m
            Assert.That(result, Is.EqualTo(4567m));
        }

        [Test]
        public void ShouldNotScale_WhenContentTypeIsOptionallyNegativeDecimalWithDot()
        {
            var field = CreateField("-100", DataColumnContentType.OptionallyNegativeDecimalWithDot);
            var result = field.TryGetDecimalValue(3); // Should not scale to -0.100m
            Assert.That(result, Is.EqualTo(-100m));
        }


        // --- Implicit Scaling Tests (Main Business Logic) ---

        [TestCase("12345", 2, 123.45d, TestName = "Scale 2 places (Standard)")]
        [TestCase("123", 3, 0.123d, TestName = "Scale 3 places (Small)")]
        [TestCase("5", 1, 0.5d, TestName = "Scale 1 place (Single Digit)")]
        [TestCase("987654321", 5, 9876.54321d, TestName = "Scale 5 places (Large)")]
        public void ShouldApplyImplicitScaling(string stringValue, int places, double expected)
        {
            var field = CreateField(stringValue, DataColumnContentType.Decimal);
            var result = field.TryGetDecimalValue(places);

            // Assert using tolerance due to potential floating-point representation in d
            Assert.That(result, Is.EqualTo((decimal)expected));
        }

        // --- Leading Zero and Original Trimming Logic Tests ---

        [Test]
        public void ShouldHandleLeadingZeros_AndApplyScaling()
        {
            // Original logic: "00123".TrimStart('0') -> "123". Parse("123") -> 123.
            // Then scale by 2: 123 / 100 = 1.23
            var field = CreateField("00123", DataColumnContentType.Decimal);
            var result = field.TryGetDecimalValue(2);
            Assert.That(result, Is.EqualTo(1.23m));
        }

        [Test]
        public void ShouldHandleAllZeros_AndApplyScaling()
        {
            // Original logic: "00000".TrimStart('0') -> "". Length is 0, so 'trimmedValue' 
            // reverts to "00000". Parse("00000") -> 0.
            // Then scale by 4: 0 / 10000 = 0
            var field = CreateField("00000", DataColumnContentType.Decimal);
            var result = field.TryGetDecimalValue(4);
            Assert.That(result, Is.EqualTo(0m));
        }

        [Test]
        public void ShouldHandleNegativeNumbers_AndApplyScaling()
        {
            // Original logic: "-12345".TrimStart('0') -> "-12345". Parse -> -12345.
            // Then scale by 2: -12345 / 100 = -123.45
            var field = CreateField("-12345", DataColumnContentType.Decimal);
            var result = field.TryGetDecimalValue(2);
            Assert.That(result, Is.EqualTo(-123.45m));
        }

        [Test]
        public void ShouldHandleNegativeNumbersWithLeadingZeros_AndApplyScaling()
        {
            // Original logic: "-00123".TrimStart('0') -> "-00123". Parse -> -123. 
            // Then scale by 2: -123 / 100 = -1.23
            var field = CreateField("-00123", DataColumnContentType.Decimal);
            var result = field.TryGetDecimalValue(2);
            Assert.That(result, Is.EqualTo(-1.23m));
        }

        [Test]
        public void ShouldHandleNegativeNumbersWithLeadingZerosBeforeSign_AndApplyScaling()
        {
            // StringValue = "0000-12345"
            // TrimStart('0') -> "-12345". Parse -> -12345.
            // ContentType = OptionallyNegativeDecimalWithoutDot (no dot check).
            // Scale by 2: -12345 / 100 = -123.45m
            var field = CreateField("0000-12345", DataColumnContentType.OptionallyNegativeDecimalWithoutDot);
            var result = field.TryGetDecimalValue(2);
            Assert.That(result, Is.EqualTo(-123.45m));
        }
    }
}
