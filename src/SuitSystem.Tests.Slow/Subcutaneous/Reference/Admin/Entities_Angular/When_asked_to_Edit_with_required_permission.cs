using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Entities_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.EntitiesController>(c => c.New());
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = SubcutaneousEntitiesControllerWrapper.New();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousEntitiesControllerWrapper.Save(model);

            var saved = SubcutaneousEntitiesControllerWrapper.Edit(saveResult.Id);
            saved.ContractLongName.ShouldNotBeNull();
            saved.ContractLongName.ShouldBeEqualTo(model.ContractLongName);
            saved.EntityCode.ShouldNotBeNull();
            saved.EntityCode.ShouldBeEqualTo(model.EntityCode);
            saved.Jurisdiction.ShouldNotBeNull();
            saved.Jurisdiction.SelectedValue?.Key.ShouldBeEqualTo(model.Jurisdiction.SelectedValue?.Key);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_ContractStatus__should_populate_the_model()
        {
            var model = SubcutaneousEntitiesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.ContractStatus = new SemanticDropDownListModel
            {
                SelectedValue = GetContractStatusesDropDownList.GetItem(ContractStatus.Expired)
            };

            var saveResult = SubcutaneousEntitiesControllerWrapper.Save(model);

            var saved = SubcutaneousEntitiesControllerWrapper.Edit(saveResult.Id);
            saved.ContractStatus.ShouldNotBeNull();
            saved.ContractStatus.SelectedValue?.Key.ShouldBeEqualTo(model.ContractStatus.SelectedValue.Key);
        }
        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsActive__should_populate_the_model()
        {
            var model = SubcutaneousEntitiesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.IsActive = true;

            var saveResult = SubcutaneousEntitiesControllerWrapper.Save(model);

            var saved = SubcutaneousEntitiesControllerWrapper.Edit(saveResult.Id);
            saved.IsActive.ShouldBeEqualTo(model.IsActive);
        }
        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_ProcessingSequence__should_populate_the_model()
        {
            var model = SubcutaneousEntitiesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.ProcessingSequence = 7;

            var saveResult = SubcutaneousEntitiesControllerWrapper.Save(model);

            var saved = SubcutaneousEntitiesControllerWrapper.Edit(saveResult.Id);
            saved.ProcessingSequence.ShouldBeEqualTo(model.ProcessingSequence);
        }
    }
}