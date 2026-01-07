using System;
using System.Text;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

namespace SuitSystem.Tests.Core.Web.Actions.Bankruptcy.Mediator.ConvertToFileReactModelTests
{
    [TestFixture]
    public class When_asked_to_ConvertUrlSafeFileKeyToFileKey
    {
        // Fuzz test helper
        private readonly Random _random = new Random();

        private string GenerateRandomHash()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var length = 40;
            var sb = new StringBuilder(length);
            for (var i = 0; i < length; i++)
            {
                sb.Append(chars[_random.Next(chars.Length)]);
            }
            return sb.ToString();
        }
        
        [Test]
        public void Decode_AllPaddingScenarios()
        {
            // This test ensures the Decode method correctly restores padding for different input lengths.

            // Length 3 (requires one '=' padding restoration)
            var input3 = "MXw"; // Decodes to "Hi" (2 bytes)
            var expected3 = new Tuple<string,string>("1","");
            Assert.That(ConvertToFileReactModel.ConvertUrlSafeFileKeyToFileNameParts(input3), Is.EqualTo(expected3), "Decoding length 3 (one padding required) failed.");

            // Length 2 (requires two '==' padding restoration)
            var input2 = "MTJ8QUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQQ";
            var expected2 = new Tuple<string, string>("12", "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
            Assert.That(ConvertToFileReactModel.ConvertUrlSafeFileKeyToFileNameParts(input2), Is.EqualTo(expected2), "Decoding length 2 (two padding required) failed.");

            // Length 4 (requires zero padding)
            var input0 = "Nzd8"; // Decodes to "Hi!" (3 bytes)
            var expected0 = new Tuple<string, string>("77", "");
            Assert.That(ConvertToFileReactModel.ConvertUrlSafeFileKeyToFileNameParts(input0), Is.EqualTo(expected0), "Decoding length 4 (no padding required) failed.");
        }
        
        [Test]
        public void Decode_EmptyString()
        {
            var input = "";
            var decoded = ConvertToFileReactModel.ConvertUrlSafeFileKeyToFileNameParts(input);
            Assert.That(decoded, Is.EqualTo(new Tuple<string,string>(null, null)), "Decoding an empty string must return an empty result.");
        }

        [Test]
        public void Decode_InvalidBase64Format_ReturnsEmpty()
        {
            // Input that is not a valid base64 character set (e.g., uses characters outside 0-9a-zA-Z-_)
            var invalidInput = "Invalid@Base64!";
            var decoded = ConvertToFileReactModel.ConvertUrlSafeFileKeyToFileNameParts(invalidInput);

            // Assuming the core implementation handles FormatException and returns string.Empty
            Assert.That(decoded, Is.EqualTo(new Tuple<string,string>(null, null)));
        }

        [Test]
        public void Decode_FuzzTest_RandomStrings()
        {
            const int testCount = 10000;

            for (var i = 0; i < testCount; i++)
            {
                var caseId = _random.Next(1, 100000000).ToString();
                var hash = GenerateRandomHash();
                var original = caseId+".desc."+hash+".pdf";

                // 1. Encode
                var encoded = ConvertToFileReactModel.ConvertFileNameToUrlSafeFileKey(original);
                Assert.That(encoded, Does.Not.Contain("="), "Encoded string must not contain padding.");
                Assert.That(encoded, Does.Not.Contain("+"), "Encoded string must not contain '+' symbol.");
                Assert.That(encoded, Does.Not.Contain("/"), "Encoded string must not contain '/' symbol.");

                // 2. Decode
                var decoded = ConvertToFileReactModel.ConvertUrlSafeFileKeyToFileNameParts(encoded);

                // 3. Verify
                Assert.That(decoded.Item1, Is.EqualTo(caseId), $"Fuzz test failed on iteration {i}. Original: '{original}' | Encoded: '{encoded}' | Decoded: '{decoded}'");
                Assert.That(decoded.Item2, Is.EqualTo(hash), $"Fuzz test failed on iteration {i}. Original: '{original}' | Encoded: '{encoded}' | Decoded: '{decoded}'");
            }
        }
    }
}