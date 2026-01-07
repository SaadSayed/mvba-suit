using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;

using StructureMap;
using StructureMap.Web;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Infrastructure.Persistence;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Web.Actions.Reference.Mediator;

namespace SuitSystem.Tests.Core
{
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	[UsedImplicitly]
	public class Bootstrapper
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
		private static IContainer BootstrapStructureMap()
		{
			var container = new Container(x =>
			{
				x.Scan(s =>
				{
					s.ExcludeType<ClearCountyFilingCodeConfigurations.Request>();
					s.Exclude(t => typeof(IRequest).IsAssignableFrom(t));
					s.Exclude(t => typeof(IRequest<>).IsAssignableFrom(t));
					s.AssemblyContainingType<IApplicationConfigurationSettingProvider>();
					s.AssemblyContainingType<Case>();
					s.AssemblyContainingType<SessionFactoryBuilder>();
					s.AssemblyContainingType<NamedConstant>();
					s.AddAllTypesOf<ISuitStatisticSelectClauseBuilder>();
					s.AddAllTypesOf<ISuitStatisticWhereClause>();
					s.AddAllTypesOf<IBankruptcyStatisticSelectClauseBuilder>();
					s.AddAllTypesOf<IBankruptcyStatisticWhereClause>();
					s.AddAllTypesOf<IFeeApplication>();
					s.AssemblyContainingType<IMediator>();
					s.ConnectImplementationsToTypesClosing(typeof(NotificationHandler<>));
					s.ConnectImplementationsToTypesClosing(typeof(RequestHandler<>));
					s.ConnectImplementationsToTypesClosing(typeof(RequestHandler<,>));
					s.WithDefaultConventions();
					s.LookForRegistries();
				});
				x.For<IUnitOfWork>().LifecycleIs(WebLifecycles.Hybrid).Use<UnitOfWork>();
				x.For<ServiceFactory>().Use<ServiceFactory>(ctx => ctx.GetInstance);
			});
			return container;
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