using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.BankruptcyCourts
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCourtsController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new BankruptcyCourtModel();

            SubcutaneousBankruptcyCourtsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_City__should_return_an_error_alert()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);

            model.City = "";

            SubcutaneousBankruptcyCourtsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_State__should_return_an_error_alert()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);

            model.State = new KeyAndDescriptionReactModel(null, "");

            SubcutaneousBankruptcyCourtsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields__should_return_a_success_alert()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);

            SubcutaneousBankruptcyCourtsControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_StateKey__should_populate_the_result()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);
            model.State = new KeyAndDescriptionReactModel(State.Oklahoma);

            var createResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            createResult.State.Key.ShouldBeEqualTo(model.State.Key);
            createResult.State.Description.ShouldBeEqualTo(model.State.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Inactive()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            createResult.Inactive.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_City__should_populate_the_result()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);
            model.City = "foo";

            var createResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            createResult.City.ShouldBeEqualTo(model.City);
        }
    }
}