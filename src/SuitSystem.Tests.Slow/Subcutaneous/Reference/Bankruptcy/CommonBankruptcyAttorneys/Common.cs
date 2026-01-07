using System;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonBankruptcyAttorneys
{
    public static class Common
    {
        public static void SetRequiredFields(CommonBankruptcyAttorneyModel model)
        {
            model.Name = Guid.NewGuid().ToString();
        }
    }
}