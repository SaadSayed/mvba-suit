using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.ApiTests.Bankruptcy.Tract
{
	[UsedImplicitly]
	public class BankruptcyTractMergePageTests
	{
		[TestFixture]
		public class When_splitting_a_bankruptcy_tract : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Given_a_bankruptcy_tract_with_2_property_accounts__should_split_them_into_2_tracts()
			{
				Start.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToTractPage()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToTractPage()
                    .SplitTract()
					.UiState(
						x => x.CheckBoxesWithName("propertyAccountIds").First().CheckIt(),
						x => BankruptcySplitTractPageWrapper.Controls.SplitTract(x).Click(),
						x => x.get_success_message_angular("Bankruptcy Tract was successfully split")
					)
					.UiState(
						x =>
						{
							var spanWrappers = x.SpansWithClassName("tractNumbers").Select(y => y.Text()).ToList();
							spanWrappers.Count.ShouldBeEqualTo(2);
							spanWrappers.Any(y => y == "1").ShouldBeTrue();
							spanWrappers.Any(y => y == "2").ShouldBeTrue();
						});
			}
		}
	}
}