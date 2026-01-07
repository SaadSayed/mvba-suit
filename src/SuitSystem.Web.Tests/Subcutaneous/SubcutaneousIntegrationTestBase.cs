using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

using FluentAssert;

using MediatR;

using MvbaCore.Services;

using MvbaMapper;

using NUnit.Framework;

using Raven.Client.Documents;
using Raven.Client.Documents.Indexes;
using Raven.Client.Documents.Operations;
using Raven.Client.Documents.Queries;

using StructureMap;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Utilities;
using SuitSystem.Tests.Core.Fakes;
using SuitSystem.Web.Tests.Subcutaneous.Processes;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

using Tests.Fakes;

using FakeBootstrapper = SuitSystem.Web.Tests.Fakes.FakeBootstrapper;

namespace SuitSystem.Web.Tests.Subcutaneous
{
    public abstract class SubcutaneousIntegrationTestBaseWithEFilingFunctions : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CountiesController>(c => c.EditEFilingConfig(null));

            var mediator = IoCUtility.GetInstance<IMediator>();
            var efilingApi = mediator.GetEFilingApi();
            if (efilingApi != EFilingApi.USLegalPro)
            {
                var settings = mediator.TryGetEFileTexasSettings() ?? new EFileTexasSettings();
                settings.EFilingApi = EFilingApi.USLegalPro;
                var result = mediator.SaveToSqlServer(settings);
                result.IsSuccess().ShouldBeTrue(result.Text);
                mediator.GetEFilingApi().ShouldBeEqualTo(EFilingApi.USLegalPro);
            }
        }

        protected static void EnsureAttorneyCanEfile(Attorney attorney)
        {
            // ensure attorney is set up for efiling
            attorney.EFileTexasGuid = Guid.NewGuid().ToString();
        }

        protected static void EnsureAttorneyCannotEFile(Attorney attorney)
        {
            // ensure attorney is not set up for efiling
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.AttorneysController>(c => c.Edit(null));

            Start.OnHomePage()
                .Menu().Reference().Attorneys()
                .EditAttorney(attorney)
                .SetEFileTexasAttorneyId(null)
                .Save();

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.AttorneysController>(c => c.Edit(null));
        }

        protected static void EnsureLegalDocumentsExist()
        {
            // suit documents
            Start
                .OnHomePage().Menu().Reference().LegalDocuments()
                .Edit(DocumentType.Citation.Description)
                .SetIsSuitCaseType()
                .SetFilingTypesBoth()
                .Save()
                .ReturnToLegalDocumentList()
                .Edit(DocumentType.Petition.Description)
                .SetIsSuitCaseType()
                .SetFilingTypesBoth()
                .Save();

            // tax warrant documents
            Start
                .OnHomePage().Menu().Reference().LegalDocuments()
                .Edit(DocumentType.Citation.Description)
                .SetIsTaxWarrantCaseType()
                .SetFilingTypesBoth()
                .Save()
                .ReturnToLegalDocumentList()
                .Edit(DocumentType.CertifiedTaxAffidavit.Description)
                .SetIsTaxWarrantCaseType()
                .SetFilingTypesBoth()
                .Save();
            
        }

        protected static void EnsureCountyIsConfigured(string countyName)
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CountiesController>(c => c.EditEFilingConfig(null));
            Start.OnHomePage()
                .Menu().Reference().Counties()
                .EditCountyWithName(countyName)
                .OpenCaseConfiguration()
                .EnableEfiling(true)
                .EnableEfilingLink(true)
                .SetUpEFileTexasConfiguration(EFileTexasSettingConstants.CountyCourt, EFileTexasSettingConstants.SuitCaseType2);
        }

        protected static void EnsureTestUserCanEFile()
        {
            // ensure test user is set up for efiling
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.Edit(null));

            var currentUser = IoCUtility.GetInstance<IMediator>().CurrentUser();
            currentUser.EFileTexasEmail = "a@a.com";
            currentUser.EFileTexasPassword = "abc";

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.Edit(null));
        }
    }

    public abstract class SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest : SubcutaneousIntegrationTestBase
	{
		protected override void Before_Each_Test()
		{
			base.Before_Each_Test();
			ClearRavenDb();
			RepositoryShim.ResetThreadRepository();
			FileSystemServiceShim.ResetThreadFileSystem();
			LoadRoutesFile();
			var currentUser = IoCUtility.GetInstance<IMediator>().CurrentUser();
			currentUser.SelectedCases.Clear();
		}
	}

    /// <summary>
    /// Use for tests in the SuitSystem.Web.Tests project
    /// </summary>
    public abstract class SubcutaneousIntegrationTestBase
    {
        // ReSharper disable once NotAccessedField.Local
        private static IContainer _container;
        private static bool _initializedIndexes;
        private DateTime _startTime;
        private double _slowestTestSeconds;
        private User _origUserPermissions;
        protected static IRepository Repository => Wrappers.Subcutaneous.Repository;

        protected static IRavenDbRepository RavenDbRepository => IoCUtility.GetInstance<IRavenDbRepository>();
        
        [SetUp]
        public void BeforeEachTest()
        {
            FakeBootstrapper.EnsureCurrentUserPrincipal();
            Wrappers.Subcutaneous.SetCurrentDateTime(null);
            _startTime = DateTime.Now;

            // backup user permissions
            CurrentUser = IoCUtility.GetInstance<IMediator>().CurrentUser();
            _origUserPermissions = CurrentUser.MapTo<User>();
            TestObjects.GetOrCreateHold("PayoutAgreement");

            // -------------------------- do fixture specific stuff
            Before_Each_Test();
        }

        [TearDown]
        public void AfterEachTest()
        {
            After_Each_Test();

            // restore original permissions
            var user = IoCUtility.GetInstance<IMediator>().CurrentUser();
            user.MapFrom(_origUserPermissions);
            IoCUtility.GetInstance<IRavenDbSaveService>().Delete<RavenUserImpersonationPermission>(user.LoginName);

            if (SuitSystem.Core.Common.EnvironmentExtensions.IsProgrammerBox())
            {
                var elapsed = DateTime.Now - _startTime;
                if (elapsed.TotalSeconds > _slowestTestSeconds)
                {
                    _slowestTestSeconds = elapsed.TotalSeconds;
                }

                if (elapsed.TotalSeconds > 5)
                {
                    Console.Error.WriteLine(GetType().FullName + " - " + elapsed.TotalSeconds.ToString("F3"));
                }
            }
            ThreadExtensions.ClearSessionKeys();
        }

        /// <summary>
        /// Call this after doing work in the inheriting method
        /// </summary>
        protected virtual void After_Each_Test()
        {
        }

        /// <summary>
        /// Call this before doing work in the inheriting method
        /// </summary>
        protected virtual void Before_Each_Test()
        {
            ThreadExtensions.ClearSessionKeys();
            var repositoryFake = RepositoryShim.GetRepository() as RepositoryFake;
            Debug.Assert(repositoryFake != null, nameof(repositoryFake) + " != null");
            repositoryFake.ClearGetAllCalledTracking();

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(null);
        }

        [OneTimeSetUp]
        public void BeforeFirstTest()
        {
            PreserveRavenDb = false;
            if (!_initializedIndexes)
            {
                _container = FakeBootstrapper.InjectFakes();
                using (var session = IoCUtility.GetInstance<IRavenDbRepository>().OpenSessionForQuery)
                {
                    var documentStore = session.Advanced.DocumentStore;
                    var initializer = IoCUtility.GetInstance<IRavenDocumentStoreInitializer>();
                    initializer.RebuildIndexes(documentStore);
                    _initializedIndexes = true;
                }
            }

            FakeBootstrapper.EnsureCurrentUserPrincipal();

            ClearRavenDb();
            Before_First_Test();
            _slowestTestSeconds = 0;
        }

        /// <summary>
        /// Call this before doing work in the inheriting method
        /// </summary>
        protected virtual void Before_First_Test()
        {
        }

        [OneTimeTearDown]
        public void AfterLastTest()
        {
            PreserveRavenDb = false;
            After_Last_Test();
        }

        /// <summary>
        /// Call this after doing work in the inheriting method
        /// </summary>
        protected virtual void After_Last_Test()
        {
            RepositoryShim.ResetThreadRepository();
            FileSystemServiceShim.ResetThreadFileSystem();
        }

        protected static int GetNumberOfDocumentGenerationMessageRequests(int expectedNumber)
        {
            return ITestFileSystemExtensions.GetMessages(expectedNumber).Count;
        }


        protected bool PreserveRavenDb { get; set; }
        public User CurrentUser { get; private set; }

        // ReSharper disable once MemberCanBeMadeStatic.Global
        protected void ClearRavenDb()
        {
            if (!PreserveRavenDb)
            {
                using (var session = IoCUtility.GetInstance<IRavenDbRepository>().OpenSessionForQuery)
                {
                    var documentStore = session.Advanced.DocumentStore;
                    ClearRavenDb(documentStore);

                    DropStoredItemsOfType<RavenCounty>(documentStore);
                }
            }

            ClearRavenDbMessageQueue();
        }

        public static void ClearRavenDb(IDocumentStore documentStore)
        {
            // drop the items

            // alphabetical
            DropStoredItemsOfType<Dataload>(documentStore);
            DropStoredItemsOfType<EnterprisePropertyAccount>(documentStore);
            DropStoredItemsOfType<MessageRequest>(documentStore);
            DropStoredItemsOfType<OneOffEnterprisePropertyAccount>(documentStore);
            DropStoredItemsOfType<RavenBankruptcyCase>(documentStore);
            DropStoredItemsOfType<RavenBankruptcyCaseTract>(documentStore);
            DropStoredItemsOfType<RavenBatch>(documentStore);
            DropStoredItemsOfType<RavenJurisdictionLetterDefault>(documentStore);
            DropStoredItemsOfType<RavenJurisdictionMassMailDefault>(documentStore);
            DropStoredItemsOfType<RavenLetterTemplate>(documentStore);
            DropStoredItemsOfType<RavenReferenceFirm>(documentStore);
            DropStoredItemsOfType<RavenReferenceFirmAttorney>(documentStore);
            DropStoredItemsOfType<RavenReferenceFirmAttorneyLocation>(documentStore);
            DropStoredItemsOfType<RavenSuitCase>(documentStore);
            DropStoredItemsOfType<RavenSuitCaseDefendant>(documentStore);
            DropStoredItemsOfType<RavenSuitCaseTract>(documentStore);
            DropStoredItemsOfType<RavenUserImpersonationPermission>(documentStore);
            DropStoredItemsOfType<RavenWorkOrder>(documentStore);
            DropStoredItemsOfType<SentEmail>(documentStore);
            DropStoredItemsOfType<UserSessionInfo>(documentStore);
            // alphabetical

            // drop the indexes

            // alphabetical
            DropIndex<AccountAuditSearchIndex>(documentStore);
            DropIndex<BankruptcyCaseSearchIndex>(documentStore);
            DropIndex<BankruptcyCaseTractSearchIndex>(documentStore);
            DropIndex<BatchSearchIndex>(documentStore);
            DropIndex<CancelTaxRecordIndex>(documentStore);
            DropIndex<DataloadSearchIndex>(documentStore);
            DropIndex<EarlyJudgmentReportIndex>(documentStore);
            DropIndex<HoldReportIndex>(documentStore);
            DropIndex<InsolventTaxRecordIndex>(documentStore);
            DropIndex<PropertyAccountHashIndex>(documentStore);
            DropIndex<PropertyAccountIndex>(documentStore);
            DropIndex<PropertyOwnerIndex>(documentStore);
            DropIndex<SuitCaseEFileFilingDetailsMapReduceIndex>(documentStore);
            DropIndex<SuitCaseSearchIndex>(documentStore);
            DropIndex<SuitCaseTractSearchIndex>(documentStore);
            DropIndex<SummaryReportWorkOrderDetailsIndex>(documentStore);
            DropIndex<WorkOrdersByJurisdictionIndex>(documentStore);
            DropIndex<WorkOrderSearchIndex>(documentStore);
            DropIndex<WorkOrderStatusIndex>(documentStore);
            // alphabetical
        }

        private static void DropStoredItemsOfType<T>(IDocumentStore documentStore)
            where T : IHaveStringId
        {
            try
            {
                using (var session = documentStore.OpenSession())
                {
                    documentStore.Operations
                        .Send(new DeleteByQueryOperation(new IndexQuery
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

        private static void DropIndex<T>(IDocumentStore documentStore)
            where T : AbstractIndexCreationTask
        {
            try
            {
                using (var session = documentStore.OpenSession())
                {
                    documentStore.Operations
                        .Send(new DeleteByQueryOperation(new IndexQuery
                        {
                            Query = session.Query<T>().ToString()
                        }));
                    session.SaveChanges();
                }
            }
            catch (Raven.Client.Exceptions.RavenException)
            {
            }
        }

        protected static void ClearRavenDbMessageQueue()
        {
            var ravenDbMessageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>();
            var messages = ravenDbMessageRepository.GetNextIgnoreRunAfter().ToList();
            while (messages.Any())
            {
                foreach (var message in messages)
                {
                    ravenDbMessageRepository.Delete(message);
                }

                messages = ravenDbMessageRepository.GetNextIgnoreRunAfter().ToList();
            }
        }

        public static void LoadRoutesFile()
        {
            var appDirectory = PathUtility.AppDirectory;
            var routejsPath = Path.Combine(appDirectory, "routes.js");
            var routes = File.ReadAllText(routejsPath);
            var fileSystem = IoCUtility.GetInstance<IFileSystemService>();
            fileSystem.Writefile(routejsPath, routes);
        }

        protected void WithPermissionToChangeOtherUserComments(bool requestedPermission = true)
        {
#pragma warning disable 618
            SetPermission((user, value) => user.CanChangeOtherUserComments = value, requestedPermission);
#pragma warning restore 618
        }

        protected void WithAdminPermission(bool requestedPermission = true)
        {
#pragma warning disable 618
            SetPermission((user, value) => user.IsAdmin = value, requestedPermission);
#pragma warning restore 618
        }

        private static void SetPermission(Action<User, bool> setter, bool requestedPermission, User user = null)
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            if (user is null)
            {
                user = mediator.CurrentUser();
            }

            setter(user, requestedPermission);
        }
    }
}