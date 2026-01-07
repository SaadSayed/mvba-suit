using System.Linq;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;
using SuitSystem.Web.UI.EFiling.Tests.EFile;
using SuitSystem.Web.UI.EFiling.Tests.Wrappers.Extensions;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.RenderAndNavigationTests.Suit.Efile
{
	[UsedImplicitly]
	public class EFileTests
	{
		private const string Attorney = "Mary Vaughn";

		[TestFixture]
		public class Given_a_user_with_no_eFileTexas_mapping : EFileTestBase
		{
			private const string CountyName = "Gregg";

			[Test][Retry(2)]
            public void Should_show_the_disabled_Create_New_Filing_Envelope_button()
            {
                if (IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage)
                {
                    return;
                }
                if (!EnvironmentExtensions.IsProgrammerBox())
                {
                    return;
                }
                WithIsAdminPermission(true);

				var mediator = IoCUtility.GetInstance<IMediator>();
				var attorney = mediator.GetAllAttorneys().FirstOrDefault(x => x.Name == Attorney);
				Assert.That(attorney, Is.Not.Null);

				Start.OnHomePage()
					.Menu().Reference().Counties()
					.EditCountyWithName(CountyName)
					.OpenCaseConfiguration()
					.EnableEfiling(true)
					.EnableEfilingLink(true)
					.SetUpEFileTexasConfiguration(EFileTexasSettingConstants.CountyCourt, EFileTexasSettingConstants.SuitCaseType2)
					.ReturnToHomePage()
					.Menu().Reference().Users()
					.EditUserWithId(CurrentUser)
					.ChangeEFileTexasEmail("")
					.ChangeEFileTexasPassword("aaa")
					.Save();

				WithEFilingEnabled(false);
				WithIsAdminPermission(false);

				Start.OnHomePage()
					.Suits()
					.CreateNewCase().FillMinimalFieldsWithCounty(CountyName).Save()
					.ReturnToCaseDetail()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewDefendant().FillMinimalFields().Save().ReturnToCase()
					.EFile()
					.UiState(
						x =>
						{
							var spans = x.SpansWithClassName("button").Where(y=>y.IsVisible().IsTrue).ToList();
							var spansWithText = spans.Where(y=>y.Text().Contains("Create New Filing Envelope").IsTrue).ToList();
							spansWithText.First().ShouldBeVisible();
						})
					.ReturnToCase();
			}
		}
	}
}