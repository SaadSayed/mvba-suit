using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousAddNewCaseModalWrapper
    {
        public SubcutaneousSuitCaseNewPageWrapper AddSuit_click_Create_Case()
        {
            var suitCaseEditModel = SubcutaneousCaseControllerWrapper.New(SuitType.Suit);
            return new SubcutaneousSuitCaseNewPageWrapper(suitCaseEditModel);
        }
    }
}