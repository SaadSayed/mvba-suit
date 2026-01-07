using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claimants
{
    [TestFixture]
    public class When_asked_to_SetIsActive_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyClaimantsReactController>(c => c.CreateMultiple(null));
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);

            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyClaimantsReactController>(c => c.SetIsActive(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyClaimantsReactControllerWrapper.SetIsActive(new ChangeBankruptcyClaimantIsActive.Request{Id = first.Id}));
        }
    }
}