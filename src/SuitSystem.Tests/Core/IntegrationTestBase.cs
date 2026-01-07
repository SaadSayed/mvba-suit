using System;

using JetBrains.Annotations;

using MvbaCore.Services;

using NUnit.Framework;

using StructureMap;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Tests.Core.Fakes;

using Tests.Fakes;

namespace SuitSystem.Tests.Core
{
	[TestFixture]
	public abstract class IntegrationTestBase
	{
		private static IRepository _repository;
        [CanBeNull]
		private static IContainer _container;
		protected static IRepository Repository => _repository ?? (_repository = IoCUtility.GetInstance<IRepository>());
		private static IRavenDocumentStoreInitializer _ravenDocumentStoreInitializer;
		protected static IRavenDocumentStoreInitializer RavenDocumentStoreInitializer => _ravenDocumentStoreInitializer ?? (_ravenDocumentStoreInitializer = IoCUtility.GetInstance<IRavenDocumentStoreInitializer>());
        [CanBeNull]
        protected static IContainer Container => _container;

		[OneTimeTearDown]
		public void After_last_test()
		{
		}

		[SetUp]
		public void BeforeEachTest()
		{
			ThreadExtensions.ClearSessionKeys();
			//Bootstrapper.Bootstrap();
			RepositoryShim.ResetThreadRepository();
			FileSystemServiceShim.ResetThreadFileSystem();
			FakeBootstrapper.EnsureCurrentUserPrincipal();
			((ITestSystemService)IoCUtility.GetInstance<ISystemService>()).SetCurrentDateTime(null);

			// -------------------------- do fixture specific stuff

			Before_Each_Test();
		}

		[TearDown]
		public void AfterEachTest()
		{
			After_each_test();
		}

		/// <summary>
		/// call this after doing your cleanup
		/// </summary>
		protected virtual void After_each_test()
		{
		}

		[OneTimeSetUp]
		public void BeforeFirstTest()
		{
			if (!GetType().Assembly.FullName.Contains("SuitSystem.Tests"))
			{
				Assert.Fail("use SubcutaneousIntegrationTestBase not IntegrationTestBase outside of the SuitSystem.Tests project.");
			}

			if (_container is null)
			{
				_container = FakeBootstrapper.InjectFakes();
			}

			Before_First_Test();
		}

		protected virtual void Before_Each_Test()
		{
		}

		protected virtual void Before_First_Test()
		{
		}

		protected void SetCurrentDateTime(DateTime? date)
		{
			IoCUtility.GetInstance<ISystemService>().TryCastTo<SystemServiceShim>().SetCurrentDateTime(date);
		}
	}
}