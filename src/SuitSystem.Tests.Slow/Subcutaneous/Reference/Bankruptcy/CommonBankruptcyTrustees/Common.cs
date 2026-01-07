using System;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonBankruptcyTrustees
{
    public static class Common
    {
        public static void SetRequiredFields(CommonBankruptcyTrusteeModel model)
        {
            model.Name = Guid.NewGuid().ToString();
        }
    }
}