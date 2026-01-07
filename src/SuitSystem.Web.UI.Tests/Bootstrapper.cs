using System;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using NHibernate;

using StructureMap;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Infrastructure.Persistence;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb.AggregateRootConverters;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Controllers.ActionFilters;

using TexasCourtFiling;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

namespace SuitSystem.Web.UI.Tests
{
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
    public class Bootstrapper
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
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
                    s.AssemblyContainingType<User>();
                    s.AssemblyContainingType<PathUtility>();
                    s.AssemblyContainingType<NamedConstant>();
                    s.AssemblyContainingType<FileSystemService>();
                    s.AssemblyContainingType<ICourtCodeService>();
                    s.AssemblyContainingType<IUsLegalProClient>();
                    s.WithDefaultConventions();
                    s.Convention<XpertdocTemplateConvention>();
                    s.AddAllTypesOf<IRavenDataUpdater>();
                    s.AddAllTypesOf<ISingleCaseTemplateGenerationStep>();
                    s.AddAllTypesOf<IMultipleCasesTemplateGenerationStep>();
                    s.AddAllTypesOf<IMultipleJudgmentCasesTemplateGenerationStep>();
                    s.AddAllTypesOf<IMultipleDefendantsTemplateGenerationStep>();
                    s.AddAllTypesOf<ISaleTemplateGenerationStep>();
                    s.AddAllTypesOf<IFeeApplication>();
                    s.AddAllTypesOf<ISuitStatisticWhereClause>();
                    s.AddAllTypesOf<ISuitStatisticSelectClauseBuilder>();
                    s.AddAllTypesOf<IBankruptcyStatisticWhereClause>();
                    s.AddAllTypesOf<IBankruptcyStatisticSelectClauseBuilder>();
                    s.AddAllTypesOf<IStatisticPreAggregationFilter>();
                    s.AddAllTypesOf<IStatisticPostAggregationFilter>();
                    s.AddAllTypesOf<IStatisticAggregator>();
                    s.AddAllTypesOf<IRavenDbUpdater>();
                    s.AddAllTypesOf<IEmailSettingsProvider>();
                    s.AddAllTypesOf<IAggregateRootConverter>();
                    s.AddAllTypesOf<IMessageHandler>();
                    s.AssemblyContainingType<IMediator>();
                    s.ConnectImplementationsToTypesClosing(typeof(NotificationHandler<>));
                    s.ConnectImplementationsToTypesClosing(typeof(RequestHandler<>));
                    s.ConnectImplementationsToTypesClosing(typeof(RequestHandler<,>));
                    s.LookForRegistries();
                });
                x.For<IX509CertificateSource>().Use<X509CertificateSourceFromFile>();

                // 2. SessionFactory Builder (Must be registered since it takes dependencies)
                x.ForConcreteType<SessionFactoryBuilder>()
                    .Configure.Singleton(); // Must be Singleton if ISessionFactory is Singleton and uses it eagerly

                // 3. SessionFactory (Singleton)
                x.For<ISessionFactory>()
                    .Use(context => context.GetInstance<SessionFactoryBuilder>().Build())
                    .Singleton();

                // 4. ISession (Scoped per test/container)
                x.For<ISession>()
                    .Use(context => context.GetInstance<ISessionFactory>().OpenSession())
                    .ContainerScoped();

                // 5. IUnitOfWork (Scoped per test/container)
                x.For<IUnitOfWork>()
                    .Use<UnitOfWork>()
                    .ContainerScoped();

                x.For<ISaveService>().Use<SaveService>();
                x.For<ILogActionFilter>().Use<LogActionFilter>();
                x.For<IBaseUrlSource>().Use<ConfigFileWithRelativeTempBaseUrlSource>();
                x.For<ServiceFactory>().Use<ServiceFactory>(ctx => ctx.GetInstance);
            };
        }

        public virtual IContainer BootstrapStructureMap()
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

            var container = new Container(GetConfigurationAction());
            IoCUtility.SetMainContainer(container);
            return container;
        }
    }
}