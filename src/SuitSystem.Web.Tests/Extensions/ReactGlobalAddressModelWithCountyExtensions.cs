using FluentAssert;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Extensions
{
    public static class ReactGlobalAddressModelWithCountyExtensions
    {
        public static ReactGlobalAddressModelWithCounty ShouldBeEqualToAddress(this ReactGlobalAddressModelWithCounty item, ReactGlobalAddressModelWithCounty modelAddress)
        {
            item.CareOf.ShouldBeEqualTo(modelAddress.CareOf);
            item.Street.ShouldBeEqualTo(modelAddress.Street);
            item.City.ShouldBeEqualTo(modelAddress.City);
            var expected = new KeyAndDescriptionReactModel(State.GetFor(modelAddress.State.Key));
            item.State.Key.ShouldBeEqualTo(expected.Key);
            item.State.Description.ShouldBeEqualTo(expected.Description);
            item.ZipCode.ShouldBeEqualTo(modelAddress.ZipCode);
            item.ZipPlus.ShouldBeEqualTo(modelAddress.ZipPlus);
            var country = Country.GetFor(modelAddress.Country.Key);
            if (country == Country.Other)
            {
                item.CountryName.ShouldNotBeNullOrEmpty();
            }
            else
            {
                item.CountryName.ShouldBeEqualTo("");
            }
            expected = new KeyAndDescriptionReactModel(country);
            item.Country.Key.ShouldBeEqualTo(expected.Key);
            item.Country.Description.ShouldBeEqualTo(expected.Description);
            item.PostalCode.ShouldBeEqualTo(modelAddress.PostalCode);
            item.CountyName.ShouldBeEqualTo(modelAddress.CountyName);
            if (country == Country.UnitedStates)
            {
                item.CountyName.ShouldNotBeNullOrEmpty();
            }
            return item;
        }
        public static ReactGlobalAddressModel ShouldBeEqualToAddress(this ReactGlobalAddressModel item, ReactGlobalAddressModel modelAddress)
        {
            item.CareOf.ShouldBeEqualTo(modelAddress.CareOf);
            item.Street.ShouldBeEqualTo(modelAddress.Street);
            item.City.ShouldBeEqualTo(modelAddress.City);
            var expected = new KeyAndDescriptionReactModel(State.GetFor(modelAddress.State.Key));
            item.State.Key.ShouldBeEqualTo(expected.Key);
            item.State.Description.ShouldBeEqualTo(expected.Description);
            item.ZipCode.ShouldBeEqualTo(modelAddress.ZipCode);
            item.ZipPlus.ShouldBeEqualTo(modelAddress.ZipPlus);
            var country = Country.GetFor(modelAddress.Country.Key);
            if (country == Country.Other)
            {
                item.CountryName.ShouldNotBeNullOrEmpty();
            }
            else
            {
                item.CountryName.ShouldBeEqualTo("");
            }
            expected = new KeyAndDescriptionReactModel(country);
            item.Country.Key.ShouldBeEqualTo(expected.Key);
            item.Country.Description.ShouldBeEqualTo(expected.Description);
            item.PostalCode.ShouldBeEqualTo(modelAddress.PostalCode);
            return item;
        }
    }
}