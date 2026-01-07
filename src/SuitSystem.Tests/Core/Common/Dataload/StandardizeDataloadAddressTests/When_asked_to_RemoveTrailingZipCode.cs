using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.StandardizeDataloadAddressTests
{
    [TestFixture]
    public class When_asked_to_RemoveTrailingZipCode
    {

        [Test]
        [Description("Should remove a standard 5-digit zip code preceded by a space.")]
        public void Test_StandardZipCodeRemoval_Space()
        {
            // Arrange
            var input = "123 Main St 90210";
            var expectedAddress = "123 Main St";
            var expectedZip = "90210";

            // Act
            var actualAddress = StandardizeDataloadAddress.RemoveTrailingZipCode(input, out var actualZip);

            // Assert
            Assert.That(actualAddress, Is.EqualTo(expectedAddress), "The remaining address is incorrect.");
            Assert.That(actualZip, Is.EqualTo(expectedZip), "The extracted zip code is incorrect.");
        }

        [Test]
        [Description("Should remove zip code, comma, and space if present.")]
        public void Test_ZipCodeWithPrecedingCommaAndSpace()
        {
            // Arrange
            var input = "789 Pine Ln, 10001";
            var expectedAddress = "789 Pine Ln";
            var expectedZip = "10001";

            // Act
            var actualAddress = StandardizeDataloadAddress.RemoveTrailingZipCode(input, out var actualZip);

            // Assert
            Assert.That(actualAddress, Is.EqualTo(expectedAddress), "Should correctly remove the zip, comma, and space.");
            Assert.That(actualZip, Is.EqualTo(expectedZip), "The extracted zip code is incorrect.");
        }

        [Test]
        [Description("Should remove zip code and preceding comma.")]
        public void Test_ZipCodeWithPrecedingCommaOnly()
        {
            // Arrange
            var input = "789 Pine Ln,10001";
            var expectedAddress = "789 Pine Ln";
            var expectedZip = "10001";

            // Act
            var actualAddress = StandardizeDataloadAddress.RemoveTrailingZipCode(input, out var actualZip);

            // Assert
            Assert.That(actualAddress, Is.EqualTo(expectedAddress), "Should correctly remove the zip and comma.");
            Assert.That(actualZip, Is.EqualTo(expectedZip), "The extracted zip code is incorrect.");
        }

        [Test]
        [Description("Should return the original string and null zip if no 5-digit zip is found.")]
        public void Test_NoZipCodePresent()
        {
            // Arrange
            var input = "456 Oak Ave";
            var expectedAddress = "456 Oak Ave";
            string expectedZip = null;

            // Act
            var actualAddress = StandardizeDataloadAddress.RemoveTrailingZipCode(input, out var actualZip);

            // Assert
            Assert.That(actualAddress, Is.EqualTo(expectedAddress), "The address should remain unchanged.");
            Assert.That(actualZip, Is.EqualTo(expectedZip), "The extracted zip code should be null.");
        }

        [Test]
        [Description("Should trim trailing hyphens first, then remove the zip code.")]
        public void Test_ZipCodePresentWithTrailingHyphens()
        {
            // Arrange
            var input = "123 Apple Blvd 98765--";
            var expectedAddress = "123 Apple Blvd";
            var expectedZip = "98765";

            // Act
            var actualAddress = StandardizeDataloadAddress.RemoveTrailingZipCode(input, out var actualZip);

            // Assert
            Assert.That(actualAddress, Is.EqualTo(expectedAddress), "Should trim hyphens and remove the zip code.");
            Assert.That(actualZip, Is.EqualTo(expectedZip), "The extracted zip code is correct.");
        }

        [Test]
        [Description("Should trim trailing hyphens but not find a zip code.")]
        public void Test_InputEndsWithTrailingHyphens_NoZip()
        {
            // Arrange
            var input = "123 Cherry Ave---";
            var expectedAddress = "123 Cherry Ave";
            string expectedZip = null;

            // Act
            var actualAddress = StandardizeDataloadAddress.RemoveTrailingZipCode(input, out var actualZip);

            // Assert
            Assert.That(actualAddress, Is.EqualTo(expectedAddress), "Should trim hyphens but not find a zip.");
            Assert.That(actualZip, Is.EqualTo(expectedZip), "No zip code should be extracted.");
        }

        [Test]
        [Description("Edge case: Input is exactly 5 digits with no preceding text/spaces.")]
        public void Test_InputIsExactlyFiveDigits()
        {
            // Arrange
            var input = "54321";
            var expectedAddress = "";
            var expectedZip = "54321";

            // Act
            var actualAddress = StandardizeDataloadAddress.RemoveTrailingZipCode(input, out var actualZip);

            // Assert
            Assert.That(actualAddress, Is.EqualTo(expectedAddress), "The remaining address should be an empty string.");
            Assert.That(actualZip, Is.EqualTo(expectedZip), "The extracted zip code is correct.");
        }

        [Test]
        [Description("Edge case: Input is too short (less than 5 characters).")]
        public void Test_AddressTooShort()
        {
            // Arrange
            var input = "123";
            var expectedAddress = "123";
            string expectedZip = null;

            // Act
            var actualAddress = StandardizeDataloadAddress.RemoveTrailingZipCode(input, out var actualZip);

            // Assert
            Assert.That(actualAddress, Is.EqualTo(expectedAddress), "Address should be too short and remain unchanged.");
            Assert.That(actualZip, Is.EqualTo(expectedZip), "No zip code should be extracted.");
        }

        [Test]
        [Description("Should not remove if the last 5 characters contain non-digits (e.g., letters or symbols).")]
        public void Test_InputEndsWithFiveCharactersButNotAllDigits()
        {
            // Arrange
            var input = "123 Main St A0210";
            var expectedAddress = "123 Main St A0210";
            string expectedZip = null;

            // Act
            var actualAddress = StandardizeDataloadAddress.RemoveTrailingZipCode(input, out var actualZip);

            // Assert
            Assert.That(actualAddress, Is.EqualTo(expectedAddress), "The address should remain unchanged as the last 5 are not all digits.");
            Assert.That(actualZip, Is.EqualTo(expectedZip), "No zip code should be extracted.");
        }

        [Test]
        [Description("Should not remove a ZIP+4 because the last 5 characters contain a non-digit hyphen.")]
        public void Test_ZipPlusFour_NotRemoved()
        {
            // The method only checks the last 5 characters, which will contain the dash if Zip+4 is present.
            // Arrange
            var input = "123 Main St 90210-4567"; // Last 5 chars are "-4567"
            var expectedAddress = "123 Main St 90210-4567";
            string expectedZip = null;

            // Act
            var actualAddress = StandardizeDataloadAddress.RemoveTrailingZipCode(input, out var actualZip);

            // Assert
            Assert.That(actualAddress, Is.EqualTo(expectedAddress), "Zip+4 ending should not be removed because of the non-digit hyphen.");
            Assert.That(actualZip, Is.EqualTo(expectedZip), "No zip code should be extracted.");
        }
    }
}