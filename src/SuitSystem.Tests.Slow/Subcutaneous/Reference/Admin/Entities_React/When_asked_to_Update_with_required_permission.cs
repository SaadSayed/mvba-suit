using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Entities_React
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private EntityReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.EntitiesReactController>(c => c.Create(null));
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousEntitiesReactControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_ContractLongName__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.ContractLongName = null;

            SubcutaneousEntitiesReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_EntityCode__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.EntityCode = null;

            SubcutaneousEntitiesReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Jurisdiction__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.Jurisdiction = null;

            SubcutaneousEntitiesReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_ContractLongName_is_changed__should_return_a_success_alert()
        {
            _saved.ContractLongName = Common.GetRandomContractLongName();

            var updated = SubcutaneousEntitiesReactControllerWrapper.Update(_saved);
            updated.ContractLongName.ShouldBeEqualTo(_saved.ContractLongName);
        }

        [Test][Retry(2)]
        public void Given_ContractLongName_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.ContractLongName = new string('x', EntityMap.ContractLongNameMaxLength + 1);

            SubcutaneousEntitiesReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_EntityCode_is_changed__should_return_a_success_alert()
        {
            _saved.EntityCode = Common.GetRandomEntityCode();

            var updated = SubcutaneousEntitiesReactControllerWrapper.Update(_saved);
            updated.ContractLongName.ShouldBeEqualTo(_saved.ContractLongName);
        }

        [Test][Retry(2)]
        public void Given_EntityCode_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.EntityCode = new string('x', EntityMap.ContractLongNameMaxLength + 1);

            SubcutaneousEntitiesReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_ContractStatus_is_changed__should_return_a_success_alert()
        {
            _saved.ContractStatus = new KeyAndDescriptionReactModel(ContractStatus.Reclassified);

            var updated = SubcutaneousEntitiesReactControllerWrapper.Update(_saved);
            updated.ContractStatus.Key.ShouldBeEqualTo(_saved.ContractStatus.Key);
            updated.ContractStatus.Description.ShouldBeEqualTo(_saved.ContractStatus.Description);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_is_changed__should_return_a_success_alert()
        {
            _saved.Jurisdiction = new KeyAndDescriptionReactModel(TestObjects.GetOrCreateJurisdiction());

            var updated = SubcutaneousEntitiesReactControllerWrapper.Update(_saved);
            updated.Jurisdiction.Key.ShouldBeEqualTo(_saved.Jurisdiction.Key);
            updated.Jurisdiction.Description.ShouldBeEqualTo(_saved.Jurisdiction.Description);
        }

        [Test][Retry(2)]
        public void Given_Inactive_is_changed__should_return_a_success_alert()
        {
            _saved.Inactive = true;

            var updated = SubcutaneousEntitiesReactControllerWrapper.Update(_saved);
            updated.Inactive.ShouldBeEqualTo(_saved.Inactive);
        }

        [Test][Retry(2)]
        public void Given_ProcessingSequence_is_changed__should_return_a_success_alert()
        {
            _saved.ProcessingSequence = 99.ToString();

            var updated = SubcutaneousEntitiesReactControllerWrapper.Update(_saved);
            updated.ProcessingSequence.ShouldBeEqualTo(_saved.ProcessingSequence);
        }

        [Test]
        [Retry(2)]
        public void Given_Entity_is_changed__should_return_a_success_alert()
        {
            _saved.EntityCode = Common.GetRandomEntityCode();

            var updated = SubcutaneousEntitiesReactControllerWrapper.Update(_saved);
            updated.EntityCode.ShouldBeEqualTo(_saved.EntityCode);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var updated = SubcutaneousEntitiesReactControllerWrapper.Update(_saved);
            updated.Key.ShouldBeEqualTo(_saved.Key);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            _saved.EntityCode = Common.GetRandomEntityCode();

            var updated = SubcutaneousEntitiesReactControllerWrapper.Update(_saved);
            updated.Id.ShouldBeEqualTo(_saved.Id);
        }
    }
}