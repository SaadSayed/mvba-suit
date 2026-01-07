using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateNewspaperFields : IAmValidatable
    {
        [NotNull]
        string County { get; }
        [NotNull]
        string Name { get; }
        [CanBeNull]
        RequestUsAddressModel Address { get; }
        [CanBeNull]
        RequestPhoneModel Fax { get; }
        [CanBeNull]
        RequestPhoneModel Phone { get; }
        [CanBeNull]
        string Comment { get; }
        [CanBeNull]
        string ContactName { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string Email { get; }
        [CanBeNull]
        string PublicationDay { get; }
    }
}