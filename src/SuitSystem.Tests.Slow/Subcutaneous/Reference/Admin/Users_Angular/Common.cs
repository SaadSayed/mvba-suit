using System;

using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_Angular
{
    public static class Common
    {
        public static void SetRequiredFields(UserAngularModel model)
        {
            var office =Web.Tests.Subcutaneous.TestObjects.AnyOffice;
            model.FirstName = Guid.NewGuid().ToString();
            model.LastName = Guid.NewGuid().ToString();
            model.LoginName = Guid.NewGuid().ToString();
            model.Office = new DropDownListModel
            {
                SelectedValue = GetOfficesDropDownList.GetItem(office)
            };
        }
    }
}