using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Trustees
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyTrusteesReactController>(c => c.Create(null));
        }

        private static BankruptcyParticipantReactModel CreateParticipant()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);
            return createResult;
        }

        [Test][Retry(2)]
        public void Given_empty_id__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyTrusteesReactControllerWrapper.List("", expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_id_that_only_contains_spaces__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyTrusteesReactControllerWrapper.List(" ", expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyTrusteesReactControllerWrapper.List("6", expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_valid_BankruptcyCaseId_and_an_active_Participant_exists__should_return_it_in_the_list()
        {
            var createResult = CreateParticipant();

            var listResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.List(createResult.BankruptcyCaseId);
            listResult.Any(x=>x.Id == createResult.Id).ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_valid_BankruptcyCaseId_and_an_inactive_Participant_exists__should_return_it_in_the_list()
        {
            var createResult = CreateParticipant();
            var participant = IoCUtility.GetInstance<IMediator>().GetParticipant(createResult.Id);
            participant.Inactive = true;

            var listResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.List(createResult.BankruptcyCaseId);
            listResult.Any(x => x.Id == createResult.Id).ShouldBeTrue();
        }

    }
}