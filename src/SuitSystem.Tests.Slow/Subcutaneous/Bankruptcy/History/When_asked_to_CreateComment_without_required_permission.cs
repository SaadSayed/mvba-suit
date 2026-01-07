using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.History
{
    [TestFixture]
    public class When_asked_to_CreateComment_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyCaseHistoryReactController>(c => c.CreateComment(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model));
        }
    }
}