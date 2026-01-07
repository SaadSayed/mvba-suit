using System;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Offices_Angular
{
    public static class Common
    {
        public static void SetRequiredFields(OfficeAngularModel model)
        {
            model.Name = Guid.NewGuid().ToString();
            model.OfficeType = new SemanticDropDownListModel
            {
                SelectedValue = GetOfficeTypesDropDownList.GetItem(OfficeType.Branch)
            };
        }
    }
}