using System;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.LawOfficers_Angular
{
    public static class Common
    {
        private static int id = 1;
        public static void SetRequiredFields(LawOfficerAngularModel model)
        {
            model.Name = Guid.NewGuid().ToString();
            var county = Web.Tests.Subcutaneous.TestObjects.NewCounty;
            model.County = new DropDownListModel
            {
                SelectedValue = new KeyValue(county.Id, null)
            };
            model.LawOfficerType = new SemanticDropDownListModel
            {
                SelectedValue = new DropDownListItemModel(LawOfficerType.GetDefault().Key, null)
            };

            // not required but checked on Save
            model.PrecinctNumber = id++.ToString();
        }
    }
}