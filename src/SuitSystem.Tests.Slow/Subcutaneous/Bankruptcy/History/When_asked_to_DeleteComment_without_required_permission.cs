using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.History
{
    [TestFixture]
    public class When_asked_to_DeleteComment_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCaseHistoryReactController>(c => c.CreateComment(null));
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyCaseHistoryReactController>(c => c.DeleteComment(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.DeleteComment(saveResult.Id));
        }
    }
}