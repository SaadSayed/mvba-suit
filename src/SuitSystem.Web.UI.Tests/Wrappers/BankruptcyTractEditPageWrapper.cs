using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyTractEditPageWrapper : BankruptcyCaseRelatedPageBase
	{
		public BankruptcyTractEditPageWrapper(BankruptcyCaseDetailsPageWrapper caseDetailsPageWrapper, IPageWrapper pageWrapper)
			: base(caseDetailsPageWrapper, pageWrapper)
		{
		}

		public BankruptcyTractPropertyAccountNewPageWrapper AddNew_PropertyAccount()
		{
			this.UiState(
                x => Controls.AddBankruptcyPropertyAccount(x).Click(),
                x=> x.WaitForPendingRequests(),
                x=>x.WaitUntil(y=> BankruptcyTractPropertyAccountNewPageWrapper.Controls.PropertyType(y).Exists().IsTrue),
                x=>x.WaitUntil(y=> BankruptcyTractPropertyAccountNewPageWrapper.Controls.PropertyType(y).Rendered));
			return new BankruptcyTractPropertyAccountNewPageWrapper(CaseDetailsPageWrapper, this)
				.PopulateRequiredFields();
		}

        public BankruptcySplitTractPageWrapper SplitTract()
        {
            this.UiState(x => Controls.SplitTract(((IPageWrapper)this).BrowserContext).Click());
            this.UiState(x => x.WaitUntil(y=>y.CheckBoxesWithName("propertyAccountIds").Any()));
            return new BankruptcySplitTractPageWrapper(CaseDetailsPageWrapper, this);
        }

        public class Controls
        {
            public static AngularNavigationControlWrapper AddBankruptcyPropertyAccount(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAddBankruptcyPropertyAccount"));
            }
            public static AngularNavigationControlWrapper SplitTract(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkSplitTract"));
            }
            public static AngularNavigationControlWrapper ViewAccountDetails(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkViewAccountDetails"));
            }
        }
	}
}