using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.History
{
    [TestFixture]
    public class When_asked_to_CreateComment_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCaseHistoryReactController>(c => c.CreateComment(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();

            SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Comment__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.Comment = null;

            SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "";

            SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_Comment_longer_than_maximum__should_truncate_the_comment_and_append_ellipsis()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            model.Comment = new string('x', BankruptcyCaseEventMap.DetailsMaxLength + 10);

            var result = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);
            result.Comment.Length.ShouldBeEqualTo(BankruptcyCaseEventMap.DetailsMaxLength);
            result.Comment.ShouldEndWith(" ...");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_other_fields()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);
            createResult.ShouldNotBeNull();
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.EventDescription.ShouldNotBeNullOrEmpty();
            createResult.EventUrl.ShouldNotBeNull();
            createResult.EventUrl.ItemId.ShouldBeEqualTo("");
            createResult.EventUrl.PageId.ShouldBeEqualTo("");
            createResult.User.ShouldNotBeNull();
            createResult.User.Key.ShouldNotBeNullOrEmpty();
            createResult.User.Description.ShouldNotBeNullOrEmpty();
            createResult.CreateDate.ShouldNotBeNullOrEmpty();
            createResult.EventDate.ShouldNotBeNullOrEmpty();
            createResult.EventCategory.ShouldNotBeNull();
            createResult.EventCategory.Key.ShouldNotBeNullOrEmpty();
            createResult.EventCategory.Description.ShouldNotBeNull();
            createResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);
            createResult.ShouldNotBeNull();
            createResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_Comment__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);
            createResult.ShouldNotBeNull();
            createResult.Comment.ShouldBeEqualTo(model.Comment);
        }
    }
}