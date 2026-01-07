using System;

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
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private BankruptcyCourtModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCourtsController>(c => c.Create(null));
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            model.Id = saveResult.Id;
            _saved = model;
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_City__should_return_an_error_alert()
        {
            _saved.City = "";

            SubcutaneousBankruptcyCourtsControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_State__should_return_an_error_alert()
        {
            _saved.State = new KeyAndDescriptionReactModel(null, "");

            SubcutaneousBankruptcyCourtsControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields__should_return_a_success_alert()
        {
            SubcutaneousBankruptcyCourtsControllerWrapper.Update(_saved); // implicit
        }


        [Test][Retry(2)]
        public void Given_City_is_changed__should_populate_the_model()
        {
            _saved.City = Guid.NewGuid().ToString();

            var updated = SubcutaneousBankruptcyCourtsControllerWrapper.Update(_saved);
            updated.City.ShouldNotBeNull();
            updated.City.ShouldBeEqualTo(_saved.City);
        }

        [Test][Retry(2)]
        public void Given_State_is_changed__should_populate_the_model()
        {
            _saved.State = new KeyAndDescriptionReactModel(State.Oregon);

            var updated = SubcutaneousBankruptcyCourtsControllerWrapper.Update(_saved);
            updated.State.ShouldNotBeNull();
            updated.State.Key.ShouldBeEqualTo(_saved.State.Key);
            updated.State.Description.ShouldBeEqualTo(_saved.State.Description);
        }

        [Test][Retry(2)]
        public void Given_District_is_changed__should_populate_the_model()
        {
            _saved.District = Guid.NewGuid().ToString();

            var updated = SubcutaneousBankruptcyCourtsControllerWrapper.Update(_saved);
            updated.District.ShouldNotBeNull();
            updated.District.ShouldBeEqualTo(_saved.District);
        }

        [Test][Retry(2)]
        public void Given_Division_is_changed__should_populate_the_model()
        {
            _saved.Division = Guid.NewGuid().ToString();

            var updated = SubcutaneousBankruptcyCourtsControllerWrapper.Update(_saved);
            updated.Division.ShouldNotBeNull();
            updated.Division.ShouldBeEqualTo(_saved.Division);
        }

        [Test][Retry(2)]
        public void Given_Inactive_is_changed__should_populate_the_model()
        {
            _saved.Inactive = true;

            var updated = SubcutaneousBankruptcyCourtsControllerWrapper.Update(_saved);
            updated.Inactive.ShouldBeEqualTo(_saved.Inactive);
        }

        [Test][Retry(2)]
        public void Should_populate_Id_in_the_result()
        {
            var result = SubcutaneousBankruptcyCourtsControllerWrapper.Update(_saved);
            result.Id.ShouldBeEqualTo(_saved.Id);
        }
    }
}