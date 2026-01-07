using System;
using System.Security.Cryptography;

namespace SuitSystem.Core.Extensions
{
	public static class ByteArrayExtensions
	{
		public static string GetHashForUseInFileName(this byte[] byteArray)
		{
			string hash;
			using (var sha1 = SHA1.Create())
			{
				hash = BitConverter.ToString(sha1.ComputeHash(byteArray)).Replace("-", string.Empty);
			}
			return hash;
		}
	}
}