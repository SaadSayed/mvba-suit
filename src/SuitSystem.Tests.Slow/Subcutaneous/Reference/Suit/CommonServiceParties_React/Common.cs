using System;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonServiceParties_React
{
    public static class Common
    {
        public static void SetRequiredFields(CommonServicePartyReactModel model)
        {
            SubcutaneousListsControllerWrapper.GetCountries();
            var country = Country.UnitedStates;
            SubcutaneousListsControllerWrapper.GetStateListForCountry(country.Key);
            var servicePartyTypes = SubcutaneousListsControllerWrapper.GetServicePartyTypes();

            model.Description = Guid.NewGuid().ToString();
            var servicePartyType = ServicePartyType.GetFor(servicePartyTypes[new Random().Next(servicePartyTypes.Count)].Identifier);
            model.ServicePartyType = new KeyAndDescriptionReactModel(servicePartyType);
            model.ServiceAddress = new ReactGlobalAddressModelWithCounty
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                Country = new KeyAndDescriptionReactModel(Country.UnitedStates),
                State = new KeyAndDescriptionReactModel(State.Texas),
                CountyName = "Williamson",
                ZipCode = "78665",
                ZipPlus = "1212"
            };
        }
    }
}