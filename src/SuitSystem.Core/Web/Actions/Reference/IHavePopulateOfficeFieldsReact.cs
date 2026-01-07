using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateOfficeFieldsReact : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [NotNull]
        RequestPhoneModel PhoneNumber { get; }
        [CanBeNull]
        RequestPhoneModel FaxNumber { get; }
        [CanBeNull]
        RequestPhoneModel AlternatePhoneNumber { get; }
        [CanBeNull]
        RequestUsAddressModel MailingAddress { get; }
        [CanBeNull]
        RequestUsAddressModel ShippingAddress { get; }
        [CanBeNull, ValidationMapsToDomainObjectField(nameof(Office.OfficeComment))]
        string Comment { get; }
        [NotNull, ValidationType(typeof(OfficeType))]
        string OfficeTypeKey { get; }
    }
}