using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Intervenors
{
    [TestFixture]
    public class When_asked_to_Edit : SubcutaneousIntegrationTestBase
    {
        private string _caseIdentifier;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            (_, _caseIdentifier) = Common.CreateCaseAndIntervenor();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = SubcutaneousIntervenorsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousIntervenorsControllerWrapper.Save(model);

            var saved = SubcutaneousIntervenorsControllerWrapper.Edit(saveResult.Id);
            saved.Attorney.ShouldNotBeNull();
            saved.Attorney.Name.ShouldBeEqualTo(model.Attorney.Name);
        }

        [Test][Retry(2)]
        public void Given_item_with_Client__should_populate_the_model()
        {
            var model = SubcutaneousIntervenorsControllerWrapper.New(_caseIdentifier);
            var client = TestObjects.AnySubjurisdiction;
            model.MvbaClient = new DropDownListModel
            {
                SelectedValue = new KeyValue
                {
                    Key = client.Id.ToString()
                }
            };

            var saveResult = SubcutaneousIntervenorsControllerWrapper.Save(model);

            var saved = SubcutaneousIntervenorsControllerWrapper.Edit(saveResult.Id);
            saved.MvbaClient.SelectedValue?.Key.ShouldBeEqualTo(client.Id.ToString());
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_BarNumber__should_populate_the_model()
        {
            var model = SubcutaneousIntervenorsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);
            model.Attorney.BarNumber = "8740109";

            var saved = SubcutaneousIntervenorsControllerWrapper.Save(model);
            saved.Attorney.BarNumber.ShouldNotBeNull();
            saved.Attorney.BarNumber.ShouldBeEqualTo(model.Attorney.BarNumber);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_FirmName__should_populate_the_model()
        {
            var model = SubcutaneousIntervenorsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);
            model.Attorney.FirmName = "MVBA";

            var saved = SubcutaneousIntervenorsControllerWrapper.Save(model);
            saved.Attorney.FirmName.ShouldNotBeNull();
            saved.Attorney.FirmName.ShouldBeEqualTo(model.Attorney.FirmName);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_Email__should_populate_the_model()
        {
            var model = SubcutaneousIntervenorsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);
            model.Attorney.Email = "a@b.com";

            var saved = SubcutaneousIntervenorsControllerWrapper.Save(model);
            saved.Attorney.Email.ShouldNotBeNull();
            saved.Attorney.Email.ShouldBeEqualTo(model.Attorney.Email);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_EFileTexasServiceContactGuid__should_populate_the_model()
        {
            var model = SubcutaneousIntervenorsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);
            model.Attorney.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();

            var saved = SubcutaneousIntervenorsControllerWrapper.Save(model);
            saved.Attorney.EFileTexasServiceContactGuid.ShouldNotBeNull();
            saved.Attorney.EFileTexasServiceContactGuid.ShouldBeEqualTo(model.Attorney.EFileTexasServiceContactGuid);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_EFileTexasServiceContactEmail__should_populate_the_model()
        {
            var model = SubcutaneousIntervenorsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);
            model.Attorney.EFileTexasServiceContactEmail = "b@c.com";

            var saved = SubcutaneousIntervenorsControllerWrapper.Save(model);
            saved.Attorney.EFileTexasServiceContactEmail.ShouldNotBeNull();
            saved.Attorney.EFileTexasServiceContactEmail.ShouldBeEqualTo(model.Attorney.EFileTexasServiceContactEmail);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_Phone__should_populate_the_model()
        {
            var model = SubcutaneousIntervenorsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);
            model.Attorney.Phone = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var saved = SubcutaneousIntervenorsControllerWrapper.Save(model);
            saved.Attorney.Phone.ShouldBeEqualToPhone(model.Attorney.Phone);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_Fax__should_populate_the_model()
        {
            var model = SubcutaneousIntervenorsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);
            model.Attorney.Fax = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var saved = SubcutaneousIntervenorsControllerWrapper.Save(model);
            saved.Attorney.Fax.ShouldBeEqualToPhone(model.Attorney.Fax);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_Address__should_populate_the_model()
        {
            var model = SubcutaneousIntervenorsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);
            model.Attorney.Address = new AngularUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new SemanticDropDownListModel
                {
                    SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                },
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var saved = SubcutaneousIntervenorsControllerWrapper.Save(model);
            saved.Attorney.Address.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            saved.Attorney.Address.ShouldBeEqualToAddress(model.Attorney.Address);
        }
    }
}