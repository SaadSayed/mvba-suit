using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHavePopulateOfficeFieldsAngular : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [NotNull]
        AngularPhoneModel PhoneNumber { get; }
        [CanBeNull]
        AngularPhoneModel FaxNumber { get; }
        [CanBeNull]
        AngularPhoneModel AlternatePhoneNumber { get; }
        [CanBeNull]
        FlatUsAddressModel MailingAddress { get; }
        [CanBeNull]
        FlatUsAddressModel ShippingAddress { get; }
        [CanBeNull, ValidationMapsToDomainObjectField(nameof(Office.OfficeComment))]
        string Comment { get; }
        [NotNull, ValidationType(typeof(OfficeType))]
        string OfficeTypeKey { get; }
    }
}