using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Entities_Angular
{
    [TestFixture]
    public class When_asked_to_Save_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.EntitiesController>(c => c.New());
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = SubcutaneousEntitiesControllerWrapper.New();

            SubcutaneousEntitiesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_ContractLongName__should_return_an_error_alert()
        {
            var model = SubcutaneousEntitiesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.ContractLongName = null;

            SubcutaneousEntitiesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_EntityCode__should_return_an_error_alert()
        {
            var model = SubcutaneousEntitiesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.EntityCode = null;

            SubcutaneousEntitiesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Jurisdiction__should_return_an_error_alert()
        {
            var model = SubcutaneousEntitiesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.Jurisdiction = null;

            SubcutaneousEntitiesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_ContractLongName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousEntitiesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.ContractLongName = new string('x', EntityMap.ContractLongNameMaxLength + 1);

            SubcutaneousEntitiesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_EntityCode_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousEntitiesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.EntityCode = new string('x', EntityMap.EntityCodeMaxLength + 1);

            SubcutaneousEntitiesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = SubcutaneousEntitiesControllerWrapper.New();
            Common.SetRequiredFields(model);

            SubcutaneousEntitiesControllerWrapper.Save(model); // implicit
        }
    }
}