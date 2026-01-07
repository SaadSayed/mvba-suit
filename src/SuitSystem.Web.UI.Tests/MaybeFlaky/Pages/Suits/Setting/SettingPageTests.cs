using System;
using System.Linq;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Suits.Setting
{
	[UsedImplicitly]
	public class SettingPageTests
	{
		[TestFixture]
		public class CourtCostJudgmentCasesShouldShowCosts : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_case_that_has_court_costs_judgment()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo("Anderson"),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"))
					.SetCourtType(CourtType.District)
					.SetCourtNumber("3rd")
					.Save_Setting()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets()
					.EditFirstAsSetting()
					.UiState(
						x =>
						{
							x.SpanWithId("spanWithdrawnCases").ScrollToIt();
							var listItemWrapper = x.ListWithId("lstActiveSettingCases").Rows().First();
							var findElement = listItemWrapper.Element.FindElement(By.Name("judgmentType"));

							findElement.SendKeys("courtcostsjudgment");
							findElement.ClickAndWaitForAngular(x);
							var courtCosts = listItemWrapper.Element.FindElement(By.Name("courtCosts"));
							courtCosts.Clear();
							courtCosts.SendKeys("130.00");
						})
					.Save();
			}
		}
	}
}