using FluentAssert;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Extensions
{
    public static class OfficeReactModelExtensions
    {
        public static OfficeReactModel ShouldBeEqualToOffice(this OfficeReactModel item, Office office)
        {
            item.ShouldNotBeNull();
            item.AlternatePhoneNumber.ShouldBeEqualToPhone(office.AlternatePhoneNumber);
            item.PhoneNumber.ShouldBeEqualToPhone(office.PhoneNumber);
            item.FaxNumber.ShouldBeEqualToPhone(office.FaxPhoneNumber);
            item.MailingAddress.ShouldBeEqualToAddress(office.MailingAddress);
            item.ShippingAddress.ShouldBeEqualToAddress(office.ShippingAddress);
            item.Name.ShouldBeEqualTo(office.Name);

            var officeTypeExpected = new KeyAndDescriptionReactModel(office.OfficeType);
            item.OfficeType.Key.ShouldBeEqualTo(officeTypeExpected.Key);
            item.OfficeType.Description.ShouldBeEqualTo(officeTypeExpected.Description);

            item.Key.ShouldBeEqualTo(office.Key);
            item.Id.ShouldBeEqualTo(office.Id.ToString());

            return item;
        }
    }
}