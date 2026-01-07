using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.DocumentSelection.NewCase
{
	[TestFixture]
	public class PleaOfInterventionTemplateGenerationTests : BrowserTestBase
	{
		[Test][Retry(2)]
		public void Can_generate_PleaOfIntervention()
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
					x => x.WaitUntil(y => !AddressWrapper.Controls.ServiceAddressPrefix.City(x).HasTextValue(""), errorMessage: "focus on care-of, wait for city to populate")
				)
				.Save()
				.BackToCase()
				.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
				.NewIntervenor().AsMvbaClient().Save().ReturnToCase()
				.SelectDocuments()
				.NewCase()
				.Select(DocumentType.PleaOfIntervention)
				.Continue()
				.Generate();
		}
	}
}