using System;
using System.IO;

using MediatR;

using SevenZip;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;

namespace SuitSystem.Core.Infrastructure.Messaging
{
	public static class SevenZipHelper
	{
		private static bool _initialized7Zip;

		public static SevenZipCompressor CreateCompressor()
		{
			Initialize7Zip();

			var mediator = IoCUtility.GetInstance<IMediator>();
			var temporaryPath = mediator.Send(new GetTempPath.Request()).Result;
			var compressor = new SevenZipCompressor(temporaryPath)
			{
				ArchiveFormat = OutArchiveFormat.SevenZip,
				CompressionLevel = CompressionLevel.High
			};
			return compressor;
		}

		public static void Initialize7Zip()
		{
			if (!_initialized7Zip)
			{
				var dllName = IntPtr.Size == 8 ? "7za64.dll" : "7za.dll";
				var currentDomainBaseDirectory = GetDllDirectory(dllName);
				SevenZipBase.SetLibraryPath(Path.Combine(currentDomainBaseDirectory, dllName));
				_initialized7Zip = true;
			}
		}

		private static string GetDllDirectory(string dllName)
		{
			var currentDomainBaseDirectory = AppDomain.CurrentDomain.BaseDirectory;
			if (File.Exists(Path.Combine(currentDomainBaseDirectory, dllName)))
			{
				return currentDomainBaseDirectory;
			}

			var binDirectory = Path.Combine(currentDomainBaseDirectory, "bin");
			if (File.Exists(Path.Combine(binDirectory, dllName)))
			{
				return currentDomainBaseDirectory;
			}
			var debugDir = Path.Combine(binDirectory, "Debug");
			if (Directory.Exists(debugDir) &&
			    File.Exists(Path.Combine(debugDir, dllName)))
			{
				return debugDir;
			}

			var releaseDir = Path.Combine(binDirectory, "Release");
			if (Directory.Exists(releaseDir) &&
			    File.Exists(Path.Combine(releaseDir, dllName)))
			{
				return releaseDir;
			}

			throw new ArgumentException("Cannot find "+dllName+" under "+ currentDomainBaseDirectory);
		}
	}
}