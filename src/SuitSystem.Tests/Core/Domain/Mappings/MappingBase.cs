using NUnit.Framework;

namespace SuitSystem.Tests.Core.Domain.Mappings
{
	public class MappingBase
	{
		protected IFluentNHibernateSessionProvider SessionProvider;

		[TearDown]
		public void AfterEachTest()
		{
			SessionProvider.ResetSession();
		}

		[OneTimeSetUp]
		public void BeforeFirstTest()
		{
			SessionProvider = new FluentNHibernateSessionProvider();
		}
	}
}