using MediatR;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;
using MvbaCore.Services;

using NHibernate;

using StructureMap;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Infrastructure.Persistence;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.TaxCalculation;

using TexasCourtFiling;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

namespace SuitSystem.Utilities.DatabaseRebuild
{
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class Bootstrapper
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
		private static IContainer BootstrapStructureMap()
		{
			return new Container(x =>
			{
				x.Scan(s =>
				{
					s.Exclude(t => typeof(IRequest).IsAssignableFrom(t));
					s.Exclude(t => typeof(IRequest<>).IsAssignableFrom(t));
					s.TheCallingAssembly();
					s.AssemblyContainingType<FileSystemService>();
					s.AssemblyContainingType<IDomainEntityValidator>();
					s.AssemblyContainingType<NamedConstant>();
					s.AssemblyContainingType<User>();
					s.AddAllTypesOf<IFeeApplication>();
					s.AssemblyContainingType<ICourtCodeService>();
                    s.AssemblyContainingType<IUsLegalProClient>();
                    s.AssemblyContainingType<IApplicationConfigurationSettingProvider>();
					s.AddAllTypesOf<ISuitStatisticWhereClause>();
					s.AddAllTypesOf<ISuitStatisticSelectClauseBuilder>();
					s.AddAllTypesOf<IBankruptcyStatisticWhereClause>();
					s.AddAllTypesOf<IBankruptcyStatisticSelectClauseBuilder>();
					s.AddAllTypesOf<IStatisticPreAggregationFilter>();
					s.AddAllTypesOf<IStatisticPostAggregationFilter>();
					s.AddAllTypesOf<IEmailSettingsProvider>();
					s.AddAllTypesOf<IStatisticAggregator>();
					s.AssemblyContainingType<IMediator>();
                    s.AddAllTypesOf<IRavenDbUpdater>();
                    s.AddAllTypesOf<IRavenDataUpdater>();
					s.ConnectImplementationsToTypesClosing(typeof(NotificationHandler<>));
					s.ConnectImplementationsToTypesClosing(typeof(RequestHandler<>));
					s.ConnectImplementationsToTypesClosing(typeof(RequestHandler<,>));
					s.WithDefaultConventions();
					s.LookForRegistries();
				});

                x.For<ServiceFactory>().Use<ServiceFactory>(ctx => ctx.GetInstance);

                x.For<ISessionFactory>()
                    .Use(context => context.GetInstance<SessionFactoryBuilder>().Build())
                    .ContainerScoped();

                // 2. Configure the ISession to be Per-Operation scoped using ContainerScoped()
                //    This means a new instance is created once per nested container (i.e., per request/operation).
                x.For<ISession>().ContainerScoped().Use(
                    context => context.GetInstance<ISessionFactory>().OpenSession()
                );

                // 3. Configure the IUnitOfWork mappings
                x.For<IUnitOfWork>()
                    .ContainerScoped()
                    .Use<UnitOfWork>();

				x.For<IDomainEntityValidator>().Use<DomainEntityValidator>();
				x.For<IBaseUrlSource>().Use<ConfigFileWithRelativeTempBaseUrlSource>();
				x.For<IX509CertificateSource>().Use<X509CertificateSourceFromFile>();
				x.For<IUniqueKeyValidator>().Use<UniqueKeyValidator>();
				x.For<ICriteriaFactory>().Use<CriteriaFactory>();
			});
		}

		public static IContainer Bootstrap()
		{
            if (!(IoCUtility.MainContainer is null))
            {
                return IoCUtility.MainContainer;
            }

            var container = BootstrapStructureMap();
            IoCUtility.SetMainContainer(container);
            return container;
		}
    }
}