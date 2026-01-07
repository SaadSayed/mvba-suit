using FluentAssert;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Extensions
{
    public static class ReactUsAddressModelExtensions
    {
        public static ReactUsAddressModel ShouldBeEqualToAddress(this ReactUsAddressModel item, AngularUsAddressModel modelAddress)
        {
            item.CareOf.ShouldBeEqualTo(modelAddress.CareOf);
            item.Street.ShouldBeEqualTo(modelAddress.Street);
            item.City.ShouldBeEqualTo(modelAddress.City);
            item.State.Key.ShouldBeEqualTo(modelAddress.State?.SelectedValue?.Key);
            item.State.Description.ShouldBeEqualTo(State.GetFor(modelAddress.State?.SelectedValue?.Key).Description);
            item.ZipCode.ShouldBeEqualTo(modelAddress.ZipCode);
            item.ZipPlus.ShouldBeEqualTo(modelAddress.ZipPlus);
            return item;
        }
        public static ReactUsAddressModel ShouldBeEqualToAddress(this ReactUsAddressModel item, ReactUsAddressModel modelAddress)
        {
            item.CareOf.ShouldBeEqualTo(modelAddress.CareOf);
            item.Street.ShouldBeEqualTo(modelAddress.Street);
            item.City.ShouldBeEqualTo(modelAddress.City);
            item.State.Key.ShouldBeEqualTo(modelAddress.State.Key);
            item.State.Description.ShouldBeEqualTo(modelAddress.State.Description);
            item.ZipCode.ShouldBeEqualTo(modelAddress.ZipCode);
            item.ZipPlus.ShouldBeEqualTo(modelAddress.ZipPlus);
            return item;
        }

        public static ReactUsAddressModel ShouldBeEqualToAddress(this ReactUsAddressModel item, RequestUsAddressModel modelAddress)
        {
            item.CareOf.ShouldBeEqualTo(modelAddress.CareOf);
            item.Street.ShouldBeEqualTo(modelAddress.Street);
            item.City.ShouldBeEqualTo(modelAddress.City);
            item.State.Key.ShouldBeEqualTo(modelAddress.StateKey);
            item.ZipCode.ShouldBeEqualTo(modelAddress.ZipCode);
            item.ZipPlus.ShouldBeEqualTo(modelAddress.ZipPlus);
            return item;
        }

        public static ReactUsAddressModel ShouldBeEqualToAddress(this ReactUsAddressModel item, SuitSystem.Core.Common.Messaging.SuitSystem.Messages.Address modelAddress)
        {
            item.CareOf.ShouldBeEqualTo(modelAddress.CareOf ?? "");
            item.Street.ShouldBeEqualTo(modelAddress.Street ?? "");
            item.City.ShouldBeEqualTo(modelAddress.City ?? "");
            item.State.Key.ShouldBeEqualTo(modelAddress.State ?? "");
            item.ZipCode.ShouldBeEqualTo(modelAddress.ZipCode ?? "");
            item.ZipPlus.ShouldBeEqualTo(modelAddress.ZipPlus ?? "");
            return item;
        }

        public static ReactUsAddressModel ShouldBeEqualToAddress(this ReactUsAddressModel item, Address address)
        {
            item.CareOf.ShouldBeEqualTo(address.CareOf ?? "");
            item.Street.ShouldBeEqualTo(address.Street ?? "");
            item.City.ShouldBeEqualTo(address.City ?? "");
            item.State.Key.ShouldBeEqualTo(address.State?.Key ?? "");
            item.State.Description.ShouldBeEqualTo(address.State?.Description ?? "");
            item.ZipCode.ShouldBeEqualTo(address.ZipCode ?? "");
            item.ZipPlus.ShouldBeEqualTo(address.ZipPlus ?? "");
            return item;
        }
    }
}