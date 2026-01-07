using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Accounts
{
	[UsedImplicitly]
	public class AccountSearchTests
	{
		[TestFixture]
		public class AccountSearch_download_tests : BrowserTestBase
		{
			private const string CountyName = "Bosque County";

            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
			}

			[Test][Retry(2)]
			public void Given_all_accounts_are_selected__Should_be_able_to_download__worksheet()
			{
				Start
					.OnHomePage()
					.Menu()
					.Accounts()
					.AccountSearch()
					.SelectJurisdiction(CountyName)
					.Search()
					.SelectAll()
					.Show_download_menu()
					.Download_Worksheet()
					;
			}
		}

		[UsedImplicitly]
		public class SubstantialListPageOwnerTests
		{
			[TestFixture]
			public class SubstantialList_owner_download_tests : BrowserTestBase
			{
                protected override void BeforeFirstTest()
                {
                    base.BeforeFirstTest();
                    PreserveRavenDb = true;
                    EnterprisePropertyAccountData.Populate("BosqueDataload.data");
				}

				[Test][Retry(2)]
				public void Given_an_account_is_selected__Should_be_able_to_download__Worksheet()
				{
					Start
						.OnHomePage().Menu().Accounts().SubstantialList()
						.ByOwner()
						.SelectJurisdiction("Bosque County")
						.Search()
						.SelectAll()
						.Show_download_menu()
						.Download_Worksheet()
						;
				}
			}
		}
	}
}