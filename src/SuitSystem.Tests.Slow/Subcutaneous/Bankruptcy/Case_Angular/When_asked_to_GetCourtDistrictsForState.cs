using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular
{
    [TestFixture]
    public class When_asked_to_GetCourtDistrictsForState : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_valid_State_without_districts__Should_get_empty_Districts()
        {
            var key = State.Nebraska.Key;
            var result = SubcutaneousBankruptcyCaseControllerWrapper.GetCourtDistrictsForState(key);
            result.CourtDistrict.ShouldNotBeNull();
            result.CourtDistrict.Values.ShouldNotBeNull();
            result.CourtDistrict.Values.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_valid_State_with_districts__Should_get_list_of_Districts()
        {
            TestObjects.GetOrCreateBankruptcyCourt(State.NewYork, "Central", null, "NYC"); // should not appear b/c diff state

            var texas = State.Texas;
            const string district = "Northern";
            TestObjects.GetOrCreateBankruptcyCourt(texas, district, null, "Amarillo");
            var key = texas.Key;

            var result = SubcutaneousBankruptcyCaseControllerWrapper.GetCourtDistrictsForState(key);
            result.CourtDistrict.ShouldNotBeNull();
            result.CourtDistrict.Values.ShouldNotBeNull();
            result.CourtDistrict.Values.Count.ShouldBeEqualTo(1);
            result.CourtDistrict.Values.Single().Value.ShouldBeEqualTo(district);
        }
    }
}