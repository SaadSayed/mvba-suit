using MediatR;

using MvbaCore;

using StructureMap;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Environment
{
	public class Bootstrapper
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
					s.AssemblyContainingType<User>();
					s.AssemblyContainingType<NamedConstant>();
					s.AssemblyContainingType<IMediator>();
					s.ConnectImplementationsToTypesClosing(typeof(NotificationHandler<>));
					s.ConnectImplementationsToTypesClosing(typeof(RequestHandler<>));
					s.ConnectImplementationsToTypesClosing(typeof(RequestHandler<,>));
					s.LookForRegistries();
				});
				x.For<ServiceFactory>().Use<ServiceFactory>(ctx => ctx.GetInstance);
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