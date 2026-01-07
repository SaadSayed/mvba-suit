using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular
{
    [TestFixture]
    public class When_asked_to_GetCourtDivisionsForStateAndDistrict : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_valid_State_District_without_divisions__Should_get_empty_Districts()
        {
            var texas = State.Texas;
            var key = texas.Key;
            const string district = "Northern";
            TestObjects.GetOrCreateBankruptcyCourt(texas, district, null,"Amarillo");
            var request = new GetCourtDivisionsForStateAndDistrictAngular.Request
            {
                SelectedStateKey = key,
                SelectedCourtDistrictKey = district
            };
            var result = SubcutaneousBankruptcyCaseControllerWrapper.GetCourtDivisionsForStateAndDistrict(request);
            result.CourtDivision.ShouldNotBeNull();
            result.CourtDivision.Values.ShouldNotBeNull();
            result.CourtDivision.Values.Count(x => x.Value != GetBankruptcyCourtDistrictsDropDownList.NullDropDownListValue).ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_valid_State_District_with_divisions__Should_get_list_of_Divisions()
        {
            TestObjects.GetOrCreateBankruptcyCourt(State.NewYork, "Central", "Eastern", "NYC"); // should not appear b/c diff state

            var texas = State.Texas;
            const string district = "Southern";
            const string division = "Central";
            TestObjects.GetOrCreateBankruptcyCourt(texas, district, division, "Corpus");
            var key = texas.Key;
            var request = new GetCourtDivisionsForStateAndDistrictAngular.Request
            {
                SelectedStateKey = key,
                SelectedCourtDistrictKey = district
            };

            var result = SubcutaneousBankruptcyCaseControllerWrapper.GetCourtDivisionsForStateAndDistrict(request);
            result.CourtDivision.ShouldNotBeNull();
            result.CourtDivision.Values.ShouldNotBeNull();
            result.CourtDivision.Values.Count.ShouldBeEqualTo(1);
            result.CourtDivision.Values.Single().Value.ShouldBeEqualTo(division);
        }
    }
}