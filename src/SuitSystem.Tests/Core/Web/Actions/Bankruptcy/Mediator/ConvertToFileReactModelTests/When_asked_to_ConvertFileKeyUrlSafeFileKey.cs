using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

namespace SuitSystem.Tests.Core.Web.Actions.Bankruptcy.Mediator.ConvertToFileReactModelTests
{
    [TestFixture]
    public class When_asked_to_ConvertFileKeyUrlSafeFileKey
    {
        [Test]
        public void Encode_SimpleString_NoPaddingOrSpecialChars()
        {
            var input = "77.hello..pdf"; // Standard Base64: "Nzd8"
            var expected = "Nzd8";
            var actual = ConvertToFileReactModel.ConvertFileNameToUrlSafeFileKey(input);

            Assert.That(actual, Is.EqualTo(expected), "The basic encoding should match the expected unpadded result.");
        }
        
        [Test]
        public void Encode_CheckPaddingRemoval_length_1()
        {
            // Input with length 2 (requires one '=' padding)
            var input = "1.Hi.K.pdf"; // Standard Base64: MXw=
            var encoded = ConvertToFileReactModel.ConvertFileNameToUrlSafeFileKey(input);
            Assert.That(encoded.Length, Is.EqualTo(3), "Padding '=' should be removed. Length expected: 3.");
            Assert.That(encoded, Is.EqualTo("MXw"));
        }

        [Test]
        public void Encode_CheckPaddingRemoval_length_2()
        {
            // Input with length 1 (requires two '==' padding)
            var input2 = "12.A.AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA.pdf"; // Standard Base64: "MTJ8QUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQQ=="
            var encoded2 = ConvertToFileReactModel.ConvertFileNameToUrlSafeFileKey(input2);
            // Fix for reported failure on "H" input. Expecting length 2 and value "SA".
            Assert.That(encoded2.Length, Is.EqualTo(58), "Padding '==' should be removed. Length expected: 2.");
            Assert.That(encoded2, Is.EqualTo("MTJ8QUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQQ"));
        }

        [Test]
        public void Encode_EmptyString()
        {
            var input = "";
            var encoded = ConvertToFileReactModel.ConvertFileNameToUrlSafeFileKey(input);
            Assert.That(encoded, Is.EqualTo(string.Empty), "Encoding an empty string must return an empty string.");
        }
    }
}
