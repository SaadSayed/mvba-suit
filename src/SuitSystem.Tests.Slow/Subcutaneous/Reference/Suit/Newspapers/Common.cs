using System;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Newspapers
{
    public static class Common
    {
        public static void SetRequiredFields(NewspaperModel model)
        {
            model.Name = Guid.NewGuid().ToString();
            var county = Web.Tests.Subcutaneous.TestObjects.AnyCounty;
            model.County = new KeyAndDescriptionReactModel(county);
        }
    }
}