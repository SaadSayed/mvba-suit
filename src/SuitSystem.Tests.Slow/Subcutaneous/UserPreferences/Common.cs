using System;

using SuitSystem.Core.Web.Actions.Reference;

namespace SuitSystem.Tests.Slow.Subcutaneous.UserPreferences
{
    public static class Common
    {
        public static void SetRequiredFields(CreateUserPreference.Request model, string domainId)
        {
            model.DomainId = domainId;
            model.SettingIds = new []{Guid.NewGuid().ToString()};
            model.Type = "comment";
            model.Version = "1";
        }
    }
}
