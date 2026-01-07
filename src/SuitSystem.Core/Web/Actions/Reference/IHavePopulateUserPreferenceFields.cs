using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateUserPreferenceFields : IAmValidatable
    {
        [NotNull]
        IList<string> SettingIds { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string Type { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string Version { get; set; }
    }
}