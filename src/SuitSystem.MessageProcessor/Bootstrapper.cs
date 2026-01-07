using System;
using System.Security.Principal;
using System.Threading;

using EtlGate;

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
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.TaxCalculation;

using TexasCourtFiling;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

namespace SuitSystem.MessageProcessor
{
	// ReSharper disable once ClassNeverInstantiated.Global
	public class Bootstrapper
	{
        public static Action<ConfigurationExpression> GetConfigurationAction()
        {
            return x =>
            {
                x.Scan(s =>
                {
                    s.Exclude(t => typeof(IRequest).IsAssignableFrom(t));
                    s.Exclude(t => typeof(IRequest<>).IsAssignableFrom(t));
                    s.TheCallingAssembly();
                    s.AssemblyContainingType<FileSystemService>();
                    s.AssemblyContainingType<NamedConstant>();
                    s.AssemblyContainingType<User>();
                    s.AddAllTypesOf<IFeeApplication>();
                    s.AssemblyContainingType<ICourtCodeService>();
                    s.AssemblyContainingType<IUsLegalProClient>();
                    s.AssemblyContainingType<IApplicationConfigurationSettingProvider>();
                    s.AssemblyContainingType<IDelimitedDataReader>();
                    s.AddAllTypesOf<ISuitStatisticWhereClause>();
                    s.AddAllTypesOf<ISuitStatisticSelectClauseBuilder>();
                    s.AddAllTypesOf<IBankruptcyStatisticWhereClause>();
                    s.AddAllTypesOf<IBankruptcyStatisticSelectClauseBuilder>();
                    s.AddAllTypesOf<IStatisticPreAggregationFilter>();
                    s.AddAllTypesOf<IStatisticPostAggregationFilter>();
                    s.AddAllTypesOf<IEmailSettingsProvider>();
                    s.AddAllTypesOf<IStatisticAggregator>();
                    s.AddAllTypesOf<IRavenDbUpdater>();
                    s.AddAllTypesOf<IRavenDataUpdater>();
                    s.AssemblyContainingType<IMediator>();
                    s.ConnectImplementationsToTypesClosing(typeof(NotificationHandler<>));
                    s.ConnectImplementationsToTypesClosing(typeof(RequestHandler<>));
                    s.ConnectImplementationsToTypesClosing(typeof(RequestHandler<,>));
                    s.WithDefaultConventions();
                    s.AddAllTypesOf<IMessageHandler>();
                    s.LookForRegistries();
                });
                x.For<IX509CertificateSource>().Use<X509CertificateSourceFromFile>();
                x.For<ServiceFactory>().Use<ServiceFactory>(ctx => ctx.GetInstance);

                // 2. SessionFactory Builder (Must be registered since it takes dependencies)
                x.ForConcreteType<SessionFactoryBuilder>()
                    .Configure.Singleton(); // Must be Singleton if ISessionFactory is Singleton and uses it eagerly

                // 3. SessionFactory (Singleton)
                x.For<ISessionFactory>()
                    .Use(context => context.GetInstance<SessionFactoryBuilder>().Build())
                    .Singleton();

                // 4. Configure the ISession to be Per-Operation scoped using ContainerScoped()
                //    This means a new instance is created once per nested container (i.e., per request/operation).
                x.For<ISession>().ContainerScoped().Use(
                    context => context.GetInstance<ISessionFactory>().OpenSession()
                );

                // 5. Configure the IUnitOfWork mappings
                x.For<IUnitOfWork>()
                    .ContainerScoped()
                    .Use<UnitOfWork>();

                // 6. Explicitly scope the CachingRepository to ensure correct cleanup
                // It must share the same scope as IUnitOfWork/ISession.
                x.For<ICachingRepository>()
                    .ContainerScoped()
                    .Use<CachingRepository>();
            };
        }

        private static IContainer BootstrapStructureMap()
		{
			var container = new Container(GetConfigurationAction());
			return container;
		}

		public static IContainer Bootstrap()
		{
			if (!(IoCUtility.MainContainer is null))
			{
				return IoCUtility.MainContainer;
			}

            var container = BootstrapStructureMap();
            IoCUtility.SetMainContainer(container); // sets MainContainer
			Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity("notesvr\\" + "mvbadevl"), null);
			return container;
		}
	}
}