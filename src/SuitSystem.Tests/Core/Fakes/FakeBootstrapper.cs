using System;
using System.Configuration;
using System.Linq;
using System.Security.Principal;
using System.Threading;

using EtlGate;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;
using MvbaCore.Interfaces;
using MvbaCore.Services;

using StructureMap;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Persistence.RavenDb.AggregateRootConverters;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

using Tests.Fakes;

using TexasCourtFiling.Services.eFileTexas;

using Configuration = FluentWebControls.Configuration;

namespace SuitSystem.Tests.Core.Fakes
{
	public static class FakeBootstrapper
	{
        // ReSharper disable once CollectionNeverQueried.Local
        private static readonly int[] UserLock = Array.Empty<int>();
        [CanBeNull]
		private static User _user;
		public static string UserLoginName => _user?.LoginName;

		public static IRepository CreateRepository()
		{
			IRepository repository = new RepositoryFake();

            if (!(_user is null))
            {
                _user.Id = 0;
                repository.Save(_user);
            }

            var pirate1939 = new PenaltyAndInterestRate
			{
				Name = "R",
				EffectiveTaxYear = SuitSystem.Core.Constants.Years.MinDateYear,
				PenaltyMonthlyRate = 0.01m,
				PenaltyMaxRate = 0.08m,
				PenaltyRateOffset = 0,
				InterestCalcType = InterestCalcType.Simple,
				OldInterestMonthlyRate = 0.005m,
				NewInterestMonthlyRate = 0.01m,
				CalculateFees = true
			};
			repository.Save(pirate1939);
			var pirate1981 = new PenaltyAndInterestRate
			{
				Name = "R",
				EffectiveTaxYear = 1981,
				PenaltyMonthlyRate = 0.01m,
				PenaltyMaxRate = 0.12m,
				PenaltyRateOffset = 0.05m,
				InterestCalcType = InterestCalcType.Simple,
				OldInterestMonthlyRate = 0.005m,
				NewInterestMonthlyRate = 0.01m,
				CalculateFees = true
			};
			repository.Save(pirate1981);

            var attorney = NewTestObject.Attorney();
            attorney.IsDefaultBankruptcyAttorney = true;
            repository.Save(attorney);


            return repository;
		}

		public static void EnsureCurrentUserPrincipal()
		{
			EnsureUserExists();
            // ReSharper disable once PossibleNullReferenceException
            Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity("test\\" + _user.LoginName), null);
		}

		public static IContainer InjectFakes()
		{
			var container = new Container(x =>
			{
				x.Scan(s =>
				{
					s.Exclude(t => typeof(IRequest).IsAssignableFrom(t));
					s.Exclude(t => typeof(IRequest<>).IsAssignableFrom(t));
					s.AssemblyContainingType<BusinessObjectPropertyMetaDataFactory>();
					s.AssemblyContainingType<User>();
					s.AssemblyContainingType<NamedConstant>();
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
			});

			Configuration.ValidationMetaDataFactory = IoCUtility.GetInstance<IBusinessObjectPropertyMetaDataFactory>();

			ApplicationConfigurationSettingProviderFake.SetSetting(ApplicationConfigurationKeys.SuitSystem.AppBase, ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.AppBase]);
			ApplicationConfigurationSettingProviderFake.SetSetting(ConfigFileBaseUrlSource.ServiceBaseUrlConfigKey, ConfigurationManager.AppSettings[ConfigFileBaseUrlSource.ServiceBaseUrlConfigKey]);
			ApplicationConfigurationSettingProviderFake.SetSetting("CheckRavenPropertyAccountsForTaxes", "false");
			EnsureUserExists();

			if (_user is null) // so it runs once per test session		
			{
				IoCUtility.GetInstance<IRavenDocumentStoreInitializer>().RebuildIndexes();
			}

			// if this causes an exception then you are probably using IntegrationTestBase instead of SubcutaneousIntegrationTestBase
			// ReSharper disable once UnusedVariable
			var service = (ITestSystemService)IoCUtility.GetInstance<ISystemService>();
			return container;
		}

		public static void EnsureUserExists()
        {

            if (IoCUtility.Container is null)
            {
                InjectFakes();
            }
            var repository = IoCUtility.GetInstance<IRepository>();
            var offices = repository.GetAll<Office>();
            if (!offices.Any())
            {
                var office = new Office
                {
                    Name = "Default Office " + Guid.NewGuid(),
                    OfficeType = OfficeType.Main,
                    MailingAddress = new Address
                    {
                        Street = "700 Jeffrey Way",
                        City = "Round Rock",
                        State = State.Texas,
                        ZipCode = "78665"
                    }
                };
                repository.Save(office);
                offices = repository.GetAll<Office>();
            }
            if (!(_user is null))
            {
                _user.Office = offices.First();
                return;
            }
            lock (UserLock)
            {
                if (_user is null)
                {
                    var office = offices.First();
                    var user = new User
                    {
                        LoginName = Guid.NewGuid().ToString(),
#pragma warning disable 618
                        CanChangeBankruptcies = true,
#pragma warning restore 618
                        Active = true,
                        FirstName = "Joe",
                        LastName = Guid.NewGuid().ToString(),
                        Office = office
                    };
                    user.Key = User.CreateKey(user.LoginName);

                    Thread.MemoryBarrier();
                    _user = user;
                    var mediator = IoCUtility.GetInstance<IMediator>();
                    var result = mediator.SaveToSqlServer(user);
                    result.IsSuccess().ShouldBeTrue(result.Text);
                }
            }
        }
	}
}