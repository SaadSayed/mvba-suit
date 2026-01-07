using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.History
{
    [TestFixture]
    public class When_asked_to_DeleteComment_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCaseHistoryReactController>(c => c.CreateComment(null));
        }

        [Test][Retry(2)]
        public void Given_existing_created_by_this_user__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);

            var result = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.DeleteComment(saveResult.Id);
            result.IsSuccess().ShouldBeTrue(() => result.Text);
        }

        [Test][Retry(2)]
        public void Given_existing_created_by_different_user_and_this_user_does_NOT_have_permission_to_change_others_comments__should_return_a_error_alert()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);
            
            WithPermissionToChangeOtherUserComments(false);

            var saveResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);
            var comment = IoCUtility.GetInstance<IMediator>().GetBankruptcyCaseEvent(saveResult.Id);
            comment.CreatedBy = TestObjects.NewUser(); // change the person attributed with creating that comment

            SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.DeleteComment(saveResult.Id, expectSuccess:false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_existing_created_by_different_user_and_this_user_has_permission_to_change_others_comments__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            WithPermissionToChangeOtherUserComments();
            
            var saveResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);
            var comment = IoCUtility.GetInstance<IMediator>().GetBankruptcyCaseEvent(saveResult.Id);
            comment.CreatedBy = TestObjects.NewUser(); // change the person attributed with creating that comment

            SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.DeleteComment(saveResult.Id);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.DeleteComment("a4", expectSuccess:false, expectedStatusCode: 404);
        }
    }
}