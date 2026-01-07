using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Entities_React
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.EntitiesReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new EntityReactModel();

            SubcutaneousEntitiesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_ContractLongName__should_return_an_error_alert()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.ContractLongName = null;

            SubcutaneousEntitiesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_EntityCode__should_return_an_error_alert()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.EntityCode = null;

            SubcutaneousEntitiesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Jurisdiction__should_return_an_error_alert()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.Jurisdiction = null;

            SubcutaneousEntitiesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_ContractLongName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            model.ContractLongName = new string('x', EntityMap.ContractLongNameMaxLength + 1);

            SubcutaneousEntitiesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_EntityCode_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            model.EntityCode = new string('x', EntityMap.EntityCodeMaxLength + 1);

            SubcutaneousEntitiesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            SubcutaneousEntitiesReactControllerWrapper.Create(model); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousEntitiesReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractLongName()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);
            
            var createResult = SubcutaneousEntitiesReactControllerWrapper.Create(model);
            createResult.ContractLongName.ShouldBeEqualTo(model.ContractLongName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractStatus()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousEntitiesReactControllerWrapper.Create(model);
            var expected = new KeyAndDescriptionReactModel(ContractStatus.GetFor(model.ContractStatus.Key));
            createResult.ContractStatus.Key.ShouldBeEqualTo(expected.Key);
            createResult.ContractStatus.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EntityCode()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);
            
            var createResult = SubcutaneousEntitiesReactControllerWrapper.Create(model);
            createResult.EntityCode.ShouldBeEqualTo(model.EntityCode);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Inactive()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);
            
            var createResult = SubcutaneousEntitiesReactControllerWrapper.Create(model);
            createResult.Inactive.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Jurisdiction()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousEntitiesReactControllerWrapper.Create(model);
            var expected = new KeyAndDescriptionReactModel(IoCUtility.GetInstance<IMediator>().GetJurisdiction(model.Jurisdiction.Key));
            createResult.Jurisdiction.Key.ShouldBeEqualTo(expected.Key);
            createResult.Jurisdiction.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);
            
            var createResult = SubcutaneousEntitiesReactControllerWrapper.Create(model);
            createResult.Key.ShouldNotBeNullOrEmpty();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ProcessingSequence()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);
            model.ProcessingSequence = 121.ToString();
            
            var createResult = SubcutaneousEntitiesReactControllerWrapper.Create(model);
            createResult.ProcessingSequence.ShouldBeEqualTo(model.ProcessingSequence);
        }
    }
}