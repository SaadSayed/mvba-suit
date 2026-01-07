using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousCountyCourtsEditPageWrapper
    {
        private readonly CountyModel _model;

        public SubcutaneousCountyCourtsEditPageWrapper(CountyModel model)
        {
            model.EFilingConfig.ConfigureCourts = true;
            _model = model;
        }

        public SubcutaneousCountyStateCourtsCaseConfigurationPageWrapper OpenCaseConfiguration() => new SubcutaneousCountyStateCourtsCaseConfigurationPageWrapper(_model);
    }
}