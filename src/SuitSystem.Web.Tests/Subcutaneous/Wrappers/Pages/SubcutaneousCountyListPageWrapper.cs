using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousCountyListPageWrapper
    {
        public SubcutaneousCountyEditPageWrapper EditCountyWithName(string countyName)
        {
            var county = TestObjects.GetOrCreateCounty(countyName); // ensure county exists

            var countyModel = SubcutaneousCountiesControllerWrapper.Edit(county.Id.ToString());
            return new SubcutaneousCountyEditPageWrapper(countyModel);
        }
    }
}