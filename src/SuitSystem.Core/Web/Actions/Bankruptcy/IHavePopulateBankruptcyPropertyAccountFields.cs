using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{

    public interface IHavePopulateBankruptcyPropertyAccountFields : IAmValidatable
    {
        [NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey), ValidationReplaceEmptyStringWithNull, ValidationIsNotPrimaryKeyForThisRequest]
        string JurisdictionKey { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string AccountNumber { get; set; }
        [CanBeNull]
        string GeoNumber { get; set; }
        [CanBeNull, ValidationType(typeof(PropertyAccountType)), ValidationReplaceEmptyStringWithNull]
        string PropertyTypeKey { get; set; }
    }
}