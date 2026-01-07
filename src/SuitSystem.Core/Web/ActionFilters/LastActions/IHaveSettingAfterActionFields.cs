using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models;

namespace SuitSystem.Core.Web.ActionFilters.LastActions
{

    public interface IHaveSettingAfterActionFields
    {
        [NotNull, ValidationRequireNonEmpty, ValidationType(typeof(SettingCase)), ValidationFieldLabel("Setting Case")]
        IList<SettingIdAndStatusKey> SettingCases { get; }
        [NotNull, ValidationType(typeof(Setting))]
        string Id { get; }
    }
}