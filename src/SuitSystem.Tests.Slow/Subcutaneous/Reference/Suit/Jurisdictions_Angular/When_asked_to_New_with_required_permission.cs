using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Jurisdictions_Angular
{
    [TestFixture]
    public class When_asked_to_New_with_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_default_IncludeSuitFeesForMassMail_to_True()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.JurisdictionsController>(c => c.New());

            var result = SubcutaneousJurisdictionsControllerWrapper.New();
            result.ShouldNotBeNull();
            result.IncludeSuitFeesForMassMail.ShouldBeTrue();
        }
    }
}
