using System;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Offices_React
{
    public static class Common
    {
        public static void SetRequiredFields(OfficeReactModel model)
        {
            model.Name = Guid.NewGuid().ToString();
            var officeOptions = SubcutaneousListsControllerWrapper.GetOfficeTypes();
            model.OfficeType = new KeyAndDescriptionReactModel(officeOptions.Values[new Random().Next(officeOptions.Values.Count)]);
        }
    }
}