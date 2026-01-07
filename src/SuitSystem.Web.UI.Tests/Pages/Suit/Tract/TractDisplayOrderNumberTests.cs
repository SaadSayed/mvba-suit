using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Tract
{
	[UsedImplicitly]
	public class TractDisplayOrderNumberTests
	{
		[TestFixture]
		public class When_a_tract_is_added : BaseBrowserTestWithoutIsAdminPermission
		{
			[Test][Retry(2)]
			public void After_a_different_tract_is_disabled__should_update_all_tract_display_order_numbers()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewTract().UiState(x => x.Set("Account Number: ").SetTo("first")).Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToCase()
					.NewTract().UiState(x => x.Set("Account Number: ").SetTo("second")).Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToCase()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.SelectDocuments().NewCase()
					.Select(DocumentType.Petition)
					.Continue()
					.Generate()
					.ReturnToCase()
					.Edit()
					.UiState(
						x => x.TextBoxWithLabel("Cause Number:").SetTo("C1234"),
						x => x.DropDownListWithLabel("Court Number:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Date Filed:").SetTo(DateTime.Now.AddDays(-8).Date.ToShortDateString())
					)
					.Save()
					.EditARandomTract()
					.Deactivate()
					.ReturnToCase()
					.NewTract().UiState(x => x.Set("Account Number: ").SetTo("third")).Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToCase()
					.MergeTracts()
					.UiState(
						x =>
						{
							x.WaitForSpinnerToHide();
							var spanWrappers = x.SpansWithClassName("tractNumbers").Select(y => y.Text()).ToList();
							spanWrappers.Count.ShouldBeEqualTo(2);
							spanWrappers[0].ShouldBeEqualTo("1");
							spanWrappers[1].ShouldBeEqualTo("2");
						});
			}
		}
	}
}