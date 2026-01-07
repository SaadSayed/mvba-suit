using System;
using System.Linq;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence.RavenDb;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Utilities.DatabaseRebuild
{
	[TestFixture]
	public class DatabaseBuilder
	{
		[SetUp]
		public void SetUp()
		{
			Bootstrapper.Bootstrap();
		}

		[Test][Retry(2)]
		public void Should_drop_the_schema_and_create_the_database_for_the_given_configuration_with_all_the_tables()
		{
			ClearMessages();

			var path = PathUtility.DatabaseInitializationScripts;
			if (path is null)
			{
				Assert.Fail("Unable to find the database initialization scripts folder.");
			}
			else
			{
				IoCUtility.GetInstance<RunDatabaseInitializationScripts>().Run(path);
			}
		}

		private static void ClearMessages()
		{
			var messageDirectory = PathUtility.SuitMessages;

			{
				var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var dataFiles = mediator.Send(new GetFileList.Request(messageDirectory, "*" + Constants.MessageDataFileExtension)).Result;
				foreach (var file in dataFiles)
				{
					fileSystemService.DeleteFile(file);
				}

				var requestFiles = mediator.Send(new GetFileList.Request(messageDirectory, "*" + Constants.MessageHeaderFileExtension)).Result;
				foreach (var file in requestFiles)
				{
					fileSystemService.DeleteFile(file);
				}

				var ravenDbMessageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>();
				var waitingImportRequests = ravenDbMessageRepository
					.GetNextIgnoreRunAfter()
					.ToList();
				if (!waitingImportRequests.Any())
				{
					Console.WriteLine(nameof(DatabaseBuilder) + " - NO import requests found in ravendb");
				}
				while (waitingImportRequests.Any())
				{
					Console.WriteLine(nameof(DatabaseBuilder)+" removing "+waitingImportRequests.Count+" import requests from ravendb");
					foreach (var request in waitingImportRequests)
					{
						ravenDbMessageRepository.Delete(request);
					}
					waitingImportRequests = ravenDbMessageRepository
						.GetNextIgnoreRunAfter()
						.ToList();
				}
			}
		}
	}
}