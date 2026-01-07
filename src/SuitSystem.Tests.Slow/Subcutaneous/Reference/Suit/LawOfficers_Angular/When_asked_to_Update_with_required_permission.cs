using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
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
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var lawOfficers = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<LawOfficer>();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(lawOfficers);
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LawOfficersController>(c => c.Save(null));
        }

        // [Test][Retry(2)]
        // public void Given_an_invalid_Id__should_return_a_400_error()
        // {
        //     var model = new LawOfficerModel();
        //     Common.SetRequiredFields(model);
        //     model.Id = "x";
        //
        //     Assert.Throws<BadRequestException>(() => SubcutaneousLawOfficersControllerWrapper.Update(model));
        // }

        // [Test][Retry(2)]
        // public void Given_item_with_required_fields_except_County__should_NOT_return_an_error_alert()
        // {
        //     // because county can't be changed later
        //     _saved.County.SelectedValue = null;
        //
        //     SubcutaneousLawOfficersControllerWrapper.Update(_saved, expectSuccess:true);
        // }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);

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

            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            updateResult.CanDownloadLabel.ShouldBeTrue(); // has address
        }

        [Test][Retry(2)]
        public void Given_LawOfficerTypeId__should_NOT_change_the_LawOfficer()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.LawOfficerType = new SemanticDropDownListModel
            {
                SelectedValue = new DropDownListItemModel(LawOfficerType.GetAll().First(x => x.Key != model.LawOfficerType.SelectedValue?.Key).Key, null)
            };
            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            updateResult.LawOfficerType.SelectedValue?.Key.ShouldBeEqualTo(model.LawOfficerType.SelectedValue?.Key); // original
        }

        [Test][Retry(2)]
        public void Given_CountyId_changes__should_NOT_change_the_LawOfficer()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var county = TestObjects.NewCounty;
            createResult.County= new DropDownListModel
            {
                SelectedValue = new KeyValue(county.Id, null)
            };
            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            updateResult.County.SelectedValue?.Id.ShouldBeEqualTo(model.County.SelectedValue?.Id??0); // original
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DateLastUpdated()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            updateResult.DateLastUpdated.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedBy()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            updateResult.LastUpdatedBy.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.Address = new AngularUsAddressModel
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

            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            updateResult.Address.ShouldBeEqualToAddress(createResult.Address);
        }

        [Test][Retry(2)]
        public void Given_Fax__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.Fax = new AngularPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };
            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Fax)).Result;
            updateResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.Phone = new AngularPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };
            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Phone)).Result;
            updateResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            updateResult.Id.ShouldBeEqualTo(createResult.Id);
            updateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_ContactName__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.ContactName = "Bob";
            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            updateResult.ContactName.ShouldBeEqualTo(createResult.ContactName);
        }

        [Test][Retry(2)]
        public void Given_DeputyName__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.DeputyName = "Mary";
            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            updateResult.DeputyName.ShouldBeEqualTo(createResult.DeputyName);
        }

        [Test][Retry(2)]
        public void Given_Comment__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.Comment = "Call Mary";
            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            updateResult.Comment.ShouldBeEqualTo(createResult.Comment);
        }

        [Test][Retry(2)]
        public void Given_IsServiceOfficer__should_populate_the_value_in_the_result()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            createResult.IsServiceOfficer = true;
            var updateResult = SubcutaneousLawOfficersControllerWrapper.Update(createResult);
            updateResult.IsServiceOfficer.ShouldBeEqualTo(createResult.IsServiceOfficer);
        }
    }
}