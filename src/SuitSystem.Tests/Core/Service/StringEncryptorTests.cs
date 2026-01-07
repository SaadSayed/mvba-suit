using System.Diagnostics.CodeAnalysis;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Service;

namespace SuitSystem.Tests.Core.Service
{
	[UsedImplicitly]
	public class StringEncryptorTests
	{
		[TestFixture]
		public class When_asked_to_decrypt_a_string
		{
			[Test][Retry(2)]
			// ReSharper disable once IdentifierTypo
			public void Given__EH8kl2BRFJLkQHwHq5pdRQ_EQUAL_EQUAL__and_salt_1__should_get_Hello_World()
			{
				const string input = "EH8kl2BRFJLkQHwHq5pdRQ==";
				const string expected = "Hello World";
				// ReSharper disable once IdentifierTypo
				var decryptor = new DecryptString();
				var result = decryptor.Decrypt(input, 1);
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given__UrUlJeQ8fgmVxCOjDdFAjg_EQUAL_EQUAL__and_salt_2__should_get_Hello_World()
			{
				const string input = "UrUlJeQ8fgmVxCOjDdFAjg==";
				const string expected = "Hello World";
				// ReSharper disable once IdentifierTypo
				var decryptor = new DecryptString();
				var result = decryptor.Decrypt(input, 2);
				result.ShouldBeEqualTo(expected);
			}
		}

		[TestFixture]
		[SuppressMessage("ReSharper", "IdentifierTypo")]
		public class When_asked_to_encrypt_a_string
		{
			[Test][Retry(2)]
			public void Given__Hello_World__and_salt_10__should_get__GhxSuaoDs9SAUlbi3xmUZQ_EQUAL_EQUAL()
			{
				const string input = "Hello World";
				const int salt = 10;
				const string expected = "GhxSuaoDs9SAUlbi3xmUZQ==";
				var encryptor = new EncryptString();
				var result = encryptor.Encrypt(input, salt);
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given__Hello_World__and_salt_1__should_get__EH8kl2BRFJLkQHwHq5pdRQ_EQUAL_EQUAL()
			{
				const string input = "Hello World";
				const int salt = 1;
				const string expected = "EH8kl2BRFJLkQHwHq5pdRQ==";
				var encryptor = new EncryptString();
				var result = encryptor.Encrypt(input, salt);
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given__Hello_World__and_salt_2__should_get__UrUlJeQ8fgmVxCOjDdFAjg_EQUAL_EQUAL()
			{
				const string input = "Hello World";
				const int salt = 2;
				const string expected = "UrUlJeQ8fgmVxCOjDdFAjg==";
				var encryptor = new EncryptString();
				var result = encryptor.Encrypt(input, salt);
				result.ShouldBeEqualTo(expected);
			}
		}
	}
}