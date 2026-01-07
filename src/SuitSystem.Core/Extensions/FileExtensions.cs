using System;
using System.Security.Cryptography;

using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;

namespace SuitSystem.Core.Extensions
{
	public static class FileExtensions
	{
		public static string GetFileHash(this string filePath, bool inMemory = true)
		{
			var fileSystemService = inMemory ? IoCUtility.GetInstance<IFileSystemService>() : IoCUtility.GetInstance<FileSystemService>();
			if (!fileSystemService.FileExists(filePath))
			{
				return "";
			}
			using (var md5 = MD5.Create())
			{
				using (var stream = fileSystemService.OpenRead(filePath))
				{
					return BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", string.Empty);
				}
			}
		}
	}
}