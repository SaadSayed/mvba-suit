using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.DocumentSelection.PreSuitLetter
{
	[TestFixture]
	public class GeneratePreSuitPersonalPropertySeizureTests : BrowserTestBase
	{
		[Test][Retry(2)]
		public void Check_Generate_button_visibility_when_required_Deadline_Date_field_content_changes()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.ReturnToCase()
				.NewDefendant().FillMinimalFields()
				.UiState(
					x => x.InputWithLabel("Service Type:").SetTo(ServiceType.PersonalService.Description))
				.SetServiceAddressCountry(Country.UnitedStates)
				.UiState(
					x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
					x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).SetTo("78665"),
					x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
					x => x.WaitUntil(y => !AddressWrapper.Controls.ServiceAddressPrefix.City(x).HasTextValue(""), errorMessage:"focus on care-of, wait for service city to populate")
				)
				.Save()
				.BackToCase()
				.NewPlaintiff().AsMvbaClient().Save().Save()
				.ReturnToCase()
				.SelectDocuments()
				.PreSuitLetter()
				.Select(DocumentType.PreSuitPersonalPropertySeizureLetter)
				.Continue()
				.UiState(
					x => x.TextBoxWithId("deadlineDate").SetTo("4"),
					x => PreSuitLetterDocumentDetailsPageWrapper.Controls.Generate(x).IsVisible().ShouldBeTrue("Should see Generate because Deadline Date is NOT empty")
				)
				.UiState(
					x => x.TextBoxWithId("deadlineDate").SetTo(""),
					x => x.TextBoxWithId("deadlineDate").Tab(2)
				)
				.UiState(
					x => x.TextBoxWithId("deadlineDate").SetTo(""),
					x => PreSuitLetterDocumentDetailsPageWrapper.Controls.Generate(x).Click(),
					x => x.get_error_message_angular("Deadline date is required")
				)
				.UiState(
					x => x.TextBoxWithId("deadlineDate").SetTo("11/02/2019"),
					x => PreSuitLetterDocumentDetailsPageWrapper.Controls.Generate(x).Click(),
					x => x.WaitForSpinnerToHide(),
					x => x.TableWithId("documentGenerationResults").IsVisible().ShouldBeTrue()
				);
		}
	}
}