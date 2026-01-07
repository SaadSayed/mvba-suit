using System;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Attorneys_Angular
{
    public static class Common
    {
        public static void SetRequiredFields(UserAngularModel model)
        {
            var office = Web.Tests.Subcutaneous.TestObjects.AnyOffice;
            model.FirstName = Guid.NewGuid().ToString();
            model.LastName = Guid.NewGuid().ToString();
            model.LoginName = Guid.NewGuid().ToString();
            model.Office = new DropDownListModel
            {
                SelectedValue = GetOfficesDropDownList.GetItem(office)
            };

        }

        public static string GetRandomBarNumber()
        {
            return new Random().Next(10000000, 99999999).ToString();
        }

        public static void SetRequiredAttorneyFields(UserAngularModel model)
        {
            model.IsAttorney = true;
            model.BarNumber = GetRandomBarNumber();
            model.SignatureName = "the real Bob";
            model.Email = Guid.NewGuid() + "@mvbalaw.com";
            model.Initials = Guid.NewGuid().ToString().Substring(0, 3);
            model.SignatureFontLetter = model.Initials.Substring(0, 1);
            model.Gender = new SemanticDropDownListModel
            {
                SelectedValue = GetGenderDropDownList.GetItem(Gender.Male)
            };
        }

    }
}