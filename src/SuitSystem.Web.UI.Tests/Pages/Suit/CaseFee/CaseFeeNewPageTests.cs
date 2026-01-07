using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.CaseFee
{
	[TestFixture]
	public class CaseFeeNewPageTests : BrowserTestBase
	{
		[Test][Retry(2)]
		public void Given_the__Save__button_is_clicked()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewCaseFee()
				.SetTypeTo(SuitCaseFeeType.CourtCosts)
				.Save()
				.UiState(
					x => x.is_on_Edit_page<Core.Domain.CaseFee>(),
					x => x.get_save_success_message_angular<Core.Domain.CaseFee>()
					);

		}

		[Test][Retry(2)]
		public void Given_the__Save__button_is_clicked_for_saving_2_case_fees()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewCaseFee()
				.SetTypeTo(SuitCaseFeeType.CourtCosts)
				.Save()
				.AddNewCaseFee()
				.SetTypeTo(SuitCaseFeeType.Liens)
				.Save()
				.UiState(
					x => x.is_on_Edit_page<Core.Domain.CaseFee>(),
					x => x.get_save_success_message_angular<Core.Domain.CaseFee>()
				);
		}

		[Test][Retry(2)]
		public void Given_an_inactive_case_with_an_unpaid_case_fee__should_be_able_to_change_it_to_paid()
		{
			Start
				.WithANewSuit_click_Create_Case()
				.FillMinimalFields()
				.Save()
				.ReturnToCaseDetail()
				.NewCaseFee()
				.SetTypeTo(SuitCaseFeeType.CourtCosts)
				.Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.ReturnToCase()
				.NewDefendant().FillMinimalFields().Save()
				.BackToCase()
				.NewPlaintiff().AsMvbaClient().Save().Save()
				.ReturnToCase()
				.SelectDocuments()
				.NewCase()
				.Select(DocumentType.Petition)
				.Continue()
				.Generate()
				.SelectDocuments()
				.NewCase()
				.Select(DocumentType.Citation)
				.Continue()
				.UiState(
					x => x.Set("Signing Attorney: ").SelectAnyOptionExcept("Select"),
					x => x.CheckBoxesWithName("citationsFor").Count().ShouldBeGreaterThan(0)
				)
				.Generate()
				.SelectDocuments()
				.DismissalsAndReleases()
				.Select(DocumentType.DismissalMotionAndOrderCostsPaid)
				.Continue()
				.Generate()
				.ReturnToCase()
				.EditARandomCaseFee()
				.UiState("case fee paid is editable",
					x => x.CheckBoxWithId("paid").Element.Enabled.ShouldBeTrue(),
					x => x.CheckBoxWithId("paid").CheckIt()
				)
				.Save()
				.UiState("case fee paid is editable",
					x => x.CheckBoxWithId("paid").Element.Enabled.ShouldBeTrue()
				);
		}

		[Test][Retry(2)]
		public void Given_an_inactive_case_with_an_unpaid_case_fee__should_be_able_to_change_the_payee()
		{
			Start
				.WithANewSuit_click_Create_Case()
				.FillMinimalFields()
				.Save()
				.ReturnToCaseDetail()
				.NewCaseFee()
				.SetTypeTo(SuitCaseFeeType.CourtCosts)
				.Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.ReturnToCase()
				.NewDefendant().FillMinimalFields().Save()
				.BackToCase()
				.NewPlaintiff().AsMvbaClient().Save().Save()
				.ReturnToCase()
				.SelectDocuments()
				.NewCase()
				.Select(DocumentType.Petition)
				.Continue()
				.Generate()
				.SelectDocuments()
				.NewCase()
				.Select(DocumentType.Citation)
				.Continue()
				.UiState(
					x => x.Set("Signing Attorney: ").SelectAnyOptionExcept("Select"),
					x => x.CheckBoxesWithName("citationsFor").Count().ShouldBeGreaterThan(0)
				)
				.Generate()
				.SelectDocuments()
				.DismissalsAndReleases()
				.Select(DocumentType.DismissalMotionAndOrderCostsPaid)
				.Continue()
				.Generate()
				.ReturnToCase()
				.EditARandomCaseFee()
				.UiState("case fee payee is editable",
					x => x.TextBoxWithLabel("Payee:").Element.Enabled.ShouldBeTrue(),
					x => x.TextBoxWithLabel("Payee:").SetTo("Bob")
				)
				.Save();
		}
		[Test][Retry(2)]
		public void Given_an_inactive_case_with_an_unpaid_case_fee__should_be_able_to_change_the_description()
		{
			Start
				.WithANewSuit_click_Create_Case()
				.FillMinimalFields()
				.Save()
				.ReturnToCaseDetail()
				.NewCaseFee()
				.SetTypeTo(SuitCaseFeeType.CourtCosts)
				.Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.ReturnToCase()
				.NewDefendant().FillMinimalFields().Save()
				.BackToCase()
				.NewPlaintiff().AsMvbaClient().Save().Save()
				.ReturnToCase()
				.SelectDocuments()
				.NewCase()
				.Select(DocumentType.Petition)
				.Continue()
				.Generate()
				.SelectDocuments()
				.NewCase()
				.Select(DocumentType.Citation)
				.Continue()
				.UiState(
					x => x.Set("Signing Attorney: ").SelectAnyOptionExcept("Select"),
					x => x.CheckBoxesWithName("citationsFor").Count().ShouldBeGreaterThan(0)
				)
				.Generate()
				.SelectDocuments()
				.DismissalsAndReleases()
				.Select(DocumentType.DismissalMotionAndOrderCostsPaid)
				.Continue()
				.Generate()
				.ReturnToCase()
				.EditARandomCaseFee()
				.UiState("case fee Description is editable",
					x => x.TextBoxWithLabel("Description:").Element.Enabled.ShouldBeTrue(),
					x => x.TextBoxWithLabel("Description:").SetTo("foo")
				)
				.Save();
		}
		[Test][Retry(2)]
		public void Given_an_inactive_case_with_an_unpaid_case_fee__should_be_able_to_change_the_amount()
		{
			Start
				.WithANewSuit_click_Create_Case()
				.FillMinimalFields()
				.Save()
				.ReturnToCaseDetail()
				.NewCaseFee()
				.SetTypeTo(SuitCaseFeeType.CourtCosts)
				.Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.ReturnToCase()
				.NewDefendant().FillMinimalFields().Save()
				.BackToCase()
				.NewPlaintiff().AsMvbaClient().Save().Save()
				.ReturnToCase()
				.SelectDocuments()
				.NewCase()
				.Select(DocumentType.Petition)
				.Continue()
				.Generate()
				.SelectDocuments()
				.NewCase()
				.Select(DocumentType.Citation)
				.Continue()
				.UiState(
					x => x.Set("Signing Attorney: ").SelectAnyOptionExcept("Select"),
					x => x.CheckBoxesWithName("citationsFor").Count().ShouldBeGreaterThan(0)
				)
				.Generate()
				.SelectDocuments()
				.DismissalsAndReleases()
				.Select(DocumentType.DismissalMotionAndOrderCostsPaid)
				.Continue()
				.Generate()
				.ReturnToCase()
				.EditARandomCaseFee()
				.UiState("case fee amount is editable",
					x => x.TextBoxWithLabel("Amount:").Element.Enabled.ShouldBeTrue(),
					x => x.TextBoxWithLabel("Amount:").SetTo("121.5")
				)
				.Save();
		}
		[Test][Retry(2)]
		public void Given_an_inactive_case_with_an_unpaid_case_fee__should_be_able_to_change_the_type()
		{
			Start
				.WithANewSuit_click_Create_Case()
				.FillMinimalFields()
				.Save()
				.ReturnToCaseDetail()
				.NewCaseFee()
				.SetTypeTo(SuitCaseFeeType.CourtCosts)
				.Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.ReturnToCase()
				.NewDefendant().FillMinimalFields().Save()
				.BackToCase()
				.NewPlaintiff().AsMvbaClient().Save().Save()
				.ReturnToCase()
				.SelectDocuments()
				.NewCase()
				.Select(DocumentType.Petition)
				.Continue()
				.Generate()
				.SelectDocuments()
				.NewCase()
				.Select(DocumentType.Citation)
				.Continue()
				.UiState(
					x => x.Set("Signing Attorney: ").SelectAnyOptionExcept("Select"),
					x => x.CheckBoxesWithName("citationsFor").Count().ShouldBeGreaterThan(0)
				)
				.Generate()
				.SelectDocuments()
				.DismissalsAndReleases()
				.Select(DocumentType.DismissalMotionAndOrderCostsPaid)
				.Continue()
				.Generate()
				.ReturnToCase()
				.EditARandomCaseFee()
				.UiState("case fee type is editable",
					x => x.DropDownListWithLabel("Case Fee Type:").Element.Enabled.ShouldBeTrue(),
					x => x.DropDownListWithLabel("Case Fee Type:").SetTo("Liens")
				)
				.Save();
		}
	}
}