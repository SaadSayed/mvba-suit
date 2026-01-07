using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;

using JetBrains.Annotations;

using log4net;

using MediatR;

using Newtonsoft.Json;

using Raven.Client.Documents;
using Raven.Client.Documents.Conventions;
using Raven.Client.Documents.Indexes;
using Raven.Client.Json.Serialization.NewtonsoftJson;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Service;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public interface IRavenDocumentStoreInitializer
	{
		string DatabaseName { get; }
		bool IsProductionRaven { get; }
		string RavenDbUrl { get; }
		Alert CreateIndexes(IDocumentStore documentStore = null);
		IDocumentStore Initialize();
        Alert RebuildIndexes(IDocumentStore documentStore = null);
	}

	[UsedImplicitly]
	public class RavenDocumentStoreInitializer : IRavenDocumentStoreInitializer
	{
		private static DocumentStore _documentStore;
		private static bool _indexesCreated;
		private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
		private readonly IMediator _mediator;

		private string _clientCertificateFileName;
		private string _databaseName;
		private bool _isProductionRaven;
		private string _ravenDbUrl;
		

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDocumentStoreInitializer(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public Alert CreateIndexes(IDocumentStore documentStore = null)
		{
			if (!_indexesCreated)
			{
#if DEBUG
				if (EnvironmentExtensions.IsProgrammerBox() || EnvironmentExtensions.IsBuildServer())
				{
//					var ravenDatabaseName = DatabaseName;
//					if (ravenDatabaseName != Environment.MachineName)
					{
						// only rebuild if machine name does not match raven database name -> not in unit test
						return RebuildIndexes(documentStore);
					}
				}
#endif
				_indexesCreated = true;
			}
			return Alert.Empty();
		}

		private string ClientCertificateFileName => _clientCertificateFileName ?? (_clientCertificateFileName = _mediator.GetApplicationConfigurationSetting(Constants.RavenDB.ClientCertificateFileName));

		public string DatabaseName => _databaseName ?? (_databaseName = _mediator.GetApplicationConfigurationSetting(Constants.RavenDB.Database));

		public IDocumentStore Initialize()
		{
			_isProductionRaven = RavenDbUrl.IndexOf("ravendb:", StringComparison.CurrentCultureIgnoreCase) != -1;
			var documentStore = CreateDocumentStore();
			return documentStore;
		}

		public bool IsProductionRaven => _isProductionRaven;
		public string RavenDbUrl => _ravenDbUrl ?? (_ravenDbUrl = _mediator.GetApplicationConfigurationSetting(Constants.RavenDB.Url));

		public Alert RebuildIndexes(IDocumentStore documentStore = null)
		{
			try
			{
				if (!EnvironmentExtensions.IsProgrammerBox() || !IsProductionRaven)
				{
					try
					{
						var store = documentStore ?? CreateDocumentStore();
						IndexCreation.CreateIndexes(typeof(BankruptcyCaseSearchIndex).Assembly, store);
					}
					catch (Exception exception)
					{
						Console.WriteLine(exception);
						throw;
					}
				}
				_indexesCreated = true;
				return Alert.Empty();
			}
			catch (Exception exception)
			{
				aeridyAndDeveloperLogger.Error("RavenDB index creation failed due to: " + exception.Message, exception);
				while (!(exception.InnerException is null))
				{
					exception = exception.InnerException;
					aeridyAndDeveloperLogger.Error("RavenDB index creation inner exception: " + exception.Message, exception);
				}
				return Alert.Failure(exception.Message, 500);
			}
		}

		private static string CheckType(Type type)
		{
			return typeof(IHaveStringId).IsAssignableFrom(type)
				? RavenDbCollectionName.GetFor(type)
				: DocumentConventions.DefaultGetCollectionName(type);
		}

		private DocumentStore CreateDocumentStore()
		{
			if (!(_documentStore is null))
			{
				return _documentStore;
			}

			var documentStore = new DocumentStore
			{
				Urls = new[] { RavenDbUrl },
				Database = DatabaseName,
				Conventions =
				{
					Serialization = new NewtonsoftJsonSerializationConventions
					{
						CustomizeJsonSerializer = CustomJsonSerializer
					}
				}
			};

            var isRavenRunningUsingTls = RavenDbUrl.IndexOf("https", StringComparison.CurrentCultureIgnoreCase) != -1;

			if (isRavenRunningUsingTls)
			{
				var clientCertificateFilePath = Path.Combine(PathUtility.PfxDirectory, ClientCertificateFileName);
				var clientCertificate = new X509Certificate2(clientCertificateFilePath);
				documentStore.Certificate = clientCertificate;
			}
			
			documentStore.Conventions.FindCollectionName = CheckType;
			documentStore.Initialize();
			_documentStore = documentStore;
			return documentStore;
		}

		private static void CustomJsonSerializer(JsonSerializer serializer)
		{
			serializer.Converters.Add(new NamedConstantJsonConverter());
		}
	}
}
