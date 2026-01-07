using FluentAssert;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Extensions
{
    public static class AngularUsAddressModelExtensions
    {
        public static AngularUsAddressModel ShouldBeEqualToAddress(this AngularUsAddressModel item, AngularUsAddressModel modelAddress)
        {
            item.CareOf.ShouldBeEqualTo(modelAddress.CareOf);
            item.Street.ShouldBeEqualTo(modelAddress.Street);
            item.City.ShouldBeEqualTo(modelAddress.City);
            item.State.SelectedValue?.Key.ShouldBeEqualTo(modelAddress.State.SelectedValue?.Key);
            item.ZipCode.ShouldBeEqualTo(modelAddress.ZipCode);
            item.ZipPlus.ShouldBeEqualTo(modelAddress.ZipPlus);
            return item;
        }
    }
}
