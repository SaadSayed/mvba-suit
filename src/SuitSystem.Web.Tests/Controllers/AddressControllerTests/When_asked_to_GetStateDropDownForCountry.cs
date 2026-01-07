using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.AddressControllerTests
{
    [TestFixture]
    public class When_asked_to_GetStateDropDownForCountry : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_address_with_US__should_only_return_US_States()
        {
            var input = new GetStateDropDownListForCountryAngular.Request
            {
                CountryKey = Country.UnitedStates.Key
            };
            var result = SubcutaneousAddressControllerWrapper.GetStateDropDownForCountry(input);
            result.Values.Count.ShouldBeGreaterThan(0);
            var usStateKeys = State.GetAll().Where(x => x.Country == Country.UnitedStates).Select(x => x.Key).ToHashSet();
            result.Values.All(x => usStateKeys.Contains(x.Key)).ShouldBeTrue();
        }
        [Test][Retry(2)]
        public void Given_address_with_Canada__should_only_return_Canadian_Provinces()
        {
            var input = new GetStateDropDownListForCountryAngular.Request
            {
                CountryKey = Country.Canada.Key
            };
            var result = SubcutaneousAddressControllerWrapper.GetStateDropDownForCountry(input);
            result.Values.Count.ShouldBeGreaterThan(0);
            var canadaProvinceKeys = State.GetAll().Where(x => x.Country == Country.Canada).Select(x => x.Key).ToHashSet();
            result.Values.All(x => canadaProvinceKeys.Contains(x.Key)).ShouldBeTrue();
        }
    }
}