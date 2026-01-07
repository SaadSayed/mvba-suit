using System;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_React
{
    public static class Common
    {
        private static int _id;
        public static void SetRequiredFields(UserReactModel model)
        {
            var lastName = "Jones" + _id++;
            model.LoginName = "Z" + lastName;
            model.FirstName = "Zaza";
            model.LastName = lastName;
            var officeOptions = SubcutaneousListsControllerWrapper.GetOffices();
            model.Office = officeOptions[new Random().Next(officeOptions.Count)];
        }

        public static void SetRequiredFieldsForAttorney(UserReactModel model)
        {
            model.IsAttorney = true;
            model.Email = model.LoginName + "@mvbalaw.com";
            model.SignatureName = Guid.NewGuid().ToString();
            model.Initials = Guid.NewGuid().ToString();
            model.BarNumber = Attorneys_React.Common.GetRandomBarNumber();
            model.Initials = Guid.NewGuid().ToString().Substring(0, 3);
            model.SignatureFontLetter = model.Initials.Substring(0, 1);

            var genderOptions = SubcutaneousListsControllerWrapper.GetGenders();
            model.Gender = genderOptions[new Random().Next(genderOptions.Count)];
        }

        public static void SetRequiredFieldsForLegalAssistant(UserReactModel model)
        {
            model.IsSuitLegalAssistant = true;
        }

    }
}