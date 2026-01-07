using System;
using System.Linq;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using FluentWebControls;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitCaseDetailPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public SuitCaseDetailPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public AnswerNewPageWrapper AddAnswer()
		{
			this.UiState(x => Controls.AddAnswer(x).Click(),
				x => x.WaitForSpinnerToHide());
			return new AnswerNewPageWrapper(this, this);
		}

		public SuitCaseDetailPageWrapper AddBankruptcy()
		{
			this.UiState(x => Controls.AddBankruptcy(x).Click(),
				x => x.InputWithId("bankruptcyNumber").SetTo("bn12312"),
				x => x.ButtonWithText("Add").ClickAndWaitForAngular(),
				x => x.get_success_message_angular("Successfully added Bankruptcy to the Case"));
			return this;
		}

		public SuitCaseDetailPageWrapper AddToActiveWorkingSet()
		{
			this.UiState(
				x => x.WaitForSpinnerToHide()   
			);

            this.UiState(
                x => Controls.AddToWorkingSet(x).Click()
            );

            this.UiState(
				x => x.WaitForSpinnerToHide(30),
				x => x.get_success_message_angular("Case was successfully added to your working set.")
			);
			return this;
		}

		public SuitCaseDetailPageWrapper AddToWorkingSet(string buttonTextWithout_Add_to, WorkingSetType type)
		{
			this.UiState(
				x => x.WaitForSpinnerToHide()
			);

            var buttonText = "Add to "+buttonTextWithout_Add_to+" ("+ type.Description+")";
            this.UiState(
                x => x.WaitUntil(y=> y.ButtonWithText(buttonText).Exists().IsTrue),
                x => x.ButtonWithText(buttonText).Click()
                );

            this.UiState(
			    x => x.WaitForSpinnerToHide(30),
			    x => x.get_success_message_angular("Case was successfully added to your working set.")
		    );
			return this;
		}

		public WorkingSetFromCaseNewModalWrapper CreateNewWorkingSet()
		{
			this.UiState(x => Controls.CreateWorkingSet(x).Click());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new WorkingSetFromCaseNewModalWrapper(this, this);
		}

		public SuitCaseEditPageWrapper Edit()
		{
			this.UiState(x => x.WaitForSpinnerToHide(30));
			this.UiState(x => Controls.EditCase(x).Click());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new SuitCaseEditPageWrapper(this);
		}

		public SuitDefendantEditPageWrapper EditARandomDefendant()
		{
			this.UiState(x =>
			{
				x.WaitForSpinnerToHide(60);
				var link = x.DivsWithClassName("defendants")
					.Select(y => y.Element.GetAttribute("data-link"))
					.ToArray().OrderBy(y => Guid.NewGuid())
					.First();
				x.NavigateTo(link);
				x.WaitForSpinnerToHide(60);
				x.is_on_Edit_page<Defendant>();
			});
			return new SuitDefendantEditPageWrapper(this, this);
		}

		public SuitCaseFeeEditPageWrapper EditARandomCaseFee()
		{
			this.UiState(x =>
			{
				x.WaitForSpinnerToHide();
				var link = x.DivsWithClassName("caseFee")
					.Select(y => y.Element.GetAttribute("data-link"))
					.ToArray().OrderBy(y => Guid.NewGuid())
					.First();
				x.NavigateTo(link);
				x.WaitForSpinnerToHide();
				x.is_on_Edit_page<CaseFee>();
			});
			return new SuitCaseFeeEditPageWrapper(this, this);
		}

		public SuitIntervenorEditPageWrapper EditARandomIntervenor()
		{
			this.UiState(x =>
			{
				x.WaitForSpinnerToHide();
				var link = x.DivsWithClassName("intervenor")
					.Select(y => y.Element.GetAttribute("data-link"))
					.OrderBy(y => Guid.NewGuid())
					.First();
				x.NavigateTo(link);
				x.WaitForSpinnerToHide();
				x.is_on_page_with_title("Edit Intervenor");
			});
			return new SuitIntervenorEditPageWrapper(this, this);
		}

		public SuitPlaintiffEditPageWrapper EditARandomPlaintiff()
		{
			this.UiState(x =>
			{
				x.WaitForSpinnerToHide();
				var link = x.DivsWithClassName("plaintiff")
					.Select(y => y.Element.GetAttribute("data-link"))
					.OrderBy(y => Guid.NewGuid())
					.First();
				x.NavigateTo(link);
				x.WaitForSpinnerToHide();
				x.is_on_page_with_title("Edit Plaintiff");
			});
			return new SuitPlaintiffEditPageWrapper(this, this);
		}

		public SuitTractEditPageWrapper EditARandomTract()
		{
			this.UiState(x =>
			{
				x.WaitForSpinnerToHide();
				var link = x.DivsWithClassName("tracts")
					.Select(y => y.Element.GetAttribute("data-link"))
					.OrderBy(y => Guid.NewGuid())
					.First();
				x.NavigateTo(link);
				x.WaitForSpinnerToHide();
				x.is_on_Edit_page<Tract>();
			});
			return new SuitTractEditPageWrapper(this, this);
		}

		public SuitDefendantEditPageWrapper EditDefendant(int zeroBasedIndex)
		{
			this.UiState(x =>
			{
				x.WaitForSpinnerToHide();
				var link = x.DivsWithClassName("defendants")
					.Select(y => y.Element.GetAttribute("data-link"))
					.ToArray()[zeroBasedIndex];
				x.NavigateTo(link);
				x.WaitForSpinnerToHide();
				x.is_on_Edit_page<Defendant>();
			});
			return new SuitDefendantEditPageWrapper(this, this);
		}

		public FileUploadPageWrapper Files()
		{
			this.UiState(x => x.NavigationControlWithText("Files").ClickAndWaitForAngular());
			return new FileUploadPageWrapper(this);
		}

		public static string GetLinkId(LinkData linkData)
		{
			return $"lnk{((ILinkData)linkData).Id}";
		}

		public MergeTractsPageWrapper MergeTracts()
		{
			this.UiState(x => Controls.MergeTracts(x).Click());
			return new MergeTractsPageWrapper(this);
		}

		public SuitCaseHistoryPageWrapper NavigateToCaseHistory()
		{
			this.UiState(
				x => x.DivWithId("main").ScrollToIt(),
				x => Controls.History(x).Click()
				);
			this.UiState(x => x.WaitForSpinnerToHide());
			return new SuitCaseHistoryPageWrapper(this, this);
		}

		public CaseSearchPageWrapper NavigateToCases()
		{
			Start.OnHomePage().Suits();
			return new CaseSearchPageWrapper(this);
		}

		public SuitCaseFeeNewPageWrapper NewCaseFee()
		{
			this.UiState(x => Controls.AddCaseFee(x).Click());
			return new SuitCaseFeeNewPageWrapper(this, this);
		}

		public SuitCoPlaintiffNewPageWrapper NewCoPlaintiff()
		{
			this.UiState(x => x.WaitUntil(y => Controls.AddCoPlaintiff(y).IsVisible().IsTrue));
			this.UiState(x => Controls.AddCoPlaintiff(x).Click(),
				x => x.WaitForSpinnerToHide());
			return new SuitCoPlaintiffNewPageWrapper(this, this);
		}

		public SuitDefendantNewPageWrapper NewDefendant()
		{
			this.UiState(x => Controls.AddDefendant(x).Click(),
				x => x.WaitForSpinnerToHide());
			return new SuitDefendantNewPageWrapper(this, this);
		}

		public SuitIntervenorNewPageWrapper NewIntervenor()
		{
			this.UiState(x => Controls.AddIntervenor(x).Click(),
				x => x.WaitForSpinnerToHide());
			return new SuitIntervenorNewPageWrapper(this, this);
		}

		public SuitPlaintiffNewPageWrapper NewPlaintiff()
		{
			this.UiState(x => Controls.AddPlaintiff(x).Click(),
				x => x.WaitForSpinnerToHide());
			return new SuitPlaintiffNewPageWrapper(this, this);
		}

		public SuitTractNewPageWrapper NewTract()
		{
			this.UiState(x => Controls.AddTract(x).Click());
			this.UiState(x => x.WaitForSpinnerToHide(60));
			return new SuitTractNewPageWrapper(this, this);
		}

		public BankruptcySearchModalWrapper OpenSearchBankruptcies()
		{
			this.UiState(x => Controls.SearchBankruptcies(x).Click());
			this.UiState(x => x.WaitUntil(y => y.DivWithId("searchBankruptcies").IsVisible().IsTrue));
			this.UiState(x => x.WaitForSpinnerToHide());
			return new BankruptcySearchModalWrapper(this);
		}

		public SuitCaseDetailPageWrapper RemoveBankruptcy()
		{
			this.UiState(x => Controls.RemoveBankruptcy(x).Click(),
				x => x.click_the__Confirm__button(),
				x => x.get_success_message_angular("Successfully removed Bankruptcy from the Suit Case."));
			return this;
		}
        
		public SelectCaseDocumentCategoryPageWrapper SelectDocuments()
		{
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState(x => Controls.SelectDocuments(x).Click());
			return new SelectCaseDocumentCategoryPageWrapper(this, this);
		}

		public SuitCaseDetailPageWrapper SetUrl(Action<string> action)
		{
			this.UiState(x => action(x.Browser.Url));
			return this;
		}

		public SuitCaseDetailPageWrapper DismissCheckedDefendants()
		{
			this.UiState(
				x => Controls.DeactivateDefendants(x).Click(),
				x => x.WaitForSpinnerToHide(),
				x => new YesNoModalWrapper(this, "modalDeactivateDefendants").ClickYes()
			);
			return this;
		}

		public SuitCaseDetailPageWrapper ReactivateCheckedDefendants()
		{
			this.UiState(
				x => Controls.ReactivateDefendants(x).Click(),
				x => x.WaitForSpinnerToHide(),
				x => new YesNoModalWrapper(this, "modalReactivateDefendants").ClickYes()
			);
			return this;
		}


		public SuitCaseDetailPageWrapper DeactivateCheckedTracts()
		{
			this.UiState(
				x => Controls.DeactivateTracts(x).Click(),
				x => x.WaitForSpinnerToHide(),
				x => new YesNoModalWrapper(this, "modalDeactivateTracts").ClickYes()
			);
			return this;
		}

		public SuitCaseDetailPageWrapper ReactivateCheckedTracts()
		{
			this.UiState(
				x => Controls.ReactivateTracts(x).Click(),
				x => x.WaitForSpinnerToHide(),
				x => new YesNoModalWrapper(this, "modalReactivateTracts").ClickYes()
			);
			return this;
		}

		public SuitCaseDetailPageWrapper ShowDismissedDefendants()
		{
			this.UiState(
				x => Controls.DismissedDefendants(x).ClickAndWaitForAngular(),
				x => x.WaitUntil(y => y.ListWithId("inActiveDefendants").IsVisible().IsTrue)
			);
			return this;
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper History(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkHistory"));
            }
            public static AngularNavigationControlWrapper AddAnswer(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Add Answer"));
            }
            public static AngularNavigationControlWrapper AddBankruptcy(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Add Bankruptcy"));
            }
            public static AngularNavigationControlWrapper AddToWorkingSet(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnAddToWorkingSet"));
            }
            public static AngularNavigationControlWrapper CreateWorkingSet(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnCreateWorkingSet"));
            }
            public static AngularNavigationControlWrapper EditCase(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("edit_case"));
            }
            public static AngularNavigationControlWrapper MergeTracts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkMergeTracts"));
            }
            public static AngularNavigationControlWrapper AddCaseFee(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAddcasefee"));
            }
            public static AngularNavigationControlWrapper AddCoPlaintiff(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkAddcoplaintiff"));
            }
            public static AngularNavigationControlWrapper AddDefendant(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAddDefendant"));
            }
            public static AngularNavigationControlWrapper AddIntervenor(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAddintervenor"));
            }
            public static AngularNavigationControlWrapper AddPlaintiff(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAddplaintiff"));
            }
            public static AngularNavigationControlWrapper AddTract(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAddTract"));
            }
            public static AngularNavigationControlWrapper SearchBankruptcies(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnModalSearchBankruptcies"));
            }
            public static AngularNavigationControlWrapper RemoveBankruptcy(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Remove Bankruptcy"));
            }
            public static AngularNavigationControlWrapper SelectDocuments(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Select Documents"));
            }
            public static AngularNavigationControlWrapper DeactivateDefendants(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("deactivateDefendants"));
            }
            public static AngularNavigationControlWrapper ReactivateDefendants(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("ReactivateDefendants"));
            }
            public static AngularNavigationControlWrapper DeactivateTracts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("deactivateTracts"));
            }
            public static AngularNavigationControlWrapper ReactivateTracts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("reactivateTracts"));
            }
            public static SpanWrapper DismissedDefendants(IBrowserContext x)
            {
                return x.SpanWithId("spanDismissedDefendants");
            }
            public static AngularNavigationControlWrapper EFile(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("E-File"));
            }
        }
	}
}