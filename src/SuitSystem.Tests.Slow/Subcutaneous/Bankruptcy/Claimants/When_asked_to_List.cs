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

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claimants
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyClaimantsReactController>(c => c.CreateMultiple(null));
        }

        private static BankruptcyClaimantReactModel CreateClaimant()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            return first;
        }

        [Test][Retry(2)]
        public void Given_empty_id__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.List("", expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_id_that_only_contains_spaces__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.List(" ", expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.List("6", expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_valid_BankruptcyCaseId_and_an_active_Claimant_exists__should_return_it_in_the_list()
        {
            var createResult = CreateClaimant();

            var listResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.List(createResult.BankruptcyCaseId);
            listResult.Any(x=>x.Id == createResult.Id).ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_valid_BankruptcyCaseId_and_an_inactive_Claimant_exists__should_return_it_in_the_list()
        {
            var createResult = CreateClaimant();
            var Claimant = IoCUtility.GetInstance<IMediator>().GetClaimant(createResult.Id);
            Claimant.Inactive = true;

            var listResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.List(createResult.BankruptcyCaseId);
            listResult.Any(x => x.Id == createResult.Id).ShouldBeTrue();
        }

    }
}