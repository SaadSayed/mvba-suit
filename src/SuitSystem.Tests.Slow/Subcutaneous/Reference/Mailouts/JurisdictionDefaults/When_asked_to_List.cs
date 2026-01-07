using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.JurisdictionDefaults
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_active_Jurisdictions()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011", "Foo");

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.List();
            result.Count.ShouldBeGreaterThan(0);
            var item = result.First(x=>x.Id == jurisdiction.Key);
            item.JurisdictionName.ShouldBeEqualTo(jurisdiction.GetContractSortNameWithOfflineStatus());
            // item.Inactive.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Should_return_inactive_Jurisdictions()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L012", "Bar");
            jurisdiction.Inactive = true;

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.List();
            result.Count.ShouldBeGreaterThan(0);
            var item = result.First(x => x.Id == jurisdiction.Key);
            item.JurisdictionName.ShouldBeEqualTo(jurisdiction.GetContractSortNameWithOfflineStatus());
            // item.Inactive.ShouldBeTrue();
        }
    }
}