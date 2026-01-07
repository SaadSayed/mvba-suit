using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.History
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        private static BankruptcyHistoryEventReactModel Create(CreateBankruptcyCaseHistoryCommentReact.Request request)
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCaseHistoryReactController>(c => c.CreateComment(null));
            var createResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.CreateComment(request);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyCaseHistoryReactController>(c => c.CreateComment(null));
            return createResult;
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.List("a4", expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            Create(model);

            var getResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.List(model.BankruptcyCaseId);
            getResult.ShouldNotBeNull();
            getResult.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_Comment__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyCaseHistoryCommentReact.Request();
            Common.SetRequiredFields(model);

            Create(model);

            var getResult = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.List(model.BankruptcyCaseId);
            var commentEvent = getResult.Single(x=> x.EventCategory.Key == BankruptcyCaseEventType.Comment.Key);
            commentEvent.Comment.ShouldBeEqualTo(model.Comment);
        }
    }
}