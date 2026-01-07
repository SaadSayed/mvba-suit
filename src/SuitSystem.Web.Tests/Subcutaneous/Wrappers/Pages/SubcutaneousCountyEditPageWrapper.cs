using System;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousCountyEditPageWrapper
    {
        private readonly CountyModel _model;

        public SubcutaneousCountyEditPageWrapper(CountyModel model)
        {
            _model = model;
        }

        public SubcutaneousCountyCaseConfigurationPageWrapper OpenCaseConfiguration()
        {
            _model.EFilingConfig = SubcutaneousCountiesControllerWrapper.EditEFilingConfig(_model.Id.ToString());
            return new SubcutaneousCountyCaseConfigurationPageWrapper(_model);
        }

        public SubcutaneousCountyPartyConfigurationPageWrapper OpenPartyConfiguration() => new SubcutaneousCountyPartyConfigurationPageWrapper(_model);
        public SubcutaneousCountyFilingConfigurationPageWrapper OpenFilingConfiguration() => new SubcutaneousCountyFilingConfigurationPageWrapper(_model);

        public SubcutaneousCountyListPageWrapper ReturnToCountyList() => new SubcutaneousCountyListPageWrapper();

        public SubcutaneousCountyCourtsEditPageWrapper ConfigureCourts() => new SubcutaneousCountyCourtsEditPageWrapper(_model);

        public SubcutaneousCountyEditPageWrapper Do(params Action<CountyModel>[] actions)
        {
            foreach (var action in actions)
            {
                action(_model);
            }

            return this;
        }
    }
}