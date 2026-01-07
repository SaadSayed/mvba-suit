using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class EncryptString : RequestHandler<EncryptString.Request, string>
    {
        internal const string KeyStr = "36284553-499A-47F1-AC58-BDFE574D921D";
        internal const string InitializationVectorStr = "962BDA0D-97AD-4770-9EF6-EA1A1878E9CF";

        // based on http://stackoverflow.com/questions/212510/what-is-the-easiest-way-to-encrypt-a-password-when-i-save-it-to-the-registry

        private readonly byte[] _iv;
        private readonly byte[] _key;

        [DebuggerStepThrough]
        public EncryptString()
        {
            _key = Guid.Parse(KeyStr).ToByteArray();
            _iv = Guid.Parse(InitializationVectorStr).ToByteArray();
        }

        public string Encrypt(string plainText, int salt)
        {
            var plainBytes = Encoding.UTF8.GetBytes(plainText);

            using (var aes = Aes.Create())
            {
                // NOTE: aes.BlockSize is always 128 bits, so IV must be 16 bytes.
                aes.Key = _key;
                aes.IV = SaltBytes(salt, _iv);

                var cipherBytes = Transform(plainBytes, aes.CreateEncryptor());

                return Convert.ToBase64String(cipherBytes);
            }
        }

        public static byte[] Base64Decode(string text)
        {
            return Convert.FromBase64String(text);
        }
        
        public static byte[] SaltBytes(int salt, IEnumerable<byte> bytes)
        {
            var saltBytes = Encoding.ASCII.GetBytes(salt.ToString()).Concat(bytes).Take(16).ToArray();
            return saltBytes;
        }

        public static byte[] Transform(byte[] input, ICryptoTransform transform)
        {
            var stream = new MemoryStream();
            using (var cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Write))
            {
                cryptoStream.Write(input, 0, input.Length);
                cryptoStream.FlushFinalBlock();

                return stream.ToArray();
            }
        }

        protected override string Handle(Request request)
        {
            return Encrypt(request.PlainText, request.Salt);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string plainText, int salt)
            {
                PlainText = plainText;
                Salt = salt;
            }

            public string PlainText { get; }
            public int Salt { get; }
        }
    }
}