using SuitSystem.Core.Domain;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousAttorneyListPageWrapper
    {
        public SubcutaneousAttorneyEditPageWrapper EditAttorney(Attorney attorney, string expectedMessage = null)
        {
            return EditAttorney(attorney.Id, expectedMessage);
        }

        public SubcutaneousAttorneyEditPageWrapper EditAttorney(int id, string expectedMessage=null)
        {
            var attorneyModel = SubcutaneousAttorneysControllerWrapper.Edit(id.ToString(), expectedMessage);
            return new SubcutaneousAttorneyEditPageWrapper(attorneyModel);
        }
    }
}