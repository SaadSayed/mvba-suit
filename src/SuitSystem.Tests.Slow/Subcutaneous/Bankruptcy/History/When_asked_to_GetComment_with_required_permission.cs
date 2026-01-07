using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.History
{
    [TestFixture]
    public class When_asked_to_GetComment_with_required_permission : SubcutaneousIntegrationTestBase
    {

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCaseHistoryReactController>(c => c.CreateComment(null));
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.GetComment("x", expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);
            var getResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.GetComment(createResult.Id);
            getResult.Id.ShouldBeEqualTo(createResult.Id);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Comment()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);
            var getResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.GetComment(createResult.Id);
            getResult.Comment.ShouldBeEqualTo(model.Comment);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_other_fields()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(model);
            var getResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.GetComment(createResult.Id);
            getResult.ShouldNotBeNull();
            getResult.Id.ShouldNotBeNullOrEmpty();
            getResult.EventDescription.ShouldNotBeNullOrEmpty();
            getResult.EventUrl.ShouldNotBeNull();
            getResult.EventUrl.ItemId.ShouldBeEqualTo("");
            getResult.EventUrl.PageId.ShouldBeEqualTo("");
            getResult.User.ShouldNotBeNull();
            getResult.User.Key.ShouldNotBeNullOrEmpty();
            getResult.User.Description.ShouldNotBeNullOrEmpty();
            getResult.CreateDate.ShouldNotBeNullOrEmpty();
            getResult.EventDate.ShouldNotBeNullOrEmpty();
            getResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
            getResult.EventCategory.ShouldNotBeNull();
            getResult.EventCategory.Key.ShouldNotBeNull();
            getResult.EventCategory.Description.ShouldNotBeNull();
        }
    }
}