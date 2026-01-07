using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.PenaltyAndInterestRates_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.PenaltyAndInterestRatesController>(c => c.New());
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.PenaltyAndInterestRatesController>(c => c.Edit(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousPenaltyAndInterestRatesControllerWrapper.Edit(saveResult.Id));
        }
    }
}