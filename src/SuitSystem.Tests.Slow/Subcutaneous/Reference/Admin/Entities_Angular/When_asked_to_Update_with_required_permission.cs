using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Entities_Angular
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private EntityAngularModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.EntitiesController>(c => c.New());
            var model = SubcutaneousEntitiesControllerWrapper.New();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousEntitiesControllerWrapper.Save(model);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_ContractLongName__should_return_an_error_alert()
        {
            _saved.ContractLongName = null;

            SubcutaneousEntitiesControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_EntityCode__should_return_an_error_alert()
        {
            _saved.EntityCode = null;

            SubcutaneousEntitiesControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Jurisdiction__should_return_an_error_alert()
        {
            _saved.Jurisdiction = null;

            SubcutaneousEntitiesControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_ContractLongName_is_changed__should_return_a_success_alert()
        {
            _saved.ContractLongName = Common.GetRandomContractLongName();

            var updated = SubcutaneousEntitiesControllerWrapper.Update(_saved);
            updated.ContractLongName.ShouldBeEqualTo(_saved.ContractLongName);
        }

        [Test][Retry(2)]
        public void Given_ContractLongName_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.ContractLongName = new string('x', EntityMap.ContractLongNameMaxLength + 1);

            SubcutaneousEntitiesControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_EntityCode_is_changed__should_return_a_success_alert()
        {
            _saved.EntityCode = Common.GetRandomEntityCode();

            var updated = SubcutaneousEntitiesControllerWrapper.Update(_saved);
            updated.ContractLongName.ShouldBeEqualTo(_saved.ContractLongName);
        }

        [Test][Retry(2)]
        public void Given_EntityCode_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.EntityCode = new string('x', EntityMap.ContractLongNameMaxLength + 1);

            SubcutaneousEntitiesControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_ContractStatus_is_changed__should_return_a_success_alert()
        {
            _saved.ContractStatus = new SemanticDropDownListModel
            {
                SelectedValue = GetContractStatusesDropDownList.GetItem(ContractStatus.Reclassified)
            };

            var updated = SubcutaneousEntitiesControllerWrapper.Update(_saved);
            updated.ContractStatus.SelectedValue?.Key.ShouldBeEqualTo(_saved.ContractStatus.SelectedValue.Key);
        }

        [Test][Retry(2)]
        public void Given_IsActive_is_changed__should_return_a_success_alert()
        {
            _saved.IsActive = true;

            var updated = SubcutaneousEntitiesControllerWrapper.Update(_saved);
            updated.IsActive.ShouldBeEqualTo(_saved.IsActive);
        }

        [Test][Retry(2)]
        public void Given_ProcessingSequence_is_changed__should_return_a_success_alert()
        {
            _saved.ProcessingSequence = 99;

            var updated = SubcutaneousEntitiesControllerWrapper.Update(_saved);
            updated.ProcessingSequence.ShouldBeEqualTo(_saved.ProcessingSequence);
        }
    }
}