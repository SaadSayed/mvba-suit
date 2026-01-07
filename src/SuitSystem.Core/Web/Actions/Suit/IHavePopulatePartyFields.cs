using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{
    public interface IHavePopulatePartyFields : IAmValidatable
    {
        [NotNull]
        // [ValidationType(typeof(ClientType))] except there's a special case
        DropDownListRequestModelHavingSelectedValueWithKey MvbaClient { get; }
        [CanBeNull, ValidationMapsToDomainObjectField(nameof(Name), true)] // depends on MvbaClient selection
        string Name { get; set; } // set b/c may be updated in Populate
        [CanBeNull]
        AttorneyAngularModel Attorney { get; }
        [NotNull, ValidationType(typeof(SuitCaseEntityType))]
        RadioButtonListRequestModelHavingSelectedKey PartyType { get; }
        bool InterventionWasFiled { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string InterventionDate { get; }
    }
}