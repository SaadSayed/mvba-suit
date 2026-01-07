using System.Linq;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Reference.JurisdictionDataLoadMappers
{
	[UsedImplicitly]
	public class JurisdictionDataloadCodeMappers
	{
		[TestFixture]
		public class JurisdictionDataloadCodeMapperTests : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				var repository = IoCUtility.GetInstance<IRavenDbRepository>();
				var service = IoCUtility.GetInstance<IRavenDbSaveService>();
				using (var session = repository.OpenSessionForQuery)
				{
					var codes = repository.Query<JurisdictionDataloadMappingCodes>(session).ToList();
					foreach (var code in codes)
					{
						service.Delete(code);
					}
				}
			}

			[Test][Retry(2)]
			public void JurisdictionDataloadCodeMapperSmokeTest()
			{
				Start
					.OnHomePage().Menu().Reference().Jurisdiction()
					.SelectJurisdiction("Anderson County")
					.UiState(
						x => x.NavigationControlWithId("edit_dataloadData").Click(),
						x => x.WaitForSpinnerToHide(),
						x => x.DropDownListWithLabel("Client Software:").SetTo("GDS")
					)
					.Save()
					.UiState(x =>
					{
						JurisdictionEditPageWrapper.Controls.JurisdictionMappingCodes(x).Click();
						var lastTab = x.Browser.WindowHandles.Last();
						x.Browser.Close();
						x.Browser.SwitchTo().Window(lastTab);
					})
					.UiState(x =>
					{ 
						x.WaitForSpinnerToHide();
						x.DropDownListWithId("mappingCode").SetTo(MappingCodeType.HoldMappingCode.Description);
						x.WaitForSpinnerToHide();
					}).UiState(x =>
					{
						x.NavigationControlWithId("lnkAddNew").ClickAndWaitForAngular();
						x.DropDownListWithId("newStringMatchType").SetTo("Contains");
						x.TextBoxWithId("newTheirCode").SetTo("TR");
						x.DropDownListWithId("newOurCode").SetTo("Other (Y)");
						x.TextBoxWithId("newComment").SetTo("New Comment");
						x.NavigationControlWithId("btnSave").ClickAndWaitForAngular();
						x.WaitForSpinnerToHide();
					}).UiState(x =>
					{
						x.NavigationControlWithId("btnEdit").ClickAndWaitForAngular();
						x.WaitForSpinnerToHide();
						x.TextBoxes().First(y => y.Name == "comment").SetTo("Edit Comment");
						x.NavigationControlWithId("btnUpdate").ClickAndWaitForAngular();
						x.WaitForSpinnerToHide();
					}).UiState(x =>
					{
						x.CheckBoxWithId("select_all_mappers").CheckIt();
						x.NavigationControlWithId("delete_checked").ClickAndWaitForAngular();
						x.WaitUntil(y => y.DivWithId("deleteModal_delete_checked").IsVisible().IsTrue);
						x.DivWithId("deleteModal_delete_checked").Element.FindElement(By.Id("deleteModal_delete_checked_btnConfirm")).ClickAndWaitForAngular(x);
						x.WaitForSpinnerToHide();
						x.get_success_message_angular("Successfully deleted the selected dataload mapping codes");
					});
			}
		}
	}
}