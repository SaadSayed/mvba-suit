using System;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Entities_Angular
{
    public static class Common
    {
        public static void SetRequiredFields(EntityAngularModel model)
        {
            model.ContractLongName = GetRandomContractLongName();
            model.EntityCode = GetRandomEntityCode();
            model.Jurisdiction = new DropDownListModel
            {
                SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(Web.Tests.Subcutaneous.TestObjects.AnyJurisdiction)
            };
        }

        public static string GetRandomContractLongName()
        {
            var value = Guid.NewGuid().ToString();
            if (value.Length <= EntityMap.ContractLongNameMaxLength)
            {
                return value;
            }

            return value.Substring(0, EntityMap.ContractLongNameMaxLength);

        }

        public static string GetRandomEntityCode()
        {
            var value = Guid.NewGuid().ToString();
            if (value.Length <= EntityMap.EntityCodeMaxLength)
            {
                return value;
            }

            return value.Substring(0, EntityMap.EntityCodeMaxLength);

        }
    }
}