using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousStateCourtEditPageWrapper
    {
        private readonly StateCourtAngularModel _model;

        public SubcutaneousStateCourtEditPageWrapper(StateCourtAngularModel model)
        {
            _model = model;
        }

        public SubcutaneousStateCourtCountyEditPageWrapper EditCountyWithName(string countyName)
        {
            var county = TestObjects.GetOrCreateCounty(countyName); // ensure exists
            var stateCourt = IoCUtility.GetInstance<IMediator>().GetStateCourt(_model.Id);
            stateCourt.Counties.Add(county);
            county.Courts.Add(stateCourt);

            var model = SubcutaneousStateCourtsControllerWrapper.Configure(county.Id.ToString(), _model.Id.ToString());
            return new SubcutaneousStateCourtCountyEditPageWrapper(model);
        }
    }
}