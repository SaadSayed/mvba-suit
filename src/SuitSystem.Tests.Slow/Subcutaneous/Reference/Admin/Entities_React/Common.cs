using System;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Entities_React
{
    public static class Common
    {
        public static void SetRequiredFields(EntityReactModel model)
        {
            model.ContractLongName = GetRandomContractLongName();
            model.EntityCode = GetRandomEntityCode();
            model.Jurisdiction = new KeyAndDescriptionReactModel(Web.Tests.Subcutaneous.TestObjects.AnyJurisdiction);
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