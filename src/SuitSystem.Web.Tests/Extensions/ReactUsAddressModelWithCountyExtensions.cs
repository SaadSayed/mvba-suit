using FluentAssert;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Extensions
{
    public static class ReactUsAddressModelWithCountyExtensions
    {
        public static ReactUsAddressModelWithCounty ShouldBeEqualToAddress(this ReactUsAddressModelWithCounty item, ReactUsAddressModelWithCounty modelAddress)
        {
            item.CareOf.ShouldBeEqualTo(modelAddress.CareOf);
            item.Street.ShouldBeEqualTo(modelAddress.Street);
            item.City.ShouldBeEqualTo(modelAddress.City);
            var expected = new KeyAndDescriptionReactModel(State.GetFor(modelAddress.State.Key));
            item.State.Key.ShouldBeEqualTo(expected.Key);
            item.State.Description.ShouldBeEqualTo(expected.Description);
            item.ZipCode.ShouldBeEqualTo(modelAddress.ZipCode);
            item.ZipPlus.ShouldBeEqualTo(modelAddress.ZipPlus);
            item.CountyName.ShouldBeEqualTo(modelAddress.CountyName);
            return item;
        }
    }
}