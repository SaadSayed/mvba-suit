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

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Attorneys
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyAttorneysReactController>(c => c.Create(null));
        }

        private static BankruptcyAttorneyReactModel CreateAttorney()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            return createResult;
        }

        [Test][Retry(2)]
        public void Given_empty_id__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyAttorneysReactControllerWrapper.List("", expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_id_that_only_contains_spaces__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyAttorneysReactControllerWrapper.List(" ", expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyAttorneysReactControllerWrapper.List("6", expectSuccess: false, expectedStatusCode:404);
        }

        [Test][Retry(2)]
        public void Given_valid_BankruptcyCaseId_and_an_active_Attorney_exists__should_return_it_in_the_list()
        {
            var createResult = CreateAttorney();

            var listResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.List(createResult.BankruptcyCaseId);
            listResult.Any(x=>x.Id == createResult.Id).ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_valid_BankruptcyCaseId_and_an_inactive_Attorney_exists__should_return_it_in_the_list()
        {
            var createResult = CreateAttorney();
            var attorney = IoCUtility.GetInstance<IMediator>().GetBankruptcyAttorney(createResult.Id);
            attorney.Inactive = true;

            var listResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.List(createResult.BankruptcyCaseId);
            listResult.Any(x => x.Id == createResult.Id).ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_valid_BankruptcyCaseId_and_an_active_ProSe_Attorney_exists__should_NOT_return_it_in_the_list()
        {
            var createResult = CreateAttorney();
            var attorney = IoCUtility.GetInstance<IMediator>().GetBankruptcyAttorney(createResult.Id);
            attorney.IsProSe = true;
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.IsProSe.ShouldBeTrue();

            var listResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.List(createResult.BankruptcyCaseId);
            listResult.Any(x => x.Id == createResult.Id).ShouldBeFalse();
        }

    }
}