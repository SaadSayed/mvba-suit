using System;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using JetBrains.Annotations;

using OpenQA.Selenium;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class AccountsSearchPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public AccountsSearchPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public AccountsSearchPageWrapper AddComment(string date, string testComment)
		{
			this.UiState("add comment " + date + " " + testComment,
				x => Controls.AddComment(x).Click(),
				x =>
				{
					new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(1000)); // div is really slow to load
					x.WaitForPendingRequests();
					x.WaitUntil(y =>
					{
						var textBoxWithLabel = y.TextBoxWithLabel("Comment:");
						textBoxWithLabel.SetTo(testComment);
						return textBoxWithLabel.HasTextValue(testComment);
					});
				},
				x => x.ButtonWithId("btnSaveComment").ClickAndWaitForAngular(),
				x => x.get_success_message_angular("Comment was successfully added"),
				x => x.WaitUntil(y => y.DivWithId("addComment").IsVisible().IsFalse),
				x => x.WaitUntil(y => y.NavigationControlWithId("deleteComment_0").IsVisible().IsTrue)
			);
			return this;
		}

		public AccountsSearchPageWrapper CheckFirst()
		{
			this.UiState(
				x => x.CheckBoxesWithName("accounts").First().CheckIt()
			);
			return this;
		}

		public SuitCaseEditPageWrapper CreateCaseFromChecked_expect_success(SuitType suit)
		{
			this.UiState(
				x => Controls.CreateCaseFromSelection(x).Click(),
				x => x.ButtonWithId("btnCreateCase").ClickAndWaitForAngular()
			);
			return new SuitCaseEditPageWrapper(this);
		}

		public AccountsSearchPageWrapper AddToBatch(string batchName)
		{
			this.UiState(
				x => Controls.AddToBatch(x).Click(),
				x => x.WaitUntil(y => !(y.get_success_message_angular($"Account was added to your Batch: {batchName}") is null), errorMessage: "wait for success message")
			);
			return this;
		}

		public AccountsSearchPageWrapper DeleteComment(uint zeroBasedIndex)
		{
			this.UiState("delete comment " + zeroBasedIndex,
				x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests(),
				x => x.ButtonWithId("deleteComment_" + zeroBasedIndex).ClickAndWaitForAngular(),
				x =>
				{
					x.WaitUntil(y => y.DivWithId("deleteModal_deleteComment_0").IsVisible().IsTrue);
					x.DivWithId("deleteModal_deleteComment_0").Element.FindElement(By.Id("deleteModal_deleteComment_0_btnConfirm")).ClickAndWaitForAngular(x);
				},
				x => x.get_success_message_angular(DeletePropertyAccountHistoryCommentAngular.TheCommentWasDeletedMessage),
				x => Controls.ShowDeletedComments(x).IsVisible().ShouldBeTrue());
			return this;
		}

		public AccountsSearchPageWrapper Download_all_accounts_toExcel()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadToExcel_All, expectedPartialFileName:"Account Export").Click());
			return this;
		}

		public AccountsSearchPageWrapper Download_all_accounts_toWord()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadToWord_All, "AccountList.docx", y => Controls.NumberOfPropertyAccountsPopup.Download(y).Click()).Click());
			return this;
		}

		public AccountsSearchPageWrapper Download_DelinquentTaxStatement()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadDelinquentTaxStatement, expectedPartialFileName:"DelinquentTaxStatement").Click(120));
			return this;
		}

		public AccountsSearchPageWrapper Download_selected_accounts_toExcel()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadToExcel_Selected, expectedPartialFileName:"Account Export").Click());
			return this;
		}

		public AccountsSearchPageWrapper Download_selected_accounts_toWord()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadToWord_Selected, expectedPartialFileName:"AccountList.docx").Click());
			return this;
		}

		public AccountsSearchPageWrapper Download_Worksheet()
		{
			this.UiState("click to start download",
				x => new AngularDownloadWrapper(x, Controls.DownloadWorksheet, expectedPartialFileName:"Worksheet").Click());
			return this;
		}

		public AccountsSearchPageWrapper EditComment(uint zeroBasedIndex, string date, string testComment)
		{
			this.UiState("edit comment " + zeroBasedIndex,
				x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests(),
				x => x.ButtonWithId("editComment_" + zeroBasedIndex).ClickAndWaitForAngular(),
				x => x.WaitForPendingRequests(),
				x => x.WaitUntil(y=>y.InputWithLabel("Date:").IsVisible().IsTrue),
				x => x.InputWithLabel("Date:").SetTo(""), // work around bug
				x => x.InputWithLabel("Date:").SetTo(date),
				x => x.InputWithLabel("Comment:").SetTo(testComment),
				x => x.ButtonWithId("btnSaveComment").ClickAndWaitForAngular(),
				x => x.get_success_message_angular("Comment was successfully updated"),
				x => x.WaitUntil(y => y.NavigationControlWithId("editComment_0").IsVisible().IsTrue)
			);
			return this;
		}

		public AccountsSearchPageWrapper Generate()
		{
			const string text = "Generate";
			this.UiState("click: " + text,
				x => Controls.Generate(x).Click()
			);
			return this;
		}

		public AccountsSearchPageWrapper HideDeletedComments()
		{
			this.UiState("hide deleted comments",
				x =>
				{
					x.WaitUntil(y => y.ButtonWithText("Hide deleted comments").IsVisible().IsTrue, errorMessage:"wait for Hide deleted comments button to show");
					x.ButtonWithText("Hide deleted comments").ClickAndWaitForAngular();
					x.WaitUntil(y => y.ButtonWithText("Show deleted comments").IsVisible().IsTrue, errorMessage:"wait for Show deleted comments button to show");
				});
			return this;
		}

		public AccountsSearchPageWrapper Search()
		{
			this.UiState(
				x => Controls.Search(x).Click(TimeSpan.FromSeconds(60).Milliseconds),
                x=> x.WaitForPendingRequests(),
                x => x.WaitUntil(y => Controls.SelectAll(y).Exists().IsTrue, () => "wait for selectAll to exist"),
                x => x.WaitUntil(y => Controls.SelectAll(y).IsVisible().IsTrue, () => "wait for selectAll to be visible")
            );
			return this;
		}

		public AccountsSearchPageWrapper SelectAll()
		{
			this.UiState(
				x => x.WaitUntil(y => Controls.SelectAll(y).Exists().IsTrue, () => "wait for selectAll to exist"),
				x => x.WaitUntil(y => Controls.SelectAll(y).IsVisible().IsTrue, () => "wait for selectAll to be visible"),
				x => Controls.SelectAll(x).CheckIt()
			);
			return this;
		}

		public AccountsSearchPageWrapper SelectFirst()
		{
			this.UiState(x =>
            {
                x.WaitUntil(y => Controls.AccountList(y).Exists().IsTrue, () => "wait for accountList to exist");
                x.WaitUntil(y => Controls.AccountList(y).IsVisible().IsTrue, () => "wait for accountList to be visible");
				x.WaitUntil(y => Controls.AccountList(y).Rows().Any(), () => "wait for any accountList rows");
				x.CheckBoxesWithName("accounts").First().CheckIt();
			});
			return this;
		}

		public AccountsSearchPageWrapper SelectJurisdiction(string jurisdictionName)
		{
			this.UiState(
				x => Controls.Jurisdiction(x).Select(jurisdictionName)
			);
			return this;
		}

		public AccountsSearchPageWrapper CreateBatch(string batchName)
		{
            new MenuWrapper(this).Accounts().CreateBatch(batchName);
			return this;
		}

		public AccountsSearchPageWrapper Show_download_menu()
		{
			this.UiState(x => Controls.DownloadButton(x).Click());
			this.UiState(x => x.WaitUntil(y => Controls.DownloadToExcel_All(y).IsVisible().IsTrue || Controls.DownloadToExcel_Selected(y).IsVisible().IsTrue));
			return this;
		}

		public AccountsSearchPageWrapper ShowDeletedComments()
		{
			this.UiState("show deleted comments",
				x =>
				{
					x.WaitUntil(y => Controls.ShowDeletedComments(x).IsVisible().IsTrue, errorMessage:"wait for Show deleted comments button to show");
					Controls.ShowDeletedComments(x).ClickAndWait(y => Controls.HideDeletedComments(y).IsVisible().IsTrue);
					Controls.ShowDeletedComments(x).ShouldNotBeVisible();
					x.WaitUntil(y =>
					{
						var commentsTable = x.TableWithId("tblComments");
						try
						{
							commentsTable.Rows().First().ScrollToIt(50);
							// ReSharper disable once ReturnValueOfPureMethodIsNotUsed
							commentsTable.Footers().ToList();
						}
						catch
						{
							return false;
						}

						return true;
					});
				});
			return this;
		}

		public static class Controls
		{
			public static LinkThatOpensInNewTab AccountDetailsLink(IBrowserContext x, string enterprisePropertyAccountId)
			{
				return new LinkThatOpensInNewTab(x.LinkWithId("viewAccount_" + enterprisePropertyAccountId));
			}

			public static TableWrapper AccountList(IBrowserContext x)
			{
				return x.TableWithId("lstEnterprisePropertyAccounts");
			}

			public static TextBoxWrapper AccountNumber(IBrowserContext x)
			{
				return x.TextBoxWithLabel("Account Number:");
			}

			public static AngularNavigationControlWrapper Generate(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithText("Generate"));
			}
			public static AngularNavigationControlWrapper CreateCaseFromSelection(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("btnCreateCaseSelection"));
			}
			public static AngularNavigationControlWrapper ShowDeletedComments(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithText("Show deleted comments"));
			}
			public static AngularNavigationControlWrapper HideDeletedComments(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithText("Hide deleted comments"));
			}
			public static AngularNavigationControlWrapper DownloadButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnDownload"));
			}

			public static AngularNavigationControlWrapper DownloadDelinquentTaxStatement(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadDelinquentTaxStatement"));
			}

			public static AngularNavigationControlWrapper DownloadToExcel_All(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadAccountExport"));
			}

			public static AngularNavigationControlWrapper DownloadToExcel_Selected(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadSelectedAccountExport"));
			}

			public static AngularNavigationControlWrapper DownloadToWord_All(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadPropertyAccountDocument"));
			}

			public static AngularNavigationControlWrapper DownloadToWord_Selected(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadSelectedPropertyAccountDocument"));
			}

			public static AngularNavigationControlWrapper DownloadWorksheet(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadWorksheets"));
			}
			public static AngularNavigationControlWrapper AddComment(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("lnkAddComment"));
			}

			public static TextBoxWrapper GeoNumber(IBrowserContext x)
			{
				return x.TextBoxWithLabel("Geo Number:");
			}

			public static CheckBoxWrapper IncludeZeroDue(IBrowserContext x)
			{
				return x.CheckBoxWithLabel("Include accounts with $0 due");
			}

			public static DropDownListWrapper Jurisdiction(IBrowserContext x)
			{
				return x.DropDownListWithLabel("Jurisdiction:");
			}

			public static TextBoxWrapper Name(IBrowserContext x)
			{
				return x.TextBoxWithLabel("Name:");
			}

			public static SpanWrapper ResultsMessage(IBrowserContext x)
			{
				return x.SpanWithId("returnResultsMessage");
			}

			public static AngularNavigationControlWrapper Search(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("btnSearch"));
			}

			public static class NumberOfPropertyAccountsPopup
			{
				public static AngularNavigationControlWrapper Download(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnSetPropertyAccountCount"));
				}
			}

			public static SpanWrapper SearchResults(IBrowserContext x)
			{
				return x.SpanWithId("returnResultsMessage");
			}

			[Pure]
			public static CheckBoxWrapper SelectAll(IBrowserContext x)
			{
				return x.CheckBoxWithId("selectAll");
			}

            public static AngularNavigationControlWrapper AddToBatch(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnAddToBatch"));
            }
        }
	}
}