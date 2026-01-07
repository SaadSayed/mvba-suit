using System;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Jurisdictions_React
{
    public static class Common
    {
        public static void SetRequiredFields(JurisdictionReactModel model)
        {
            var jurisdiction = TestObjects.AnyJurisdiction;

            model.County = new KeyAndDescriptionReactModel(jurisdiction.County);
            model.Key = "L"+new Random().Next(1000,9999).ToString().Substring(1);
            model.JurisdictionCode = model.Key;
            model.ContractLongName = model.Key+" "+Guid.NewGuid()+" LN";
            model.ContractSortName = model.Key + " " + Guid.NewGuid() + " SN";
            model.EntityType = new KeyAndDescriptionReactModel(jurisdiction.EntityType);
            model.NumberOfDaysToPostDateLetters = 0.ToString();
        }
    }
}