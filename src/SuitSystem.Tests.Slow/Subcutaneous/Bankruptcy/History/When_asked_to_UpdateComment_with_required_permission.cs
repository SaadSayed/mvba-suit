using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.History
{
    [TestFixture]
    public class When_asked_to_UpdateComment_with_required_permission : SubcutaneousIntegrationTestBase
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
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            var model = new BankruptcyHistoryEventReactModel
            {
                Id = "x"
            };

            SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.UpdateComment(model, expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Comment__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.Comment = null;

            SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.UpdateComment(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_Comment_is_changed_by_user_who_created_it__should_return_a_success_alert()
        {
            _saved.Comment += "x";

            var updateResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.UpdateComment(_saved);
            updateResult.Comment.ShouldBeEqualTo(_saved.Comment);
        }

        [Test][Retry(2)]
        public void Given_Comment_is_changed_by_user_who_did_NOT_create_it_and_user_does_NOT_have_permission_to_change_others_comments__should_return_an_error_alert()
        {
            _saved.Comment += "x";
            var comment = IoCUtility.GetInstance<IMediator>().GetBankruptcyCaseEvent(_saved.Id);
            comment.CreatedBy = TestObjects.NewUser(); // change the person attributed with creating that comment
            
            WithPermissionToChangeOtherUserComments(false);

            SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.UpdateComment(_saved, expectSuccess:false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_Comment_is_changed_by_user_who_did_NOT_create_it_and_user_has_permission_to_change_others_comments__should_return_a_success_alert()
        {
            _saved.Comment += "x";
            var comment = IoCUtility.GetInstance<IMediator>().GetBankruptcyCaseEvent(_saved.Id);
            comment.CreatedBy = TestObjects.NewUser(); // change the person attributed with creating that comment

            WithPermissionToChangeOtherUserComments();

            SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.UpdateComment(_saved);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);
            var updateResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.UpdateComment(createResult);
            updateResult.Id.ShouldBeEqualTo(createResult.Id);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_other_fields()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);
            var updateResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.UpdateComment(createResult);
            updateResult.ShouldNotBeNull();
            updateResult.Id.ShouldNotBeNullOrEmpty();
            updateResult.EventDescription.ShouldNotBeNullOrEmpty();
            updateResult.EventUrl.ShouldNotBeNull();
            updateResult.EventUrl.ItemId.ShouldBeEqualTo("");
            updateResult.EventUrl.PageId.ShouldBeEqualTo("");
            updateResult.User.ShouldNotBeNull();
            updateResult.User.Key.ShouldNotBeNull();
            updateResult.User.Description.ShouldNotBeNull();
            updateResult.CreateDate.ShouldNotBeNullOrEmpty();
            updateResult.EventDate.ShouldNotBeNullOrEmpty();
            updateResult.EventCategory.ShouldNotBeNull();
            updateResult.EventCategory.Key.ShouldNotBeNull();
            updateResult.EventCategory.Description.ShouldNotBeNull();
            updateResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }
    }
}