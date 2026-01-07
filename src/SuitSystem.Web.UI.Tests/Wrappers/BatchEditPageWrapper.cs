using System;
using System.Threading;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using JetBrains.Annotations;

using OpenQA.Selenium;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BatchEditPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public BatchEditPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public EnterprisePropertySearchModalWrapper AddFromEnterpriseSearch()
		{
			this.UiState(
				x => x.WaitUntil(y => Controls.SearchPropertyAccountsButton(y).Exists().IsTrue, errorMessage:"wait for search button to exist")
            );
            this.UiState(
                x => x.WaitUntil(y => Controls.SearchPropertyAccountsButton(y).IsVisible().IsTrue, errorMessage: "wait for search button to be visible")
            );
            this.UiState(
                x => x.WaitUntil(y => Controls.SearchPropertyAccountsButton(y).IsEnabled().IsTrue, errorMessage: "wait for search button to be enabled")
            );
			this.UiState(
				x => x.WaitUntil(y =>
                {
                    Controls.SearchPropertyAccountsButton(x).Click();
                    new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1));
                    return Controls.SearchEnterprisePropertyAccountsModal.SearchPropertyAccountsDiv(y).IsVisible().IsTrue;
                }, errorMessage:"wait for search dialog to show")
            );
			return new EnterprisePropertySearchModalWrapper(this);
		}

		public SuitCaseEditPageWrapper CreateCase(SuitType suitType)
		{
			this.UiState(
				x => Controls.SelectAll(x).CheckIt(),
				x => Controls.CreateCaseFromSelectedButton(x).Click(),
				x => Controls.CreateCaseModal.SuitTypeRadio(x, suitType.Key).SelectIt(),
				x => Controls.CreateCaseModal.CreateCase(x).ClickAndWaitForAngular()
			);
			return new SuitCaseEditPageWrapper(this);
		}

		public BatchEditPageWrapper DeleteSelectedPropertyAccounts()
		{
			this.UiState(
				x => Controls.DeleteButton(x).Click(),
				x => Controls.DeleteModal.ConfirmButton(x).Click(),
				x => x.is_on_page_with_title("Edit Batch"),
				x => x.get_success_message_angular("Property Account was deleted!")
			);
			return this;
		}

		public BatchEditPageWrapper Download_DelinquentTaxStatement()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadDelinquentTaxStatement, expectedPartialFileName:"DelinquentTaxStatement").Click(120));
			return this;
		}

		public BatchEditPageWrapper Download_toExcel()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadToExcel_All, expectedPartialFileName:"Account Export").Click());
			return this;
		}

		public BatchEditPageWrapper Download_toWord()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadToWord_All, expectedPartialFileName:"BatchAccountList.docx").Click());
			return this;
		}

		public BatchEditPageWrapper Download_Worksheet()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadWorksheet, expectedPartialFileName:"Worksheet").Click());
			return this;
		}

		public BatchListPageWrapper ReturnToBatches()
		{
			this.UiState(x => Controls.BatchesBreadcrumb(x).Click());
			this.UiState(x => x.WaitForPendingRequests(15000));
			this.UiState(x => x.is_on_List_page("Batches"));
			return new BatchListPageWrapper(this);
		}

		public BatchEditPageWrapper SelectAll()
		{
			this.UiState(
				x => x.WaitUntil(y => Controls.SelectAll(y).Exists().IsTrue),
				x => Controls.SelectAll(x).CheckIt()
			);
			return this;
		}

		public BatchEditPageWrapper Show_download_menu()
		{
			this.UiState(x => Controls.DownloadButton(x).Click());
			this.UiState(x => x.WaitUntil(y => Controls.DownloadToWord_All(y).IsVisible().IsTrue));
			return this;
		}

		public static class Controls
		{
			public static ListWrapper AccountList(IBrowserContext x)
			{
				return x.ListWithId("lstEnterprisePropertyAccounts");
			}
			public static TableWrapper AccountTable(IBrowserContext x)
			{
				return x.TableWithId("lstEnterprisePropertyAccounts");
			}

			[Pure]
			public static AngularNavigationControlWrapper AssignButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("btnAssignBatchTo"));
			}

			[Pure]
			public static AngularNavigationControlWrapper BatchesBreadcrumb(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.LinkWithId("lnkLevel1")); // Batches
			}

			[Pure]
			public static AngularNavigationControlWrapper CreateCaseFromSelectedButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnCreateCaseSelection"));
			}

			[Pure]
			public static AngularNavigationControlWrapper DeleteButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnDeleteAccounts"));
			}

			public static TextBoxAndLabelWrapper Description(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, "Description:");
			}

			[Pure]
			public static AngularNavigationControlWrapper DownloadBatchLink(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkDownloadBatch"));
			}

			[Pure]
			public static AngularNavigationControlWrapper DownloadButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnDownload"));
			}

			public static AngularNavigationControlWrapper DownloadDelinquentTaxStatement(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkDownloadDelinquentTaxStatement"));
			}

			[Pure]
			public static AngularNavigationControlWrapper DownloadToExcel_All(IBrowserContext x)
			{
				var downloadToWordAll = x.NavigationControlWithId("lnkDownloadToExcel");
				return new AngularNavigationControlWrapper(downloadToWordAll);
			}

			[Pure]
			public static AngularNavigationControlWrapper DownloadToWord_All(IBrowserContext x)
			{
				var downloadToWordAll = x.NavigationControlWithId("lnkDownloadToWord");
				return new AngularNavigationControlWrapper(downloadToWordAll);
			}

			public static AngularNavigationControlWrapper DownloadWorksheet(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkDownloadWorksheet"));
			}

			[Pure]
			public static AngularNavigationControlWrapper EditBatchData(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("edit_batchData"));
			}

			public static TextBoxAndLabelWrapper Name(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, "Name:");
			}

			[Pure]
			public static AngularNavigationControlWrapper SaveBatchData(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("save_batchData"));
			}

			[Pure]
			public static AngularNavigationControlWrapper CreateBatchData(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("btnCreateBatch"));
			}

			[Pure]
			public static AngularNavigationControlWrapper SearchPropertyAccountsButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnSearchPropertyAccounts"));
			}

			[Pure]
			public static SelectAllCheckBoxWrapper SelectAll(IBrowserContext x)
			{
				return new SelectAllCheckBoxWrapper("selectAll_property_accounts", x);
			}

            public static AngularNavigationControlWrapper AddToBatch(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnAddToBatch"));
            }

			public static class AssignPopup
			{
				[Pure]
				// ReSharper disable once MemberHidesStaticFromOuterClass
				public static AngularNavigationControlWrapper AssignButton(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("btnAssign"));
				}

				[Pure]
				public static DropDownListAndLabelWrapper AssignTo(IBrowserContext x)
				{
					return new DropDownListAndLabelWrapper(x, "Assign Batch To:");
				}

				[Pure]
				public static TextBoxAndLabelWrapper Comment(IBrowserContext x)
				{
					return new TextBoxAndLabelWrapper(x, "Comment:");
				}
			}

			public static class CreateCaseModal
			{
				[Pure]
				public static DivWrapper Div(IBrowserContext x)
				{
					return x.DivWithId("selectSuitType");
				}
				[Pure]
				public static RadioOptionWrapper SuitTypeRadio(IBrowserContext x, string suitType)
				{
					var radioOptionWithId = x.RadioOptionWithId("fromBatch_suitType_" + suitType);
					return radioOptionWithId;
				}
				[Pure]
				public static INavigationControl CreateCase(IBrowserContext x)
				{
                    return new ButtonWrapper(new RemoteWebElementWrapper(() => Div(x).Element.FindElement(By.Id("btnCreateCase")), x.Browser), "Create Case button on select-suit-type modal", x);
					// var navigationControl = x.NavigationControlWithId("btnCreateCase");
					// return navigationControl;
				}
			}

			public static class DeleteModal
			{
				[Pure]
				public static AngularNavigationControlWrapper ConfirmButton(IBrowserContext x)
                {
                    var navigationControl = new ButtonWrapper(new RemoteWebElementWrapper(() => x.DivWithId("deleteModal_btnDeleteAccounts").Element.FindElement(By.Id("deleteModal_btnDeleteAccounts_btnConfirm")), x.Browser), "Confirm button in delete modal", x);
                    return new AngularNavigationControlWrapper(navigationControl);
                }
			}

			public static class SearchEnterprisePropertyAccountsModal
			{
				[Pure]
				public static DivWrapper SearchPropertyAccountsDiv(IBrowserContext x)
				{
					return x.DivWithId("searchPropertyAccounts");
				}
			}
		}
	}
}