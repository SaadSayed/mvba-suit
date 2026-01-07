using System;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Clerks
{
    public static class Common
    {
        public static void SetRequiredFields(CreateClerk.Request model)
        {
            model.Name = Guid.NewGuid().ToString();
            var county = Web.Tests.Subcutaneous.TestObjects.NewCounty;
            model.CountyKey = county.Key;
            model.ClerkTypeKey = ClerkType.DistrictClerk.Key;
            model.CourtesyTitleTypeKey = CourtesyTitleType.Mr.Key;
        }
    }
}