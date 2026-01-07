using System.Linq;

using FluentAssert;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.USAttorneys_React
{
    public static class Common
    {
        private static int _id = 1;
        public static void SetRequiredFields(USAttorneyReactModel model)
        {
            var state = State.Texas;

            CreateBankruptcyCourt(state);

            SubcutaneousListsControllerWrapper.GetCountries();
            var country = Country.UnitedStates;
            SubcutaneousListsControllerWrapper.GetStateListForCountry(country.Key);
            var districts = SubcutaneousListsControllerWrapper.GetBankruptcyCourtDistrictsForState(state.Key);
            districts.Values.Count.ShouldBeGreaterThan(0);
            var district = districts.Values.Last();
            model.CourtDistrict = new KeyAndDescriptionReactModel(district.Identifier, district.DisplayText);
            var divisions = SubcutaneousListsControllerWrapper.GetBankruptcyCourtDivisionsForStateAndDistrict(new GetBankruptcyCourtDivisionsForStateAndDistrictReact.Request
            {
                CourtDistrictKey = district.Identifier, StateKey = state.Key
            });
            divisions.Values.Count.ShouldBeGreaterThan(0);
            model.CourtDivision = divisions.Values.Any() ? divisions.Values.Last().Identifier : "";
            model.Address = new ReactUsAddressModelWithCounty
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(state),
                ZipCode = "78665",
                ZipPlus = "1212",
                CountyName = "Williamson"
            };
        }

        public static BankruptcyCourtModel CreateBankruptcyCourt(State state)
        {
            var bankruptcyCourtModel = new BankruptcyCourtModel();
            Bankruptcy.BankruptcyCourts.Common.SetRequiredFields(bankruptcyCourtModel);
            bankruptcyCourtModel.State = new KeyAndDescriptionReactModel(state);
            bankruptcyCourtModel.District = "District " + _id++;
            bankruptcyCourtModel.Division = "Division " + _id++;
            var permissionBefore = SubcutaneousControllerTools.CurrentUserHasPermissionToCall<Web.Controllers.BankruptcyCourtsController>(c => c.Create(null));
            if (!permissionBefore)
            {
                SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCourtsController>(c => c.Create(null));
            }
            var court = SubcutaneousBankruptcyCourtsControllerWrapper.Create(bankruptcyCourtModel); // implicit
            if (!permissionBefore)
            {
                SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyCourtsController>(c => c.Create(null));
            }

            return court;
        }
    }
}