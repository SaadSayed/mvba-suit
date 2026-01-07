using System;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Pages.Bankruptcy.BankruptcyCase
{
	[UsedImplicitly]
	public class BankruptcyCaseNewPageTests
	{
		[TestFixture]
		public class When_debtor_attorney_is_added_from_common_attorneys : BaseBrowserTestWithCanChangeBankruptciesAndLookUpPermission
		{
			[Test][Retry(2)]
			public void Should_populate_the_fields_based_on_the_common_attorney_values()
            {
                var attorneyModel = MenuWrapper.CreateCommonBankruptcyAttorney();

                Start
                    .OnTheNewBankruptcyPage()
					.FillPacerData()
					.UiState(
						x => x.InputWithId("pacerSummary").SetTo("")
					)
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails()
					.UiState(x => x.NavigationControlWithId("lnkAddbankruptcyAttorneys").ClickAndWaitForAngular())
					.UiState("populate from common attorney",
						x => x.InputWithLabel("Common Attorney:").SetTo(attorneyModel.Name),
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.ZipPlus(y).HasTextValue(attorneyModel.Address.ZipPlus), errorMessage: "wait for zip plus to be populated"),
						x => x.InputWithId("name").ShouldBeEqualTo(attorneyModel.Name),
						x => x.InputWithId("phone_number").ShouldBeEqualTo(Utility.GetFormattedPhone(attorneyModel.Phone.Number.Substring(0, 3), attorneyModel.Phone.Number.Substring(3), "")),
						x => x.InputWithId("phone_extension").ShouldBeEqualTo(attorneyModel.Phone.Extension),
						x => x.InputWithId("fax_number").ShouldBeEqualTo(Utility.GetFormattedPhone(attorneyModel.Fax.Number.Substring(0, 3), attorneyModel.Fax.Number.Substring(3), "")),
                        x => x.InputWithId("fax_extension").ShouldBeEqualTo(attorneyModel.Fax.Extension),
						x => x.InputWithId("email").ShouldBeEqualTo(attorneyModel.Email),
						x => AddressWrapper.Controls.Generic.CareOf(x).ShouldBeEqualTo(attorneyModel.Address.CareOf),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo(attorneyModel.Address.Street),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo(attorneyModel.Address.City),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo(State.GetFor(attorneyModel.Address.State.Key).Description),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldBeEqualTo(attorneyModel.Address.ZipCode),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo(attorneyModel.Address.ZipPlus)
					);
			}
		}

		[TestFixture]
		[Explicit]
		public class When_pacer_data_is_pasted_via_keyboard : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Should_get_success_message()
			{
				// this test currently doesn't work on the build box, only run it on developer boxes
				var machineName = Environment.MachineName.ToLower();
				if (machineName.Contains("buildagents"))
				{
					return;
				}

				Start
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.UiState(
						x => x.TextBoxWithId("pacerSummary").KeyboardSelectAll().KeyboardCopy()
					).SaveWithPacerData();
				Start
					.OnTheNewBankruptcyPage()
					.FillPacerDataByKeyboardPaste()
					.SaveWithPacerData();
			}
		}

		[TestFixture]
		public class When_on_the_Bankruptcy_new_page : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void State_field_should_contain_only_US_States()
			{
				Start
					.OnTheNewBankruptcyPage()
					.UiState(
						x => x.InputWithLabel("Court State: ").ShouldNotHaveOption("British Columbia"),
						x => x.InputWithLabel("Court State: ").ShouldNotHaveOption("Sinaloa"),
						x => x.InputWithLabel("Court State: ").ShouldNotHaveOption("Unknown"),
						x => x.InputWithLabel("Court State: ").ShouldNotHaveOption("Foreign"),
						x => x.InputWithLabel("Court State: ").ShouldHaveOption("Texas")
					);
			}
		}

		[TestFixture]
		public class When_trustee_is_added_from_common_trustees : BaseBrowserTestWithCanChangeBankruptciesAndLookUpPermission
		{
			[Test][Retry(2)]
			public void Should_populate_the_fields_based_on_the_common_trustee_values()
			{
                var trusteeModel = MenuWrapper.CreateCommonBankruptcyTrustee();

                Start
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.UiState(
						x => x.InputWithId("pacerSummary").SetTo("")
					)
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails()
					.UiState(x => x.NavigationControlWithId("lnkAddtrustees").ClickAndWaitForAngular())
					.UiState(
						x => x.DropDownListWithLabel("Common Trustee:").Select(trusteeModel.Name, false),
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.ZipPlus(y).HasTextValue(trusteeModel.Address.ZipPlus), errorMessage: "wait for trustee zip plus to be populated"),
						x => x.InputWithId("name").ShouldBeEqualTo(trusteeModel.Name),
						x => x.InputWithId("phone_number").ShouldBeEqualTo(Utility.GetFormattedPhone(trusteeModel.Phone.Number.Substring(0, 3), trusteeModel.Phone.Number.Substring(3), "")),
						x => x.InputWithId("phone_extension").ShouldBeEqualTo(trusteeModel.Phone.Extension),
						x => x.InputWithId("fax_number").ShouldBeEqualTo(Utility.GetFormattedPhone(trusteeModel.Fax.Number.Substring(0, 3), trusteeModel.Fax.Number.Substring(3), "")),
						x => x.InputWithId("fax_extension").ShouldBeEqualTo(trusteeModel.Fax.Extension),
						x => x.InputWithId("email").ShouldBeEqualTo(trusteeModel.Email),
						x => AddressWrapper.Controls.Generic.CareOf(x).ShouldBeEqualTo(trusteeModel.Address.CareOf),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo(trusteeModel.Address.Street),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo(trusteeModel.Address.City),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo(State.GetFor(trusteeModel.Address.State.Key).Description),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldBeEqualTo(trusteeModel.Address.ZipCode),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo(trusteeModel.Address.ZipPlus)
					);
			}
		}
	}
}