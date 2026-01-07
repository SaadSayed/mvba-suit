using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.History
{
    [TestFixture]
    public class When_asked_to_UpdateComment_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private BankruptcyHistoryEventReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCaseHistoryReactController>(c => c.CreateComment(null));
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);
        }

        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyCaseHistoryReactController>(c => c.UpdateComment(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.UpdateComment(_saved, expectSuccess:false));
        }
    }
}