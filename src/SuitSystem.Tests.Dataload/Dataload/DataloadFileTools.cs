using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Tests.Core.Common.Dataload;

namespace SuitSystem.Tests.Dataload.Dataload
{
	public static class DataloadFileTools
	{


		public static string LoadExpectedMapoutFileIntoMemory(string expectedFileName, string dataDir)
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var expectedFilePath = Path.Combine(dataDir, expectedFileName);
			var expectedFilePathInTemp = Path.Combine(mediator.Send(new GetTempPath.Request()).Result, expectedFileName);
			if (File.Exists(expectedFilePathInTemp))
			{
				try
				{
					File.Delete(expectedFilePathInTemp);
				}
				catch
				{
					new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(3));
				}
			}
				
			if (!File.Exists(expectedFilePath))
			{
				expectedFilePath = expectedFilePathInTemp;
				var zipFileName = Path.Combine(dataDir, expectedFileName + ".7z");
				FileTestTools.ExtractFileFrom7Zip(expectedFileName, zipFileName, mediator.Send(new GetTempPath.Request()).Result, false);
			}
			else
			{
				FileTestTools.CopyFileFromDiskToMemory(expectedFilePath);
			}

			return expectedFilePath;
		}

		public static void CompareMapoutFiles(string expectedFilePath, string actualFileName, string dataDir, string expectedFileName, [CanBeNull] string expectedFileNameSuffix=null)
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var expectedHash = FileNameExtensions.GetFileHash(expectedFilePath, true);
			var actualHash = FileNameExtensions.GetFileHash(actualFileName, false);
			var expectedFilePathInTempDir = Path.Combine(mediator.Send(new GetTempPath.Request()).Result, expectedFileName);
			if (actualHash != expectedHash)
			{
				var actualFileNameOnPhysicalDisk = expectedFileNameSuffix is null ? actualFileName : actualFileName.Replace(".txt","."+expectedFileNameSuffix+".txt");
				FileTestTools.CopyFileFromMemoryToDisk(actualFileName, actualFileNameOnPhysicalDisk);
				if (!File.Exists(expectedFilePathInTempDir))
				{
					FileTestTools.CopyFileFromMemoryToDisk(expectedFilePath, expectedFilePathInTempDir);
				}

				actualHash.ShouldBeEqualTo(expectedHash, "Converted mapout files differ for " + actualFileNameOnPhysicalDisk + " -- expected " + expectedHash);
			}
			else
			{
				// ReSharper disable once AssignNullToNotNullAttribute
				var actualFileInTempDir = Path.Combine(mediator.Send(new GetTempPath.Request()).Result, Path.GetFileName(actualFileName));
				try
				{
					File.Delete(actualFileInTempDir);
				}
				catch
				{
				}

				try
				{
					File.Delete(expectedFilePathInTempDir); // unzipped file
				}
				catch
				{
				}
			}
		}

		public static void DisplayNonInfoMessages(Tuple<string, Notification> notification)
		{
			var infosSeen = new HashSet<string>();
			foreach (var info in notification.Item2.Messages.Where(x => x.Severity != NotificationSeverity.Info))
			{
				if (!infosSeen.Add(info.Message))
				{
					continue;
				}

                Console.Error.WriteLine(info.Message);
			}
		}

		public static void DisplayNonInfoMessages(Notification notification)
		{
			var infosSeen = new HashSet<string>();
			foreach (var info in notification.Messages.Where(x => x.Severity != NotificationSeverity.Info))
			{
				if (!infosSeen.Add(info.Message))
				{
					continue;
				}

                Console.Error.WriteLine(info.Message);
			}
		}
	}
}