using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Threading;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;
using MvbaCore.Services;

using NHibernate;

using NUnit.Framework;

using Raven.Client.Documents;
using Raven.Client.Documents.Operations;
using Raven.Client.Documents.Queries;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.PostDocumentGenerationEvents;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Web;

using Tests.Fakes;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Tests.Dataload
{
	[AttributeUsage(AttributeTargets.Method)]
	[UsedImplicitly]
	public class AfterEachFailedTestAttribute : Attribute
	{
	}

	public abstract class DataloadTestBase
	{
		private static bool _rebuiltRavenIndexes;


		/// <summary>
		/// Call this after doing work in the inheriting method
		/// </summary>
		protected virtual void AfterEachTest()
		{
		}

		[TearDown]
		public void AfterEachTestInternal()
		{
			try
			{
				AfterEachTest();
			}
			finally
			{
				var messageDirectory = PathUtility.SuitMessages;
				// use this to verify that messages don't contain bad data. messages must be processed before the case, etc. are deleted.
				new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(250));

// ReSharper disable once AssignNullToNotNullAttribute
				var ravenDbMessageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>();
				var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
				var messages = ravenDbMessageRepository.GetNextIgnoreRunAfter().ToList();
				while (messages.Any())
				{
					foreach (var message in messages)
					{
						ravenDbMessageRepository.Delete(message);
					}

					messages = ravenDbMessageRepository.GetNextIgnoreRunAfter().ToList();
				}

				var mediator = IoCUtility.GetInstance<IMediator>();
				var dataFiles = mediator.Send(new GetFileList.Request(messageDirectory, "*" + SuitSystem.Core.Messaging.Constants.MessageDataFileExtension)).Result;
				foreach (var file in dataFiles)
				{
					fileSystemService.DeleteFile(file);
				}

				var requestFiles = mediator.Send(new GetFileList.Request(messageDirectory, "*" + SuitSystem.Core.Messaging.Constants.MessageHeaderFileExtension)).Result;
				foreach (var file in requestFiles)
				{
					fileSystemService.DeleteFile(file);
				}

				if (EnvironmentExtensions.IsBuildServer())
				{
					Console.WriteLine();
				}
			}
		}

		/// <summary>
		/// Call this after doing work in the inheriting method
		/// </summary>
		protected virtual void AfterLastTest()
		{
		}

		[SetUp]
		public void BeforeEachTest()
		{
			if (!WaitedForMessages)
			{
				WaitForMessages();
				WaitedForMessages = true;
			}
			Before_Each_Test();
		}

		private static void WaitForMessages()
		{
			var messageDirectory = PathUtility.SuitMessages;
			var messages = Directory.GetFiles(messageDirectory, "*" + SuitSystem.Core.Messaging.Constants.MessageDataFileExtension);
			while (messages.Any() && !EnvironmentExtensions.IsProgrammerBox())
			{
				Console.WriteLine("waiting for " + messages.Length + " messages to be processed");
				new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(10));
				messages = Directory.GetFiles(messageDirectory, "*" + SuitSystem.Core.Messaging.Constants.MessageDataFileExtension);
			}
		}

		public static bool WaitedForMessages { get; set; }

		/// <summary>
		/// Call this before doing work in the inheriting method
		/// </summary>
		protected virtual void Before_Each_Test()
		{
		}

		/// <summary>
		/// Call this before doing work in the inheriting method
		/// </summary>
		protected virtual void Before_First_Test()
		{
		}

		protected static void ClearRavenDb()
		{
			using (var session = IoCUtility.GetInstance<IRavenDbRepository>().OpenSessionForUpdate)
			{
				var documentStore = session.Advanced.DocumentStore;

				ClearRavenDb(documentStore);
			}
		}

		private static void ClearRavenDb(IDocumentStore documentStore)
		{
			DropIndex<RavenBankruptcyCase>(documentStore);
			DropIndex<RavenSuitCase>(documentStore);
			DropIndex<SuitSystem.Core.Service.EnterpriseData.Dataload>(documentStore);
			DropIndex<RavenBatch>(documentStore);
			DropIndex<OneOffEnterprisePropertyAccount>(documentStore);
			DropIndex<EnterprisePropertyAccount>(documentStore);
			DropIndex<UserSessionInfo>(documentStore);
			DropIndex<RavenWorkOrder>(documentStore);
			DropIndex<MessageRequest>(documentStore);
			DropIndex<RavenWorkOrder>(documentStore);
			DropIndex<RavenLetterTemplate>(documentStore);
			DropIndex<RavenJurisdictionMassMailDefault>(documentStore);
			DropIndex<JurisdictionDataloadMappingCodes>(documentStore);
		}

		private static void DropIndex<T>(IDocumentStore documentStore)
			where T : IHaveStringId
		{
			try
			{
				using (var session = documentStore.OpenSession())
				{
					documentStore.Operations
						.Send(
							new DeleteByQueryOperation(new IndexQuery
                            {
								Query = session.Query<T>().ToString()
							}))
						;
					session.SaveChanges();
				}
			}
			catch (InvalidOperationException ex)
			{
				if (!ex.Message.Contains("There is no index named: Raven/"))
				{
					throw;
				}
			}
		}

		[OneTimeSetUp]
		public void FixtureSetup()
		{
			Bootstrapper.Bootstrap();
			InjectFakes();

			var windowsIdentity = WindowsIdentity.GetCurrent();
			var loginName = windowsIdentity.Name.ToLower();
			Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity("test\\" + loginName), null);

			if (!_rebuiltRavenIndexes)
			{
				IoCUtility.GetInstance<IRavenDocumentStoreInitializer>().RebuildIndexes();
				RavenDbRepository.WaitForNonStaleIndexes(0);
				_rebuiltRavenIndexes = true;
			}

			Before_First_Test();
		}

		private static void InjectFakes()
		{
			IoCUtility.EjectAllInstancesOf<IFileSystemService>();
			IoCUtility.Inject<IFileSystemService>(new FileSystemServiceFake());

			IoCUtility.EjectAllInstancesOf<IApplicationConfigurationSettingProvider>();
			IoCUtility.Inject<IApplicationConfigurationSettingProvider>(new ApplicationConfigurationSettingProviderFake());
			ApplicationConfigurationSettingProviderFake.SetSetting(ApplicationConfigurationKeys.SuitSystem.AppBase, ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.AppBase]);
			ApplicationConfigurationSettingProviderFake.SetSetting("CheckRavenPropertyAccountsForTaxes", "false");
			ApplicationConfigurationSettingProviderFake.SetSetting(ApplicationConfigurationKeys.Dataload.SuitSystemClientDataloadDirectory, ConfigurationManager.AppSettings[ApplicationConfigurationKeys.Dataload.SuitSystemClientDataloadDirectory]);
			ApplicationConfigurationSettingProviderFake.SetSetting(ApplicationConfigurationKeys.SuitSystem.DatabaseServerName, ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.DatabaseServerName]);
			ApplicationConfigurationSettingProviderFake.SetSetting(ApplicationConfigurationKeys.SuitSystem.DatabaseName, ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.DatabaseName]);
			var realAccumailServiceUrl = ConfigurationManager.AppSettings[Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.ServiceUrl];
			ApplicationConfigurationSettingProviderFake.SetSetting(Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.ServiceUrl, realAccumailServiceUrl);
			ApplicationConfigurationSettingProviderFake.SetSetting(ApplicationConfigurationKeys.Dataload.CsvArchiveDir, "RavenDBExports");
			ApplicationConfigurationSettingProviderFake.SetSetting(Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.AccumailEnabled, ConfigurationManager.AppSettings[Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.AccumailEnabled]);

			IoCUtility.EjectAllInstancesOf<ISystemService>();
			IoCUtility.Inject<ISystemService>(new SystemServiceFake());
			IoCUtility.Inject(new ExtractFileFrom7ZipArchiveToStream());
		}

		[OneTimeTearDown]
		public void FixtureTearDown()
		{
			AfterLastTest();
		}

		protected static IEnumerable<T> GetAll<T>()
			where T : DomainEntity<T>
		{
			var repository = IoCUtility.GetInstance<IRepository>();
			var session = IoCUtility.GetInstance<IUnitOfWork>().CurrentSession;

			foreach (var entity in repository.GetAll<T>())
			{
				try
				{
					session.Refresh(entity);
				}
				catch (KeyNotFoundException)
				{
					continue;
				}
				catch (UnresolvableObjectException)
				{
					continue;
				}

				yield return entity;
			}
		}

		public static void ProcessMessages()
		{
			ProcessMessages(Array.Empty<MessagePriority>(), null);
		}

		public static void ProcessMessages(params Type[] additionalMessageRequestTypes)
		{
			ProcessMessages(null, additionalMessageRequestTypes);
		}

		public static void ProcessMessages(params MessagePriority[] additionalMessagePriorities)
		{
			ProcessMessages(additionalMessagePriorities, null);
		}

		public static void ProcessMessages([CanBeNull] MessagePriority[] additionalMessagePriorities, [CanBeNull] Type[] additionalMessageRequestTypes)
		{
			var messageHandlers = new IMessageHandler[]
			{
				IoCUtility.GetInstance<DocumentGenerationMessageHandler>(),
			};
			var messageRequestTypesToHandle = new[]
			{
				typeof(UpdateCaseEventRecordAsync.Request),
				typeof(StartDataloadLoadAsync.Request),
				typeof(AddCommentToMultipleAccountsAsync.Request)
			}.Concat(additionalMessageRequestTypes ?? Type.EmptyTypes).ToArray();
			var ravenDbMessageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>();
			var priorities = new[]
			{
				MessagePriority.MediatRSlow,
				MessagePriority.MediatRRegular,
				MessagePriority.MediatRFast
			}.Concat(additionalMessagePriorities ?? Array.Empty<MessagePriority>()).ToArray();
			RavenDbRepository.WaitForNonStaleIndexes(0);
			var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
			var messages = ravenDbMessageRepository.GetNextIgnoreRunAfter(priorities).ToList();
			var timer = new Stopwatch();
			timer.Start();
			var previousMinute = 0;
			while (messages.Any())
			{
				foreach (var message in messages)
				{
					var currentMinute = timer.Elapsed.Minutes;
					if (currentMinute > previousMinute)
					{
						previousMinute = currentMinute;
						Console.Error.WriteLine("-- still looping after "+currentMinute+" minutes, have "+messages.Count+" message"+(messages.Count!=1 ? "s" :""));
					}
					if (fileSystemService.FileExists(message.Data))
					{
						if (message.TaskType == (int)MessageTaskType.MediatR)
						{
							var messageObjectType = Type.GetType(message.TypeOfData);
							if (messageRequestTypesToHandle.Contains(messageObjectType))
							{
								IRequest<Notification<ResultType>> messageObject;
								using (var stream = fileSystemService.OpenRead(message.Data))
								{
									messageObject = (IRequest<Notification<ResultType>>)JsonReaderWriter.DeserializeFromJsonStream(stream, messageObjectType);
								}

								var notification = IoCUtility.GetInstance<IMediator>().Send(messageObject).Result;
								if (notification.Item == ResultType.Error)
								{
									Assert.Fail(message.Id+" failed: "+ notification);
								}
							}
						}
						else
						{
							var handler = messageHandlers.FirstOrDefault(x => x.CanHandle(message));
                            handler?.Handle(message, message.Data);
                        }
					}

					Console.WriteLine("Processed "+message.Id);
					ravenDbMessageRepository.Delete(message);
				}
				RavenDbRepository.WaitForNonStaleIndexes(0);
				messages = ravenDbMessageRepository.GetNextIgnoreRunAfter(priorities).ToList();
			}
		}
	}
}