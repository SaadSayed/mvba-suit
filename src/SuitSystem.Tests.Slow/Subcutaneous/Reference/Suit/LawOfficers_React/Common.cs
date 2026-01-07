using System;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.LawOfficers_React
{
    public static class Common
    {
        private static int _id = 1;
        public static void SetRequiredFields(LawOfficerReactModel model)
        {
            model.Name = Guid.NewGuid().ToString();
            var county = Web.Tests.Subcutaneous.TestObjects.NewCounty;
            model.County = new KeyAndDescriptionReactModel(county);

            var lawOfficerTypes = SubcutaneousListsControllerWrapper.GetLawOfficerTypes();
            model.LawOfficerType = new KeyAndDescriptionReactModel(lawOfficerTypes[new Random().Next(lawOfficerTypes.Count)]);
            
            // not required but used in Create to check for uniqueness, if we don't set it here many tests fail the uniqueness check
            model.PrecinctNumber = _id++.ToString();
        }
    }
}