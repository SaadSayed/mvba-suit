using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.RenderAndNavigationTests.Reference.Suit.Counties
{
	[UsedImplicitly]
	public class CountyTests
	{
		[TestFixture]
		public class WhenAskedToSetUpDataEFileTexasConfiguration : BaseConfigurationTest
		{
			public const string CountyName = "Anderson";

			[Test][Retry(2)]
			public void Given_not_configured__should_not_display__case_configuration_paste_button()
			{
				Start
					.OnHomePage().Menu().Reference().Counties()
					.EditCountyWithName(CountyName)
					.OpenCaseConfiguration()
					.UiState(
						x => x.NavigationControlWithId("caseConfiguration_paste").IsVisible().ShouldBeFalse()
					);
			}

			[Test][Retry(2)]
			public void Given_not_configured__should_not_display__filing_code_configuration_paste_button()
			{
				Start
					.OnHomePage().Menu().Reference().Counties()
					.EditCountyWithName(CountyName)
					.OpenPartyConfiguration()
					.UiState(
						x => x.NavigationControlWithId("filingConfiguration_paste").IsVisible().ShouldBeFalse()
					);
			}

			[Test][Retry(2)]
			public void Given_not_configured__should_not_display__party_configuration_paste_button()
			{
				Start
					.OnHomePage().Menu().Reference().Counties()
					.EditCountyWithName(CountyName)
					.OpenPartyConfiguration()
					.UiState(
						x => x.NavigationControlWithId("partyConfiguration_paste").IsVisible().ShouldBeFalse()
					);
			}
		}
	}
}