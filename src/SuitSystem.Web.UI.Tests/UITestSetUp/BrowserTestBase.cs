using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Principal;
using System.Text;
using System.Threading;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using NHibernate;

using NUnit.Framework;

using OpenQA.Selenium.Support.Extensions;

using StructureMap;

using SuitSystem.Core;
using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.UI.Tests.AAA;
using SuitSystem.Web.UI.Tests.Wrappers;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	[AttributeUsage(AttributeTargets.Method)]
	public class AfterEachFailedTestAttribute : Attribute
	{
	}

	public abstract class BrowserTestBase
    {
        public static bool IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage = true;

		// ReSharper disable once InconsistentNaming
		private static readonly Dictionary<string, double> _timingTotals = new Dictionary<string, double>();
		// ReSharper disable once InconsistentNaming
		private static readonly List<string> _timingDescriptionsInOrder = new List<string>();

		private static readonly HashSet<string> FailedTests = new HashSet<string>();
		private static bool _failureReported;
		private static bool _pokedTheUi;
		private static bool _wroteScriptsPath;
		private static string _previousErrorsFileName;
		// ReSharper disable once NotAccessedField.Local
		private static string[] _previousErrors = { };
		private User _currentUser;
		private IFileSystemService _fileSystemService;
        private IContainer _nestedContainer;

        // ReSharper disable once MemberCanBeMadeStatic.Global
		protected bool AnyFailures => FailedTests.Any();

		public static string BaseUrl => WaitUntil.BaseUrl;
		public static BrowserContext BrowserContext { get; set; }

		public static bool FirstTestRun = false;

		protected User CurrentUser
		{
			get
			{
				if (!(_currentUser is null))
                {
                    // force reload to prevent NHibernate.HibernateException : Illegal attempt to associate a collection with two open sessions
                    return _currentUser = IoCUtility.GetInstance<IMediator>().CurrentUser(); 
				}
                ExecuteRawSql("update [user] set IsAdmin=0 where loginname = 'teamCityAgent'");
				_currentUser = GetCurrentUser();

                ThreadExtensions.RemoveKey(nameof(MediatorExtensions.TryGetUserAndResolveAlias));
                if (!(_currentUser is null))
				{
                    ExecuteRawSql("update [user] set IsAdmin=0 where loginname = '" + _currentUser.LoginName + "'");
				}
				return _currentUser;
			}
		}

		protected static SessionInfo SessionInfo { get; private set; }
		public static bool MessagesHadErrors { get; set; }


		public static string GetListItemId(int id)
		{
			return $"li_{id}";
		}

		public static string GetTableRowId(int id)
		{
			return $"tr_{id}";
		}

		[AfterEachFailedTest]
		public void AfterEachFailedTest(string testFixtureName, string testMethodName)
        {
            PreserveRavenDb = false;

            AfterEachTestInternal();
			var stopwatch = new Stopwatch();
			stopwatch.Start();
			if (!FailedTests.Add(testFixtureName + "." + testMethodName))
			{
				// second failure
				var fixtureNameWithoutNamespace = Path.GetExtension(testFixtureName);
				CaptureScreenShot(fixtureNameWithoutNamespace + "." + testMethodName);
			}
			else
			{
				// reset the browser
				BrowserContext?.CloseBrowser();
			}
			WriteTiming("AEFT", stopwatch.Elapsed.TotalSeconds);
			_currentUser = null;
		}

		[TearDown]
		public void AfterEachTestInternal()
		{
			if (EnvironmentExtensions.IsProgrammerBox())
			{
				Console.Error.WriteLine(GetTestLog());
			}
			var stopwatch = new Stopwatch();
			stopwatch.Start();
			try
			{
				stopwatch.Restart();
				AfterEachTest();
			}
			finally
			{
                if (!PreserveRavenDb)
                {
                    ClearRavenDb();
                }

                WriteTiming("AET clear raven", stopwatch.Elapsed.TotalSeconds);

				WriteTiming("AET child", stopwatch.Elapsed.TotalSeconds);
				stopwatch.Restart();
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
				var dataFiles = mediator.Send(new GetFileList.Request(messageDirectory, "*" + Core.Messaging.Constants.MessageDataFileExtension)).Result;
				foreach (var file in dataFiles)
				{
					fileSystemService.DeleteFile(file);
				}
				var requestFiles = mediator.Send(new GetFileList.Request(messageDirectory, "*" + Core.Messaging.Constants.MessageHeaderFileExtension)).Result;
				foreach (var file in requestFiles)
				{
					fileSystemService.DeleteFile(file);
				}

				WriteTiming("AET messages", stopwatch.Elapsed.TotalSeconds);

				var currentUser = CurrentUser;
				if (!(currentUser is null))
				{
					if (EnvironmentExtensions.IsBuildServer())
					{
						Console.WriteLine();
					}
                }
                DisposeContainerAndUnitOfWork();
            }
		}

        protected bool PreserveRavenDb { get; set; }

        [SetUp]
		public void Before_Each_Test()
		{
			if (!FirstTestRun)
			{
				new FirstTest().Cleanup_before_first_run();
            }

            SetupContainerAndUnitOfWork();

            var stopwatch = new Stopwatch();
			stopwatch.Start();
			RunDbSetupScripts();
			WriteTiming("BET db scripts", stopwatch.Elapsed.TotalSeconds);
			stopwatch.Restart();

            BeforeEachTest();
			WriteTiming("BET child", stopwatch.Elapsed.TotalSeconds);
		}

        public static void WriteToTestLog(string message)
		{
			var sb = GetTestLog();
			sb?.AppendLine(message);
		}

		private static StringBuilder GetTestLog()
		{
			var sb = (StringBuilder)Thread.GetData(Thread.GetNamedDataSlot("TestLog"));
			return sb;
		}

		private static bool _rebuiltRavenIndexes;

		[OneTimeSetUp]
		public void FixtureSetup()
        {
            PreserveRavenDb = false;

            SetupContainerAndUnitOfWork();
                
            var stopwatch = new Stopwatch();
            stopwatch.Start();

            if (!_rebuiltRavenIndexes)
			{
				IoCUtility.GetInstance<IRavenDocumentStoreInitializer>().RebuildIndexes();
				RavenDbRepository.WaitForNonStaleIndexes(0);
				_rebuiltRavenIndexes = true;
			}

			UITestSetUp.Reset(BaseUrl);

			_currentUser = null;
			WriteTiming("FS", stopwatch.Elapsed.TotalSeconds);

			stopwatch.Restart();
			RunDbSetupScripts();

            if (!(GetCurrentUser() is null))
			{
				// db scripts and messages have not run yet
				ResetUserPermissions();
            }

            var mediator = IoCUtility.GetInstance<IMediator>();
            Thread.SetData(Thread.GetNamedDataSlot("TestLog"), new StringBuilder());
            BeforeFirstTest();
			WriteTiming("BFT", stopwatch.Elapsed.TotalSeconds);

			if (_pokedTheUi)
			{
				return;
			}

			stopwatch.Start();
			try
			{
				Console.WriteLine("Poking the website...");
				var request = WebRequest.Create(BaseUrl);
				request.Credentials = CredentialCache.DefaultCredentials;
				request.GetResponse();
				Console.WriteLine("done poking the website...");

				Console.WriteLine("fetching SessionInfo from the website...");
				request = WebRequest.Create(BaseUrl);
				request.Credentials = CredentialCache.DefaultCredentials;
				var response = request.GetResponse();
				SessionInfo = JsonReaderWriter.DeserializeFromJsonStream<SessionInfo>(response.GetResponseStream()) ?? new SessionInfo
				{
					SuitMessagesDir = mediator.Send(new GetTempPath.Request()).Result,
					TempDir = mediator.Send(new GetTempPath.Request()).Result
				};
				Console.WriteLine("done fetching SessionInfo from the website...");
			}
			catch
			{
				// Do Nothing
				SessionInfo = new SessionInfo
				{
					SuitMessagesDir = mediator.Send(new GetTempPath.Request()).Result,
					TempDir = mediator.Send(new GetTempPath.Request()).Result
				};
			}
			_pokedTheUi = true;
			WriteTiming("FS initial", stopwatch.Elapsed.TotalSeconds);
		}

        private void SetupContainerAndUnitOfWork()
        {
            if (IoCUtility.MainContainer is null)
            {
                var configurationAction = Bootstrapper.GetConfigurationAction();
                var mainContainer = new Container(configurationAction);
                IoCUtility.SetMainContainer(mainContainer);

                // FORCE INITIALIZATION: Access the factory here to force the 
                // expensive build only once at the beginning of the entire test run.
                mainContainer.GetInstance<ISessionFactory>();
            }

            //    Create a NESTED/CHILD container for the specific test.
            //    This child container will inherit the ISessionFactory Singleton
            //    from the parent (IoCUtility.MainContainer) but will manage its
            //    own ContainerScoped ISession and IUnitOfWork.

            // ReSharper disable once PossibleNullReferenceException
            _nestedContainer = IoCUtility.MainContainer.GetNestedContainer();
            IoCUtility.SetNestedContainer(_nestedContainer);
        }
        
        private void DisposeContainerAndUnitOfWork()
        {
            // This disposes the TestContainer, which automatically disposes 
            // the ContainerScoped ISession and IUnitOfWork.
            if (IoCUtility.HasNestedContainer)
            {
                _nestedContainer?.Dispose();
                _nestedContainer = null;
                IoCUtility.SetNestedContainer(null);
                IoCUtility.HasNestedContainer.ShouldBeFalse();
            }
            ThreadExtensions.ClearSessionKeys();
        }

        [OneTimeTearDown]
		public void FixtureTearDown()
        {
            PreserveRavenDb = false;
            var stopwatch = new Stopwatch();
			stopwatch.Start();
			WriteTiming("FTD reset permissions", stopwatch.Elapsed.TotalSeconds);

			stopwatch.Restart();
			AfterLastTest();
            ClearRavenDb();
            WriteTiming("ALT", stopwatch.Elapsed.TotalSeconds);

			Start.RemoveUiTestNameFromWebConfig();

            DisposeContainerAndUnitOfWork();
        }

		private void ResetUserPermissions()
		{
			WithIsAdminPermission(false);
			WithPermissionToChangeBankruptcies(false);
			WithPermissionToChangeFilingStatus(false);
			WithPermissionToChangeLookupData(false);
			WithPermissionToChangeTeaData(false);
			WithPermissionToDeleteFiles(false);
			WithPermissionToEditAccountTaxes(false);
			WithPermissionToManageDataloads(false);
			WithPermissionToRequestMassMail(false);
			WithEFilingEnabled(false);
		}

		public static void PopulateCodeCache()
		{
            var mediator = IoCUtility.GetInstance<IMediator>();
            if (IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage || mediator.GetEFilingApi() == EFilingApi.USLegalPro)
            {
                return;
            }

            var countyNames = new[] { "Anderson", "Gregg", "Williamson" };
			var courtList =	mediator.GetEFileTexasCourtList();
			var efileTexasCourts = courtList.Item1
				.Where(x=>x.Code.Contains(":dc"))
				.Where(x=> countyNames.Any(y=>x.Name.Contains(y)))
				.ToList();
            var counties = mediator.GetAllCounties()
                .Where(x => countyNames.Any(y => x.Name.Contains(y)))
                .ToDictionary(x => x.Name, x => x);
			foreach (var court in efileTexasCourts)
            {
                var county = counties[countyNames.First(x=>court.Name.Contains(x))];
                mediator.Send(new EnsureCodesAreCachedForCourt.Request(court.Code, county)).Wait();
			}
		}

        private static IEnumerable<T> GetAll<T>() where T : DomainEntity<T>
        {
            // The repository is designed to fetch data. Trust it to do so correctly.
            var repository = IoCUtility.GetInstance<IRepository>();

            // Simply return the result from the repository.
            // Any session management (opening/closing/disposing) should happen 
            // *inside* the repository's method, not in this wrapper.
            return repository.GetAll<T>();
        }
        
        /// <summary>
        /// Call this after doing work in the inheriting method
        /// </summary>
        protected virtual void AfterEachTest()
		{
		}

		/// <summary>
		/// Call this after doing work in the inheriting method
		/// </summary>
		protected virtual void AfterLastTest()
		{
		}

		/// <summary>
		/// Call this before doing work in the inheriting method
		/// </summary>
		protected virtual void BeforeEachTest()
		{
		}

		/// <summary>
		/// Call this before doing work in the inheriting method
		/// </summary>
		protected virtual void BeforeFirstTest()
		{
		}

		protected void WithIsAdminPermission(bool requestedPermission = true)
		{
#pragma warning disable 618
			SetPermission((user, value) => user.IsAdmin = value, "IsAdmin", requestedPermission);
#pragma warning restore 618
		}

		protected void WithEFilingEnabled(bool requestedPermission = true)
		{
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
			using (var session = ravenDbRepository.OpenSessionForUpdate)
			{
				var setting = new SystemSetting
				{
					Name = SystemSettings.Keys.CanEFile,
					Value = requestedPermission.ToString()
				};
				session.Store(setting);
				session.SaveChanges("initialize can-efile for browser tests");
			}
		}

		protected void WithPermissionToChangeBankruptcies(bool requestedPermission = true)
		{
#pragma warning disable 618
			SetPermission((user, value) => user.CanChangeBankruptcies = value, "CanChangeBankruptcies", requestedPermission);
#pragma warning restore 618
		}

		protected void WithPermissionToChangeTeaData(bool requestedPermission = true)
		{
#pragma warning disable 618
			SetPermission((user, value) => user.CanChangeTEAData = value, "CanChangeTEAData", requestedPermission);
#pragma warning restore 618
		}

		protected void WithPermissionToChangeFilingStatus(bool requestedPermission = true)
		{
#pragma warning disable 618
			SetPermission((user, value) => user.CanChangeFilingStatus = value, "CanChangeFilingStatus", requestedPermission);
#pragma warning restore 618
		}

		protected void WithPermissionToChangeLookupData(bool requestedPermission = true)
		{
#pragma warning disable 618
			SetPermission((user, value) => user.CanChangeLookupData = value, "CanChangeLookupData", requestedPermission);
#pragma warning restore 618
		}

		protected void WithPermissionToCanChangeBankruptcyLookupData(bool requestedPermission = true)
		{
#pragma warning disable 618
			SetPermission((user, value) => user.CanChangeBankruptcyLookupData = value, "CanChangeBankruptcyLookupData", requestedPermission);
#pragma warning restore 618
		}

		protected void WithPermissionToManageDataloads(bool requestedPermission = true)
		{
#pragma warning disable 618
			SetPermission((user, value) => user.CanManageDataloads = value, "CanManageDataloads", requestedPermission);
#pragma warning restore 618
		}

		protected void WithPermissionToEditAccountTaxes(bool requestedPermission = true)
		{
#pragma warning disable 618
			SetPermission((user, value) => user.CanEditAccountTaxes = value, "CanEditAccountTaxes", requestedPermission);
#pragma warning restore 618
		}

		protected void WithPermissionToDeleteFiles(bool requestedPermission = true)
		{
#pragma warning disable 618
			SetPermission((user, value) => user.CanDeleteFile = value, "CanDeleteFile", requestedPermission);
#pragma warning restore 618
        }

        protected void WithPermissionToUploadStampedDocuments(bool requestedPermission = true)
		{
			WithIsAdminPermission(requestedPermission);
		}

		protected void WithPermissionToRequestMassMail(bool requestedPermission = true, User user = null)
		{
#pragma warning disable 618
			SetPermission((u, value) => u.CanRequestMassMail = value, "CanRequestMassMail", requestedPermission, user);
#pragma warning restore 618
		}

		protected static void WriteTimingTotals()
		{
			Console.WriteLine("-- Timing totals --");
			foreach (var kv in _timingTotals.OrderBy(x => _timingDescriptionsInOrder.IndexOf(x.Key)))
			{
				Console.WriteLine(kv.Key + ": " + kv.Value.ToString("F3"));
			}
		}

		private static void CaptureScreenShot(string testName)
		{
			if (BrowserContext?.Browser is null)
			{
				return;
			}
			try
			{
				var screenShot = BrowserContext.Browser.TakeScreenshot();
				var file = Path.Combine(PathUtility.SuitLogs, "screen_" + testName);
				if (file.Length > StoredFileNameParts.MaxFileNameLength)
				{
					file = file.Substring(0, StoredFileNameParts.MaxFileNameLength);
				}

				file += "."+DateTime.Now.DisplayAs_19760923_UNDERSCORE_211532() + ".png";
				screenShot.SaveAsFile(file);
				file = file.Replace("/", @"\");
				var server = Environment.MachineName;
				Console.WriteLine("Saved screenshot: " + file);
				var networkFileName = file.Replace("C:", @"\\" + server + @"\c$");
				Console.WriteLine(networkFileName);
				var mediator = IoCUtility.GetInstance<IMediator>();
				if (_previousErrorsFileName is null)
				{
					_previousErrorsFileName = Path.Combine(mediator.Send(new GetTempPath.Request()).Result, FirstTest.UITestErrorsPreviousTxt);
					if (File.Exists(_previousErrorsFileName))
					{
						_previousErrors = File.ReadAllLines(_previousErrorsFileName);
					}
				}
				var currentErrorsFile = Path.Combine(mediator.Send(new GetTempPath.Request()).Result, FirstTest.UITestErrorsCurrentTxt);
				using (var writer = File.AppendText(currentErrorsFile))
				{
					writer.WriteLineAsync();
					writer.WriteLineAsync(testName);
				}

				var logFileName = file+".txt";
				File.WriteAllText(logFileName, GetTestLog().ToString());
				Console.WriteLine("Saved test step log: "+logFileName);
				networkFileName = logFileName.Replace("C:", @"\\" + server + @"\c$");
				Console.WriteLine(networkFileName);

				if (!_failureReported)
				{
					// stop reporting to hipchat since they are being ignored
//					var hipChatNotifier = IoCUtility.GetInstance<IHipChatNotifier>();
//					hipChatNotifier.Notify(
//							!_previousErrors.Contains(testName) ? HipChatRoom.AeridyAndDev : HipChatRoom.PropertyTaxDevelopment,
//							"UI test failure: " + testName + " -- see " + networkFileName,
//							NotificationSeverity.Error,
//							EnvironmentName.Build);
					_failureReported = true;
				}
			}
			catch (Exception e)
			{
				Console.WriteLine(e);
			}
		}

		private static void ClearRavenDb()
		{
			using (var session = IoCUtility.GetInstance<IRavenDbRepository>().OpenSessionForUpdate)
			{
				var documentStore = session.Advanced.DocumentStore;

				SubcutaneousIntegrationTestBase.ClearRavenDb(documentStore);
			}
		}

        private static void ChangeUserPermission(bool requestedPermission, User user, string permissionField)
        {
            GetTestLog()?.AppendLine("Setting permission " + permissionField + " to " + requestedPermission);

            ExecuteRawSql("update [user] set " + permissionField + " = "+(requestedPermission ? 1: 0)+" where ID = " + user.Id);
        }
        
        [CanBeNull]
		private User GetCurrentUser()
		{
			var windowsIdentity = WindowsIdentity.GetCurrent();
			// ReSharper disable once ConditionIsAlwaysTrueOrFalse
			if (windowsIdentity is null)
			{
				Console.Error.WriteLine("Could not get Windows Identity of current user.");
				return null;
			}
			var loginName = windowsIdentity.Name.ToLower();
			var users = GetAll<User>();
			var user = users.FirstOrDefault(x => loginName.EndsWith("\\" + x.LoginName.ToLower()));
			if (user is null)
			{
				Console.Error.WriteLine("Could not find the user " + loginName + " in the db");
				return null;
			}
			_currentUser = user;
			return _currentUser;
		}

		private void RunDbSetupScripts()
		{
			try
			{
				if (_fileSystemService is null)
				{
					_fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
				}
				RunScripts("UITestSetUp\\Scripts");
			}
			catch (Exception e)
			{
				Console.Error.WriteLine(e);
			}
		}

		private void RunScripts(string scriptPath)
		{
// ReSharper disable once AssignNullToNotNullAttribute
			var fullPath = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), scriptPath);
			if (!_wroteScriptsPath)
			{
				Console.WriteLine("Running scripts from " + fullPath);
				_wroteScriptsPath = true;
			}
			var scriptFileNames = Directory.GetFiles(fullPath).OrderBy(x => x);
            foreach (var scriptFileName in scriptFileNames)
            {
                var scriptText = _fileSystemService.ReadAllText(scriptFileName);
                ExecuteRawSql(scriptText);
			}
		}

        public static void ExecuteRawSql(string scriptText)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            // Resolve the UnitOfWork and Session, and ensure disposal.
            // This UoW instance (UoW_outer) will be responsible for the Commit/Rollback/Dispose.
            var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
            {
                // Accessing CurrentSession implicitly starts the transaction via the CurrentTransaction property.
                var session = unitOfWork.CurrentSession;

                try
                {
                    session.SetBatchSize(1000);

                    session.CreateSQLQuery(scriptText)
                        .ExecuteUpdate(); // Use ExecuteUpdate for DML (INSERT, UPDATE, DELETE)

                    unitOfWork.Commit();
                }
                catch (Exception)
                {
                    unitOfWork.Rollback();
                    stopwatch.Stop();
                    throw;
                }
            }
        }
        
        private void SetPermission(Action<User, bool> setter, string dbFieldName, bool requestedPermission, User user = null)
		{
			if (user is null)
				user = CurrentUser;
			if (user is null)
			{
				return;
			}
			setter(user, requestedPermission);
			ChangeUserPermission(requestedPermission, user, dbFieldName);
		}

		private void WriteTiming(string description, double elapsed)
		{
			if (!_timingTotals.TryGetValue(description, out var total))
			{
				_timingTotals.Add(description, elapsed);
				_timingDescriptionsInOrder.Add(description);
			}
			else
			{
				_timingTotals[description] = total + elapsed;
			}
			if (elapsed < 5)
			{
				return;
			}
			Console.WriteLine(GetType().FullName+" - "+ description + ": " + elapsed.ToString("F3"));
		}
	}
}