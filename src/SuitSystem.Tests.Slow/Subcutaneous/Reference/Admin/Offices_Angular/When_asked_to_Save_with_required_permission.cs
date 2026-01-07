using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Offices_Angular
{
    [TestFixture]
    public class When_asked_to_Save_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.OfficesController>(c => c.New());
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();

            SubcutaneousOfficesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.Name = null;

            SubcutaneousOfficesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_OfficeType__should_return_an_error_alert()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.OfficeType.SelectedValue = null;

            SubcutaneousOfficesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);

            SubcutaneousOfficesControllerWrapper.Save(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.Name = new string('x', OfficeMap.NameMaxLength + 1);

            SubcutaneousOfficesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Comment_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.Comment = new string('x', OfficeMap.OfficeCommentMaxLength + 1);

            SubcutaneousOfficesControllerWrapper.Save(model, expectSuccess: false);
        }
    }
}