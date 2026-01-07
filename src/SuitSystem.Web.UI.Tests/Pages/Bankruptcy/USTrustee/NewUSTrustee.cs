using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Pages.Bankruptcy.USTrustee
{
	[UsedImplicitly]
	public class NewUSTrustee
	{
		[TestFixture]
		public class When_US_trustee_is_added_from_common_trustees : BaseBrowserTestWithCanChangeBankruptciesAndLookUpPermission
		{
			[Test][Retry(2)]
			public void Should_populate_the_fields_based_on_the_common_trustee_values()
			{
                var trusteeModel = MenuWrapper.CreateCommonBankruptcyTrustee();

				Start.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddUSTrustee()
					.UiState(
						x => x.InputWithLabel("Common Trustee:").SetTo(trusteeModel.Name),
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.ZipPlus(y).HasTextValue(trusteeModel.Address.ZipPlus), errorMessage: "wait for zip plus to be populated"),
						x => x.InputWithLabel("Name:").ShouldBeEqualTo(trusteeModel.Name),
						x => x.InputWithLabel("Phone:").ShouldBeEqualTo(Utility.GetFormattedPhone(trusteeModel.Phone.Number.Substring(0, 3), trusteeModel.Phone.Number.Substring(3), "")),
						x => x.InputWithId("phone_extension").ShouldBeEqualTo(trusteeModel.Phone.Extension),
						x => x.InputWithLabel("Fax:").ShouldBeEqualTo(Utility.GetFormattedPhone(trusteeModel.Fax.Number.Substring(0, 3), trusteeModel.Fax.Number.Substring(3), "")),
						x => x.InputWithId("fax_extension").ShouldBeEqualTo(trusteeModel.Fax.Extension),
						x => x.InputWithLabel("Email:").ShouldBeEqualTo(trusteeModel.Email),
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