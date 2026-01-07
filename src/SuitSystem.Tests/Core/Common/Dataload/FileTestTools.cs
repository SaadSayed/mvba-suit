using System.IO;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Tests.Core.Common.Dataload
{
	public static class FileTestTools
	{
		public static string LoadClientDataIntoMemory(string dataDir, string clientDataFileName, [CanBeNull] string zipFileName = null, [CanBeNull] string destinationDir=null)
		{
			if (destinationDir is null)
			{
				destinationDir = dataDir;
			}
			var dataFile = Path.Combine(dataDir, clientDataFileName);
			if (File.Exists(dataFile))
			{
				CopyFileFromDiskToMemory(dataFile, destinationDir);
			}
			else
			{
				if (zipFileName is null)
				{
					zipFileName = clientDataFileName + ".7z";
				}

				var zipFilePath = Path.Combine(dataDir, zipFileName);
				if (!File.Exists(zipFilePath))
				{
					zipFilePath = dataFile.Replace(Path.GetExtension(clientDataFileName), ".7z");
				}
				ExtractFileFrom7Zip(clientDataFileName, zipFilePath, destinationDir, true);
			}

			dataFile = Path.Combine(destinationDir, clientDataFileName);
			return dataFile;
		}

		public static void ExtractFileFrom7Zip(string fileName, string zipFileName, string destinationDir, bool inMemory)
		{
			var destinationPath = Path.Combine(destinationDir, fileName);
			var fileSystemService = inMemory?IoCUtility.GetInstance<IFileSystemService>():IoCUtility.GetInstance<FileSystemService>();
			fileSystemService.DeleteFile(destinationPath);
			var mediator = IoCUtility.GetInstance<IMediator>();
			var streamWriter = fileSystemService.CreateFile(destinationPath, EncodingExtensions.UTF8EncodingWithoutByteOrderMarker);
			mediator.Send(new ExtractFileFrom7ZipArchiveToStream.Request(zipFileName, fileName, streamWriter.BaseStream)).Wait();
		}

		public static void CopyFileFromDiskToMemory(string fullPath, [CanBeNull] string destinationDir=null)
		{
			if (destinationDir is null)
			{
				destinationDir = Path.GetDirectoryName(fullPath);
			}
			using (var source = new FileSystemService().OpenRead(fullPath))
			{
				// ReSharper disable AssignNullToNotNullAttribute
				var outputPath = Path.Combine(destinationDir, Path.GetFileName(fullPath));
				// ReSharper restore AssignNullToNotNullAttribute
				using (var dest = IoCUtility.GetInstance<IFileSystemService>().CreateFile(outputPath, Encoding.UTF8).BaseStream)
				{
					source.CopyTo(dest);
				}
			}
		}

		public static void CopyFileFromMemoryToDisk(string inMemoryFilePath, string diskFilePath)
		{
			using (var source = IoCUtility.GetInstance<IFileSystemService>().OpenRead(inMemoryFilePath))
			{
				using (var dest = new FileSystemService().CreateFile(diskFilePath).BaseStream)
				{
					source.CopyTo(dest);
				}
			}
		}
	}
}