using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Threading;

using MediatR;

using MvbaCore.ApplicationConfiguration;

using NHibernate;
using NHibernate.Engine;
using NHibernate.Exceptions;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.RavenDataUpdaters;
using SuitSystem.Core.Service.Accumail;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.AAA
{
	[AttributeUsage(AttributeTargets.Method)]
	public class TestSuiteSetUpAttribute : Attribute
	{
	}

	[TestFixture]
	public class FirstTest : BrowserTestBase
	{
		public const string UITestErrorsPreviousTxt = "ui_test_errors.previous.txt";
		public const string UITestErrorsCurrentTxt = "ui_test_errors.txt";

		[Test][Retry(2)]
		[TestSuiteSetUp]
		public void Cleanup_before_first_run()
		{
			// do not delete this test
			// it must be the first test run

            // ensure items are in ravendb
            IoCUtility.GetInstance<RavenDataUpdater_0052_AddCounties>().Update();
            IoCUtility.GetInstance<RavenDataUpdater_0053_AddUsers>().Update();

			var mediator = IoCUtility.GetInstance<IMediator>();
			var accumailEnabled = IoCUtility.GetInstance<IApplicationConfigurationSettingProvider>().GetSettingAsBool(Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.AccumailEnabled);
			if (accumailEnabled)
			{
				var accumailService = IoCUtility.GetInstance<IAccumailService>();
				var expirationDate =  accumailService.GetExpirationDate();
				if (!expirationDate.HasValue)
				{
					Assert.Fail("AccuMail status: " + "could not get expiration date.");
				}
				var currentDate = mediator.CurrentDateTime();
				if (expirationDate.Value < currentDate)
				{
					Assert.Fail("AccuMail status: " + "Expired "+expirationDate);
				}
			}

			var tempDir = mediator.Send(new GetTempPath.Request()).Result;
			{
				var tempFiles = Directory.GetFiles(tempDir);
				if (tempFiles.Any())
				{
					Console.Error.WriteLine("Deleting "+tempFiles.Length+ " files from the temp directory: " + tempDir);
					foreach (var file in tempFiles)
					{
						File.Delete(file);
					}
				}
			}
			
			var logsDirectory = Core.Utilities.PathUtility.SuitLogs;
			Console.WriteLine("Log directory is " + logsDirectory);

			{
				var logsFiles = Directory.GetFiles(logsDirectory).ToList();
				var screenshots = logsFiles.Where(x => x.Contains("screen_")).ToList();
				if (screenshots.Any())
				{
					var today = DateTime.Now.ToString("yyyyMMdd");
					var oldScreenShots = screenshots.Where(x => !x.Contains(today)).ToList();
					foreach (var file in oldScreenShots)
					{
						File.Delete(file);
					}
				}
				logsFiles = logsFiles.Where(x => !x.Contains("screen_")).ToList();
				if (logsFiles.Any())
				{
					Console.Error.WriteLine("Deleting "+logsFiles.Count+ " files from the log directory: " + logsDirectory);
					foreach (var file in logsFiles)
					{
						File.Delete(file);
					}
				}
			}

			var messageDirectory = Core.Utilities.PathUtility.SuitMessages;

			// use this to verify that messages don't contain bad data. messages must be processed before the case, etc. are deleted.

			Console.WriteLine("Message directory is " + messageDirectory);

			var messageErrorsDirectory = Path.Combine(messageDirectory, "errors");
            Directory.CreateDirectory(messageErrorsDirectory);
			{
				var errorFiles = Directory.GetFiles(messageErrorsDirectory);
				if (errorFiles.Any())
				{
					Console.Error.WriteLine("Deleting " + errorFiles.Length + " files from the message directory: " + messageErrorsDirectory);
					foreach (var file in errorFiles)
					{
						File.Delete(file);
					}
				}
			}

            {
				// ReSharper disable once AssignNullToNotNullAttribute
				var messages = GetSetupMessages();
				while (messages.Any() && !EnvironmentExtensions.IsProgrammerBox())
				{
					Console.WriteLine("waiting for " + messages.Count + " messages to be processed");
					new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(10));
					messages = GetSetupMessages();
				}
			}

			{
				var errorFiles = Directory.GetFiles(messageErrorsDirectory);
				if (errorFiles.Any())
				{
					Console.Error.WriteLine(errorFiles.Length + " messages had errors!");
					Thread.CurrentThread.Abort();
				}
			}

			{
// ReSharper disable once AssignNullToNotNullAttribute
				var files = Directory.GetFiles(messageDirectory, "*" + Core.Messaging.Constants.MessageDataFileExtension);
				if (files.Any())
				{
					Console.Error.WriteLine("Deleting " + files.Length + " files from the message directory: " + messageDirectory);

					foreach (var file in files)
					{
						File.Delete(file);
					}
				}
			}

			{
				var messageArchiveDirectory = Path.Combine(messageDirectory, "archive");
                Directory.CreateDirectory(messageArchiveDirectory);
				var files = Directory.GetFiles(messageArchiveDirectory, "*.*");
				if (files.Any())
				{
					Console.Error.WriteLine("Deleting " + files.Length + " files from the message archive directory: " + messageArchiveDirectory);

					foreach (var file in files)
					{
						File.Delete(file);
					}
				}
			}

			{
				var files = Directory.GetFiles(messageErrorsDirectory, "*.*");
				if (files.Any())
				{
					Console.Error.WriteLine("Deleting " + files.Length + " files from the errors directory: " + messageErrorsDirectory);

					foreach (var file in files)
					{
						File.Delete(file);
					}
				}
			}


			var webLegalDocumentsDir = mediator.Send(new GetUserLegalDocumentsDirectory.Request()).Result;
			{
				var directories = Directory.EnumerateDirectories(webLegalDocumentsDir).ToArray();
				foreach (var directory in directories)
				{
					var userFiles = Directory.GetFiles(directory);
					Console.Error.WriteLine("Deleting " + userFiles.Length + " files from the user directory: " + webLegalDocumentsDir);
					foreach (var file in userFiles)
					{
						File.Delete(file);
					}
				}
			}

            {
                var downloadFiles = AngularDownloadWrapper.GetFilesInUsersDownloadDirectory(null).Where(x => x.EndsWith(".csv") || x.EndsWith(".docx")).ToList();
                if (downloadFiles.Count > 0)
                {
                    var userDownloadDir = AngularDownloadWrapper.GetUserDownloadDir();
                    Console.Error.WriteLine("Deleting " + downloadFiles.Count + " files from the user download directory: " + userDownloadDir);

                    foreach (var file in downloadFiles)
                    {
                        try
                        {
                            File.Delete(file);
                        }
                        catch (Exception)
                        {
                            // ignored
                        }
                    }
                }
            }


            // shrink log file
            try
            {
                var databaseName = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SuitSystem.DatabaseName);
                Console.WriteLine("shrinking the database log file for {0}...", databaseName);
                var shrinkLogFileSql = "use [" + databaseName + "] DBCC SHRINKFILE (N'" + databaseName + "_log' , 0, TRUNCATEONLY)";

                // 1. Get the NHibernate Session Factory 
                var sessionFactory = IoCUtility.GetInstance<ISessionFactory>();

                // Get the underlying NHibernate ServiceRegistry/ConnectionProvider
                var connectionProvider = ((ISessionFactoryImplementor)sessionFactory).ConnectionProvider;

                // 2. Obtain a direct ADO.NET connection from NHibernate's provider
                DbConnection connection = null;
                IDbCommand command = null;

                try
                {
                    // Get an open connection WITHOUT involving a Session or Transaction
                    connection = connectionProvider.GetConnection();

                    command = connection.CreateCommand();
                    command.CommandText = shrinkLogFileSql;

                    // CRITICAL: Ensure no transaction is associated. 
                    // This connection should not have one, but we are being safe.
                    if (!(command.Transaction is null))
                    {
                        throw new InvalidOperationException("The maintenance connection unexpectedly has an active transaction.");
                    }

                    // 3. Execute the command (ExecuteNonQuery is appropriate for DBCC)
                    command.ExecuteNonQuery();
                }
                catch (Exception ex) when (!(ex is GenericADOException))
                {
                    // Optionally log or wrap the exception
                    throw new GenericADOException("Error executing maintenance command.", ex);
                }
                finally
                {
                    // 4. IMPORTANT: Clean up and release the connection IMMEDIATELY
                    command?.Dispose();
                    if (!(connection is null))
                    {
                        // Release the connection back to the connection pool
                        connectionProvider.CloseConnection(connection);
                    }
                }
            }
			catch (Exception exception)
			{
				Console.WriteLine("While shrinking database caught:" + exception);
				throw;
			}

			Console.WriteLine("rebuilding indexes...");

			IoCUtility.GetInstance<IRavenDocumentStoreInitializer>().RebuildIndexes();
			RavenDbRepository.WaitForNonStaleIndexes();

			Console.WriteLine("starting tests...");

			FirstTestRun = true;
            return;

            IList<string> GetSetupMessages()
            {
                return Directory.GetFiles(messageDirectory, "*" + Core.Messaging.Constants.MessageDataFileExtension)
                    .Where(x => x.Contains($"_{nameof(Hold)}_") || 
                                x.Contains($"_{nameof(Office)}_") || 
                                x.Contains($"_{nameof(User)}_") || 
                                x.Contains($"_{nameof(County)}_") || 
                                x.Contains($"_{nameof(Jurisdiction)}_"))
                    .ToList();
            }
        }
	}
}