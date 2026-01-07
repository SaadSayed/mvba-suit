using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousAttorneyLookupControllerWrapper
    {
        public static ListModel<AttorneyLookup2Model> SearchAnswerAndPartyAttorneys(FindSuitAttorneysByNameAndBarNumberAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AttorneyLookupController, ListModel<AttorneyLookup2Model>>(c => c.SearchAnswerAndPartyAttorneys(request));
            result.VerifySuccess();
            return result;
        }
    }
}