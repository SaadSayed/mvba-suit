using System.Linq;

using FluentAssert;

using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousStateCourtListPageWrapper
    {
        public SubcutaneousStateCourtEditPageWrapper EditStateCourtWithName(string description)
        {
            var stateCourt = TestObjects.GetOrCreateStateCourt(description); // ensure exists

            var list = SubcutaneousStateCourtsControllerWrapper.List();
            var match = list.Items.First(x => x.CourtDescription == description);
            match.ShouldNotBeNull();
            var model = SubcutaneousStateCourtsControllerWrapper.Edit(stateCourt.Id.ToString());
            return new SubcutaneousStateCourtEditPageWrapper(model);
        }
    }
}