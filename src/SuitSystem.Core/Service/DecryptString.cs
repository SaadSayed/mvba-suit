using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class DecryptString : RequestHandler<DecryptString.Request, string>
    {
        private readonly byte[] _iv;
        private readonly byte[] _key;

        [DebuggerStepThrough]
        public DecryptString()
        {
            _key = Guid.Parse(EncryptString.KeyStr).ToByteArray();
            _iv = Guid.Parse(EncryptString.InitializationVectorStr).ToByteArray();
        }

        public string Decrypt(string encryptedText, int salt)
        {
            var nonBase64Encoded = EncryptString.Base64Decode(encryptedText);
            using (var provider = Aes.Create())
            {
                provider.Key = _key;
                provider.IV = EncryptString.SaltBytes(salt, _iv);
                var decryptor = provider.CreateDecryptor(provider.Key, provider.IV);
                var decrypted = EncryptString.Transform(nonBase64Encoded, decryptor);
                return Encoding.ASCII.GetString(decrypted);
            }
        }

        protected override string Handle(Request request)
        {
            return Decrypt(request.EncryptedText, request.Salt);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string encryptedText, int salt)
            {
                EncryptedText = encryptedText;
                Salt = salt;
            }

            public string EncryptedText { get; }
            public int Salt { get; }
        }
    }
}