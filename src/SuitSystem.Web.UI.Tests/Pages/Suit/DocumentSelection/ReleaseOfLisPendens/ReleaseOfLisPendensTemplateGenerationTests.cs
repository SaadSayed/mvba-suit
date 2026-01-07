using System;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.DocumentSelection.ReleaseOfLisPendens
{
	[TestFixture]
	public class ReleaseOfLisPendensTemplateGenerationTests : BrowserTestBase
	{
		[Test][Retry(2)]
		public void Can_generate_from_working_set()
		{
			Start.OnMyWorkingSetsPage()
				.CreateNewWorkingSet()
				.SetName("release")
				.SetType(WorkingSetType.Normal)
				.Save();

			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields()
				.SetCauseNumber(Guid.NewGuid().ToString())
				.SetDateFiled("5/1/2013")
				.SetCounty("Anderson")
				.SetCourtNumber("3rd")
				.Save()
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
					x => x.WaitUntil(y => !AddressWrapper.Controls.ServiceAddressPrefix.City(x).HasTextValue(""), errorMessage:"focus on care-of, wait for city to populate")
				)
				.Save()
				.BackToCase()
				.NewPlaintiff().AsMvbaClient().Save().Save()
				.ReturnToCase()
				.Edit()
				.UiState(
					x => x.InputWithLabel("Judgment Type:").SetTo("Judgment"),
					x => x.InputWithLabel("Judgment Date:").SetTo("5/2/2013")
				)
				.Save()
				.SelectDocuments()
				.Judgment()
				.Select(DocumentType.Judgment)
				.Continue()
				.Generate("Case Documents Generation Results")
				.ReturnToCase()
				.AddToActiveWorkingSet()
				.SelectDocuments()
				.DismissalsAndReleases()
				.Select(DocumentType.Nonsuit)
				.Continue()
				.Generate()
				.ReturnToCase()
				.Menu().WorkingSets().EditFirstAsNormalWorkingSet()
				.UiState(x => x.CheckBoxWithId("selectAll_cases").CheckIt())
				.GenerateReleaseOfLisPendens()
				.Generate();
		}
	}
}