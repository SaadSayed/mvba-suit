using System.Collections.Generic;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Jurisdictions_React
{
    [TestFixture]
    public class When_asked_to_UpdateBTotalsPriorities_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.JurisdictionsReactController>(c => c.UpdateBTotalsPriorities(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousJurisdictionsReactControllerWrapper.UpdateBTotalsPriorities(TestObjects.AnyJurisdiction.Key, new List<string>()));
        }
    }
}