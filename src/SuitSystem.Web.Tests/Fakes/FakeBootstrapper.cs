using System.Configuration;
using System.Security.Principal;
using System.Threading;

using EtlGate;

using MediatR;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;
using MvbaCore.Interfaces;
using MvbaCore.Services;

using NHibernate;

using StructureMap;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Persistence.RavenDb.AggregateRootConverters;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Tests.Core.Fakes;
using SuitSystem.Web.Controllers.ActionFilters.LastActions;

using Tests.Fakes;

using TexasCourtFiling;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

using Configuration = FluentWebControls.Configuration;

namespace SuitSystem.Web.Tests.Fakes
{
    public static class FakeBootstrapper
	{
		public static void EnsureCurrentUserPrincipal()
		{
			SuitSystem.Tests.Core.Fakes.FakeBootstrapper.EnsureUserExists();
			Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity("test\\" + SuitSystem.Tests.Core.Fakes.FakeBootstrapper.UserLoginName), null);
		}

		public static IContainer InjectFakes()
		{
			var container = new Container(x =>
			{
				x.Scan(s =>
				{
					s.Exclude(t => typeof(IRequest).IsAssignableFrom(t));
					s.Exclude(t => typeof(IRequest<>).IsAssignableFrom(t));
					// s.TheCallingAssembly();
					s.AssemblyContainingType<BusinessObjectPropertyMetaDataFactory>();
					s.AssemblyContainingType<User>();
					s.AssemblyContainingType<NamedConstant>();
					s.AssemblyContainingType<IUserPermissionsMap>();
                    s.AssemblyContainingType<IUsLegalProClient>();
                    s.AssemblyContainingType<CaseEventsUpdateHandler>();
                    s.AssemblyContainingType<CsvReader>();
					s.WithDefaultConventions();
					s.AddAllTypesOf<ISingleCaseTemplateGenerationStep>();
					s.AddAllTypesOf<IMultipleCasesTemplateGenerationStep>();
					s.AddAllTypesOf<IMultipleDefendantsTemplateGenerationStep>();
					s.AddAllTypesOf<ISaleTemplateGenerationStep>();
					s.AddAllTypesOf<IMultipleJudgmentCasesTemplateGenerationStep>();
					s.AddAllTypesOf<IFeeApplication>();
					s.AddAllTypesOf<ISuitStatisticWhereClause>();
					s.AddAllTypesOf<ISuitStatisticSelectClauseBuilder>();
					s.AddAllTypesOf<IBankruptcyStatisticWhereClause>();
					s.AddAllTypesOf<IBankruptcyStatisticSelectClauseBuilder>();
					s.AddAllTypesOf<IStatisticPreAggregationFilter>();
					s.AddAllTypesOf<IStatisticPostAggregationFilter>();
					s.AddAllTypesOf<IStatisticAggregator>();
					s.AddAllTypesOf<IRavenDbUpdater>();
					s.AddAllTypesOf<IAggregateRootConverter>();
					s.AssemblyContainingType<IMediator>();
					s.ConnectImplementationsToTypesClosing(typeof(NotificationHandler<>));
					s.ConnectImplementationsToTypesClosing(typeof(RequestHandler<>));
					s.ConnectImplementationsToTypesClosing(typeof(RequestHandler<,>));
					s.LookForRegistries();
				});
				x.For<ServiceFactory>().Use<ServiceFactory>(ctx => ctx.GetInstance);
				x.For<IBusinessObjectPropertyMetaDataFactory>().Use<BusinessObjectPropertyMetaDataFactory>();
				x.For<IDomainEntityValidator>().Use<DomainEntityValidator>();

                x.For<ISessionFactory>().Singleton()
                    .Use(y => y.GetInstance<ISessionFactoryBuilder>().Build());
                x.For<ICachingRepository>().ContainerScoped().Use<CachingRepository>();
                x.For<IUnitOfWork>().Use<UnitOfWork>().ContainerScoped();

            });
			IoCUtility.SetMainContainer(container);

			container.EjectAllInstancesOf<ISystemService>();
			container.EjectAllInstancesOf<IRepository>();
			container.EjectAllInstancesOf<IUniqueKeyValidator>();
			container.EjectAllInstancesOf<IFileSystemService>();
			container.EjectAllInstancesOf<IApplicationConfigurationSettingProvider>();
			container.EjectAllInstancesOf<ISuitStatisticsQueryRunner>();
			container.EjectAllInstancesOf<IFogbugzNotifier>();
			container.Configure(x =>
			{
				x.For<IUnitOfWork>().Use<UnitOfWorkFake>();
				x.For<ISystemService>().Use<SystemServiceShim>();
				x.For<ISaveService>().Use<SaveServiceFake>();
				x.For<IRepository>().Use<RepositoryShim>();
				x.For<IUniqueKeyValidator>().Use<UniqueKeyValidatorFake>();
				x.For<IFileSystemService>().Use<FileSystemServiceShim>();
				x.For<IApplicationConfigurationSettingProvider>().Use<ApplicationConfigurationSettingProviderFake>();
				x.For<ISuitStatisticsQueryRunner>().Use<SuitStatisticsQueryRunnerFake>();
				x.For<IFogbugzNotifier>().Use<FakeFogbugzNotifier>();
				x.For<ICourtCodeService>().Use<CourtCodeService>();
				x.For<IBaseUrlSource>().Use<ConfigFileWithRelativeTempBaseUrlSource>();
				x.For<IMessageCreator>().Use<MessageCreator>();
				x.For<IEFMClient>().Use<FakeEFMClient>();
                x.For<IX509CertificateSource>().Use<X509CertificateSourceFromFile>();
            });

			Configuration.ValidationMetaDataFactory = IoCUtility.GetInstance<IBusinessObjectPropertyMetaDataFactory>();

			ApplicationConfigurationSettingProviderFake.SetSetting(ApplicationConfigurationKeys.SuitSystem.AppBase, ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.AppBase]);
			ApplicationConfigurationSettingProviderFake.SetSetting(ConfigFileBaseUrlSource.ServiceBaseUrlConfigKey, ConfigurationManager.AppSettings[ConfigFileBaseUrlSource.ServiceBaseUrlConfigKey]);
			ApplicationConfigurationSettingProviderFake.SetSetting("CheckRavenPropertyAccountsForTaxes", "false");

			if (SuitSystem.Tests.Core.Fakes.FakeBootstrapper.UserLoginName is null) // so it runs once per test session		
			{
				SuitSystem.Tests.Core.Fakes.FakeBootstrapper.EnsureUserExists();
				IoCUtility.GetInstance<IRavenDocumentStoreInitializer>().RebuildIndexes();
			}

			// if this causes an exception then you are probably using IntegrationTestBase instead of SubcutaneousIntegrationTestBase
			// ReSharper disable once UnusedVariable
			var service = (ITestSystemService)IoCUtility.GetInstance<ISystemService>();
			return container;
		}
	}
}