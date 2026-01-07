using System;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonClaimsAgents
{
    public static class Common
    {
        public static void SetRequiredFields(CommonClaimsAgentReactModel model)
        {
            model.AgentName = Guid.NewGuid().ToString();
        }
    }
}