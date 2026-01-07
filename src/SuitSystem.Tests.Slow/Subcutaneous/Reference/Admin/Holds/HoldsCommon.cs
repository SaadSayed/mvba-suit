using System;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Holds
{
    public static class HoldsCommon
    {
        public static void SetRequiredFields(HoldModel model)
        {
            model.Name = Guid.NewGuid().ToString();
        }
    }
}