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
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCourtsController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);

            var saved = SubcutaneousBankruptcyCourtsControllerWrapper.Get(saveResult.Id);
            saved.ShouldNotBeNull();
            saved.City.ShouldBeEqualTo(model.City);
            saved.State.Key.ShouldBeEqualTo(model.State.Key);
            saved.State.Description.ShouldBeEqualTo(model.State.Description);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_District__should_populate_the_model()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);
            model.District = Guid.NewGuid().ToString();

            var saved = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            saved.District.ShouldBeEqualTo(model.District);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Division__should_populate_the_model()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);
            model.Division = Guid.NewGuid().ToString();

            var saved = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            saved.Division.ShouldBeEqualTo(model.Division);
        }

        [Test][Retry(2)]
        public void Should_populate_Id_in_the_result()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            var saved = SubcutaneousBankruptcyCourtsControllerWrapper.Get(saveResult.Id);
            saved.Id.ShouldBeEqualTo(saveResult.Id);
        }

        [Test][Retry(2)]
        public void Given_inactive__Should_populate_the_result()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            saveResult.Inactive = true;
            SubcutaneousBankruptcyCourtsControllerWrapper.Update(saveResult);

            var getResult = SubcutaneousBankruptcyCourtsControllerWrapper.Get(saveResult.Id);
            getResult.Inactive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_StateKey__Should_populate_the_result()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);
            model.State = new KeyAndDescriptionReactModel(State.Maine);

            var saveResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCourtsControllerWrapper.Get(saveResult.Id);
            getResult.State.Key.ShouldBeEqualTo(model.State.Key);
            getResult.State.Description.ShouldBeEqualTo(model.State.Description);
        }

        [Test][Retry(2)]
        public void Given_City__Should_populate_the_result()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);
            model.City = "Bar Harbor";

            var saveResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCourtsControllerWrapper.Get(saveResult.Id);
            getResult.City.ShouldBeEqualTo(model.City);
        }

        [Test][Retry(2)]
        public void Given_District__Should_populate_the_result()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);
            model.District = "Harbor";

            var saveResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCourtsControllerWrapper.Get(saveResult.Id);
            getResult.District.ShouldBeEqualTo(model.District);
        }

        [Test][Retry(2)]
        public void Given_Division__Should_populate_the_result()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);
            model.Division = "Bar";

            var saveResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCourtsControllerWrapper.Get(saveResult.Id);
            getResult.Division.ShouldBeEqualTo(model.Division);
        }
    }
}