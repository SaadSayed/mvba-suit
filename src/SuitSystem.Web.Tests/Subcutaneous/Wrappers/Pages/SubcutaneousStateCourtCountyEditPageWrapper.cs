using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousStateCourtCountyEditPageWrapper
    {
        private readonly ConfigureStateCourtEFilingModel _model;

        public SubcutaneousStateCourtCountyEditPageWrapper(ConfigureStateCourtEFilingModel model)
        {
            _model = model;
        }

        public SubcutaneousStateCourtCaseConfigurationPageWrapper OpenCaseConfiguration() => new SubcutaneousStateCourtCaseConfigurationPageWrapper(_model);

        public SubcutaneousStateCourtListPageWrapper ReturnToStateCourtList() => new SubcutaneousStateCourtListPageWrapper();

    }
}