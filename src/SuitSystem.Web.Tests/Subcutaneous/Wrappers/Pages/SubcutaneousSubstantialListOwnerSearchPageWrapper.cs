using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousSubstantialListOwnerSearchPageWrapper
    {
        private readonly SubstantialListRequestModel _model = SubcutaneousSubstantialListControllerWrapper.Index();

        public SubcutaneousSubstantialListOwnerSearchPageWrapper SelectJurisdiction(string name)
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction(contractSortName:name);
            _model.Jurisdiction.SelectedValue = new KeyValue(jurisdiction.Id, jurisdiction.Key);
            return this;
        }

        public SubcutaneousSubstantialListOwnerSearchResultPageWrapper Search()
        {
            var result = SubcutaneousSubstantialListControllerWrapper.SearchOwners(_model);
            return new SubcutaneousSubstantialListOwnerSearchResultPageWrapper(result);
        }
    }
}