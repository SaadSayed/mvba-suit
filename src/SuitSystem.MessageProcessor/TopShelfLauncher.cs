using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;
using MvbaCore.Logging;
using MvbaCore.Services;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;

using Topshelf;
using Topshelf.ServiceConfigurators;

namespace SuitSystem.MessageProcessor
{
	public interface ITopShelfLauncher
	{
		void Launch(string sourcePath, string serviceName, string displayName, string runAsUsername, string runAsPassword, string[] args, bool iocInitialized);
	}

	[UsedImplicitly]
	public class TopShelfLauncher : ITopShelfLauncher
	{
		private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

		private readonly IFileSystemService _fileSystemService;

		public TopShelfLauncher(
			IFileSystemService fileSystemService)
		{
			_fileSystemService = fileSystemService;
		}

		public void Launch(string sourcePath, string serviceName, string displayName, string runAsUsername, string runAsPassword, string[] args, bool iocInitialized)
		{
			var installing = args.Length > 0 && args.Any(x => x == "install");
			var uninstalling = args.Length > 0 && args.Any(x => x == "uninstall");

			if (installing)
			{
				Log("installing " + serviceName + " " + ((AssemblyInformationalVersionAttribute)Assembly.GetAssembly(typeof(Program)).GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false)[0]).InformationalVersion + " from " + sourcePath, iocInitialized);
			}
			else if (uninstalling)
			{
				Log("uninstalling " + serviceName + " " + ((AssemblyInformationalVersionAttribute)Assembly.GetAssembly(typeof(Program)).GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false)[0]).InformationalVersion, iocInitialized);
			}
			else
			{
				Log("starting " + serviceName, iocInitialized);
			}

			if (installing)
			{
				if (!Directory.Exists(sourcePath))
				{
					Log("creating directory " + sourcePath, iocInitialized);
					Directory.CreateDirectory(sourcePath);
				}
			}

			var doneConfiguring = false;
			var host = HostFactory.New(c =>
			{
                c.SetServiceName(displayName);
				c.Service((Action<ServiceConfigurator<IMessageWatcher[]>>)Callback);
				c.RunAsLocalSystem();

				c.SetDescription("Runs " + displayName + ".");
				c.SetDisplayName(displayName);
				c.SetServiceName(serviceName);
				c.RunAs(runAsUsername, runAsPassword);
				c.StartAutomaticallyDelayed();
				doneConfiguring = true;
                return;

                void Callback(ServiceConfigurator<IMessageWatcher[]> s)
                {
                    s.ConstructUsing(x => ConstructServices(sourcePath));
                    s.WhenStarted(StartServices);
                    s.WhenStopped(StopServices);
                }
            });

			while (!doneConfiguring)
			{
				Thread.Yield();
			}

			try
			{
				host.Run();
			}
			catch (Exception exception)
			{
				aeridyAndDeveloperLogger.Error("Exception launching message processor: " + exception.Message, exception);
				throw;
			}
		}

		private static void Log(string message, bool iocInitialized)
		{
			Console.WriteLine(message);
#if DEBUG
			if (!iocInitialized || EnvironmentExtensions.IsProgrammerBox())
			{
				return;
			}
#endif
			aeridyAndDeveloperLogger.Info(message);
		}

		private static bool StartServices(IMessageWatcher[] messageWatchers, HostControl hostControl)
		{
			foreach (var messageWatcher in messageWatchers)
			{
				hostControl.RequestAdditionalTime(TimeSpan.FromSeconds(10));
				messageWatcher.Start();
			}
			return true;
		}

		private static void StopServices(IList<IMessageWatcher> messageWatchers)
		{
			foreach (var messageWatcher in messageWatchers)
			{
				messageWatcher.Stop();
			}
		}

		private IMessageWatcher[] ConstructServices(string messageDir)
		{
			var documentGenerationAndEfilingMisc = new[] // thread 0
					{
						MessagePriority.GenerateDocumentInBackground,       // 500 - distributed across 2 threads  <- highest priority on this thread   
                        MessagePriority.EFileTexasHandleCaseFilingResponse, // 610 - moved from efiling queue b/c gets backed up behind submit
                        MessagePriority.AddAttorneyToFirmServiceContactListAsync,   // 620
                        MessagePriority.UpdateEFilingStatusAsync,           // 650
                        MessagePriority.UpdateServiceContactInfoAsync,      // 660
                        MessagePriority.MediatRRegular,                     // 3100
					};
			var dataloadAndMassMailAndEFilingSubmit = new[] // thread 1
					{
                        MessagePriority.GetEFileTexasCaseAsync,             // 100 - distributed across 2 threads
                        MessagePriority.GenerateDocumentInBackground,       // 500 - distributed across 2 threads
                        MessagePriority.SubmitEFileTexasCaseFilingAsync,    // 600
                        MessagePriority.UpdateRavenDbTaxesAsync,            // 800
						MessagePriority.SaveStatistic,                      // 1150
                        MessagePriority.StartDataloadLoadAsync,             // 1200
                        MessagePriority.PutDataloadOnlineAsync,             // 2100
                        MessagePriority.PopulateDataloadSummaryAsync,       // 2110
                        MessagePriority.PopulateRavenDbBTotalsReportAsync,  // 2120
                        MessagePriority.MediatRSlow,                        // 3200
                        MessagePriority.DeleteAccountsFromOldDataLoadsInJurisdiction, //5010
					};

            // thread 2
			var defaultQueueMessages = Enum.GetValues(typeof(MessagePriority)).Cast<MessagePriority>()
				.Where(x => !documentGenerationAndEfilingMisc.Contains(x))
				.Where(x => !dataloadAndMassMailAndEFilingSubmit.Contains(x))
                .Concat(new []
                {
                    MessagePriority.GetEFileTexasCaseAsync,                 // 100 - distributed across 2 threads
                })  
                .ToArray();

            var errorDirectory = EnsureDirectoryExists(messageDir, "Errors");
			EnsureDirectoryExists(messageDir, "Archive");


			// processes are on different threads so need their own instances instead of a shared ones
			// in order to prevent deadlocks when calling MediatR

			var watchFileSystemMoveMessageToRavenDb = new WatchFileSystemMoveMessageToRavenDb(messageDir, errorDirectory, IoCUtility.GetInstance<IFileSystemService>(), IoCUtility.GetInstance<IRavenDbSaveService>(), IoCUtility.GetInstance<IMediator>());
			var watchers = new IMessageWatcher[]
			{
				watchFileSystemMoveMessageToRavenDb,
                new ProcessRavenDbMessages(0, documentGenerationAndEfilingMisc),
				new ProcessRavenDbMessages(1, dataloadAndMassMailAndEFilingSubmit),
                new ProcessRavenDbMessages(2, defaultQueueMessages),
			};
			watchFileSystemMoveMessageToRavenDb.LoadFileMessageRequestsIntoRavenDb(false, true);
			return watchers;
		}

		private string EnsureDirectoryExists(string messageDir, string subDirectory)
		{
			var directory = Path.Combine(messageDir, subDirectory);
			if (!_fileSystemService.DirectoryExists(directory))
			{
				Logger.Log(NotificationSeverity.Info, "Creating "+subDirectory+" message directory ");
				try
				{
					var dir = _fileSystemService.CreateDirectory(directory);
					Logger.Log(NotificationSeverity.Info, "Created " + subDirectory + " message directory " + dir.FullName);
				}
				catch (Exception e)
				{
					Logger.Log(NotificationSeverity.Error, "Unable to create " + subDirectory + " message directory: " + e);
				}
			}
			return directory;
		}
	}
}