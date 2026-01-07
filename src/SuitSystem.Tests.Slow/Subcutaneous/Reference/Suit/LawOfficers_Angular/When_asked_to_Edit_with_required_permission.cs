using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.LawOfficers_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LawOfficersController>(c => c.Save(null));
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model= new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);

            var getResult = SubcutaneousLawOfficersControllerWrapper.Edit(createResult.Id);
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        // [Test][Retry(2)]
        // public void Given_an_invalid_Id__should_return_a_400_error()
        // {
        //     Assert.Throws<BadRequestException>(() => SubcutaneousLawOfficersControllerWrapper.Edit("a4"));
        // }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.CanDownloadLabel.ShouldBeFalse(); // no address

            createResult.Address = new AngularUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new SemanticDropDownListModel
                {
                    SelectedValue = new DropDownListItemModel("TX", null)
                },
                ZipCode = "78665"
            };

            SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            var getResult = SubcutaneousLawOfficersControllerWrapper.Edit(createResult.Id);
            getResult.CanDownloadLabel.ShouldBeTrue(); // has address
        }

        [Test][Retry(2)]
        public void Given_LawOfficerTypeId__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var getResult = SubcutaneousLawOfficersControllerWrapper.Edit(createResult.Id);
            getResult.LawOfficerType.SelectedValue?.Key.ShouldBeEqualTo(model.LawOfficerType.SelectedValue?.Key);
        }

        [Test][Retry(2)]
        public void Given_CountyId__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var getResult = SubcutaneousLawOfficersControllerWrapper.Edit(createResult.Id);
            int selectedValueId = getResult.County.SelectedValue?.Id??0;
            selectedValueId.ShouldBeEqualTo(model.County.SelectedValue?.Id??0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DateLastUpdated()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var getResult = SubcutaneousLawOfficersControllerWrapper.Edit(createResult.Id);
            getResult.DateLastUpdated.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedBy()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var getResult = SubcutaneousLawOfficersControllerWrapper.Edit(createResult.Id);
            getResult.LastUpdatedBy.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);
            model.Address = new AngularUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new SemanticDropDownListModel
                {
                    SelectedValue = new DropDownListItemModel(State.Texas.Key, null)
                },
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var getResult = SubcutaneousLawOfficersControllerWrapper.Edit(createResult.Id);
            getResult.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_Fax__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);
            model.Fax = new AngularPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var getResult = SubcutaneousLawOfficersControllerWrapper.Edit(createResult.Id);
            getResult.Fax.ShouldBeEqualToPhone(createResult.Fax);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);
            model.Phone = new AngularPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var getResult = SubcutaneousLawOfficersControllerWrapper.Edit(createResult.Id);
            getResult.Phone.ShouldBeEqualToPhone(createResult.Phone);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var getResult = SubcutaneousLawOfficersControllerWrapper.Edit(createResult.Id);
            getResult.Id.ShouldNotBeNullOrEmpty();
            getResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var getResult = SubcutaneousLawOfficersControllerWrapper.Edit(createResult.Id);
            getResult.Name.ShouldBeEqualTo(model.Name);
        }
    }
}