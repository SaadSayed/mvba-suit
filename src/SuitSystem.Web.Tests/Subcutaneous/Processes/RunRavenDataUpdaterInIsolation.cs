using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.RavenDataUpdaters;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes
{
	[UsedImplicitly]
	public class RunRavenDataUpdaterInIsolation
	{

		[TestFixture]
		[Explicit("dev only")]
		public class When_asked_to_run_a_RavenDataUpdater_in_isolation : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_run_it()
			{
				IoCUtility.GetInstance<RavenDataUpdater_0040_Comstock_ISD_Account_Conversion>().Update();
			}

		}

	}
}

