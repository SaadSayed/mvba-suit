using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Files_React
{
    [TestFixture]
    public class When_asked_if_IsValidFileDescription
    {
        // --- Null/Whitespace Tests ---

        [Test]
        public void IsValidFileDescription_NullInput_ReturnsFailure()
        {
            // Arrange
            string description = null;

            // Act
            var result = UploadBankruptcyFileReact.IsValidFileDescription(description);

            // Assert
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Text, Does.Contain("empty or whitespace"));
        }

        [Test]
        public void IsValidFileDescription_EmptyString_ReturnsFailure()
        {
            // Arrange
            var description = "";

            // Act
            var result = UploadBankruptcyFileReact.IsValidFileDescription(description);

            // Assert
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Text, Does.Contain("empty or whitespace"));
        }

        [Test]
        public void IsValidFileDescription_OnlyWhitespace_ReturnsFailure()
        {
            // Arrange
            var description = "   \t  \n";

            // Act
            var result = UploadBankruptcyFileReact.IsValidFileDescription(description);

            // Assert
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Text, Does.Contain("empty or whitespace"));
        }

        // --- Length Tests ---

        [Test]
        public void IsValidFileDescription_ValidMaxLength_ReturnsSuccess()
        {
            // Arrange
            var description = new string('a', UploadBankruptcyFileReact.MaxFileDescriptionLength);

            // Act
            var result = UploadBankruptcyFileReact.IsValidFileDescription(description);

            // Assert
            Assert.That(result.IsSuccess, Is.True);
        }

        [Test]
        public void IsValidFileDescription_ExceedsMaxLength_ReturnsFailure()
        {
            // Arrange
            var description = new string('a', UploadBankruptcyFileReact.MaxFileDescriptionLength + 1);

            // Act
            var result = UploadBankruptcyFileReact.IsValidFileDescription(description);

            // Assert
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Text, Does.Contain($"exceeds the maximum allowed length of {UploadBankruptcyFileReact.MaxFileDescriptionLength}"));
        }

        // --- Character Set Tests ---

        [Test]
        public void IsValidFileDescription_AllowedCharacters_ReturnsSuccess()
        {
            var allowedChars = "0123456789 -_~'.!@#$%^&()+={}[]`,";

            // Act
            var result = UploadBankruptcyFileReact.IsValidFileDescription(allowedChars);

            // Assert
            Assert.That(result.IsSuccess, Is.True, $"Should succeed with a wide range of non-forbidden characters. Message: {result.Text}");
        }

        [TestCase("File.Name")]      // Period
        [TestCase("File,Name")]      // Comma
        [TestCase("File!Name")]      // Exclamation Mark
        [TestCase("File$Name")]      // Dollar Sign
        [TestCase("File&Name")]      // Ampersand
        [TestCase("File{Name}")]     // Curly braces
        [TestCase("File[Name]")]     // Square brackets
        [TestCase("File;Name")]      // Semicolon
        [TestCase("File(Name)")]     // Parentheses
        public void IsValidFileDescription_PreviouslyForbiddenButNowAllowedCharacters_ReturnsSuccess(string description)
        {
            // Act
            var result = UploadBankruptcyFileReact.IsValidFileDescription(description);

            // Assert
            Assert.That(result.IsSuccess, Is.True, $"Character should now be allowed. Message: {result.Text}");
        }

        [Test]
        public void IsValidFileDescription_MultipleForbiddenCharacters_ListsOnlyPresentOnes()
        {
            // Arrange
            var description = "My:File/Name*?"; // Contains :, /, *, and ?

            // Act
            var result = UploadBankruptcyFileReact.IsValidFileDescription(description);

            // Assert
            Assert.That(result.IsSuccess, Is.False);
            // Check for exact message format with only the four offending characters
            Assert.That(result.Text, Is.EqualTo("File description contains invalid characters: ':' '/' '*' '?'."));
        }

        [TestCase("File Name*")]     // Asterisk
        [TestCase("File@Name?")]     // Question Mark
        [TestCase("File<Name>")]     // Angle brackets
        [TestCase("File/Name")]      // Forward slash
        [TestCase("File\\Name")]     // Backslash
        [TestCase("File:Name")]      // Colon
        [TestCase("File\"Name")]     // Double quote
        [TestCase("File|Name")]      // Pipe
        public void IsValidFileDescription_ForbiddenCharacters_ReturnsFailure(string description)
        {
            // Act
            var result = UploadBankruptcyFileReact.IsValidFileDescription(description);

            // Assert
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Text, Does.Contain("invalid characters"));
        }
    }
}