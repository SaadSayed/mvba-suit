using System;
using System.Security.Cryptography;

using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;

namespace SuitSystem.Tests.Dataload.Dataload
{
	internal static class FileNameExtensions
	{
		public static string GetFileHash(string filePath, bool realFileSystem)
		{
			var fileSystemService = realFileSystem ? new FileSystemService() : IoCUtility.GetInstance<IFileSystemService>();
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