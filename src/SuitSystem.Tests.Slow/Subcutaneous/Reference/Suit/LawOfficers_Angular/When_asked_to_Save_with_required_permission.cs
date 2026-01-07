using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.LawOfficers_Angular
{
    [TestFixture]
    public class When_asked_to_Save_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LawOfficersController>(c => c.Save(null));
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            model.Name = null;

            SubcutaneousLawOfficersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            model.Name = new string('x', LawOfficerMap.NameMaxLength + 1);

            SubcutaneousLawOfficersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            model.Name = " ";

            SubcutaneousLawOfficersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.CanDownloadLabel.ShouldBeFalse(); // no address

            model.Address = new AngularUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new SemanticDropDownListModel
                {
                    SelectedValue = new DropDownListItemModel("TX", null)
                },
                ZipCode = "78665"
            };

            var county = TestObjects.NewCounty;
            model.County = new DropDownListModel
            {
                SelectedValue = new KeyValue(county.Id, null)
            };
            model.LawOfficerType = new SemanticDropDownListModel
            {
                SelectedValue = new DropDownListItemModel(LawOfficerType.Constable.Key, null)
            };
            createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.CanDownloadLabel.ShouldBeTrue(); // has address
        }

        [Test][Retry(2)]
        public void Given_LawOfficerTypeKey__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.LawOfficerType.SelectedValue?.Key.ShouldBeEqualTo(model.LawOfficerType.SelectedValue?.Key);
        }

        [Test][Retry(2)]
        public void Given_CountyId__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var selectedValueId = createResult.County.SelectedValue?.Id??0;
            selectedValueId.ShouldBeEqualTo(model.County.SelectedValue?.Id??0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DateLastUpdated()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.DateLastUpdated.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedBy()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.LastUpdatedBy.ShouldNotBeNullOrEmpty();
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
            createResult.Address.ShouldBeEqualToAddress(model.Address);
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
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Fax)).Result;
            createResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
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
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            createResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_PrecinctNumber__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);
            model.PrecinctNumber = "85";

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.PrecinctNumber.ShouldBeEqualTo(model.PrecinctNumber);
        }

        [Test][Retry(2)]
        public void Given_ContactName__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);
            model.ContactName = "Bob";

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.ContactName.ShouldBeEqualTo(model.ContactName);
        }

        [Test][Retry(2)]
        public void Given_DeputyName__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);
            model.DeputyName = "Mary";

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.DeputyName.ShouldBeEqualTo(model.DeputyName);
        }

        [Test][Retry(2)]
        public void Given_Comment__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);
            model.Comment = "Call Mary";

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.Comment.ShouldBeEqualTo(model.Comment);
        }

        [Test][Retry(2)]
        public void Given_IsServiceOfficer__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);
            model.IsServiceOfficer = true;

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.IsServiceOfficer.ShouldBeEqualTo(model.IsServiceOfficer);
        }
    }
}