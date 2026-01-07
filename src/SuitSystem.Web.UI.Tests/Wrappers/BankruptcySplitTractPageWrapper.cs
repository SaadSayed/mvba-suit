using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class BankruptcySplitTractPageWrapper : BankruptcyCaseRelatedPageBase
    {
        public BankruptcySplitTractPageWrapper(BankruptcyCaseDetailsPageWrapper caseDetailsPageWrapper, IPageWrapper pageWrapper)
            : base(caseDetailsPageWrapper, pageWrapper)
        {
        }

        public class Controls
        {
            public static AngularNavigationControlWrapper SplitTract(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Split Tract"));
            }
        }
    }
}