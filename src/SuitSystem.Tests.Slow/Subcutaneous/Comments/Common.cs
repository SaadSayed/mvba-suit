using System;

using SuitSystem.Core.Web.Actions.Reference;

namespace SuitSystem.Tests.Slow.Subcutaneous.Comments
{
    public static class Common
    {
        public static void SetRequiredFields(CreateDomainEntityComment.Request model, string domainId)
        {
            model.DomainId = domainId;
            model.Text = Guid.NewGuid().ToString();
            model.Type = "comment";
            model.Version = "1";
        }
    }
}
