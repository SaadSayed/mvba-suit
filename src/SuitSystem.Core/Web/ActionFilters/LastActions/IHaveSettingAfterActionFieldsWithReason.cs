using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.ActionFilters.LastActions
{

    public interface IHaveSettingAfterActionFieldsWithReason : IHaveSettingAfterActionFields
    {
        [CanBeNull, ValidationType(typeof(ReasonToRemoveCaseFromSetting))]
        string ReasonToRemoveCaseFromSetting { get; }
    }
}