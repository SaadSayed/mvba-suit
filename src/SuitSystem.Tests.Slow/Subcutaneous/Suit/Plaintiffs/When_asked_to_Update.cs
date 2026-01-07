using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Plaintiffs
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {
        private SuitCasePartyModel _saved;
        private string _caseIdentifier;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            (_, _caseIdentifier) = Common.CreateCaseAndPlaintiff();
            var model = SubcutaneousPlaintiffsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousPlaintiffsControllerWrapper.Save(model);
            model.Id = saveResult.Id;
            _saved = model;
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_Name__should_NOT_return_an_error_alert()
        {
            _saved.Name = null;

            SubcutaneousPlaintiffsControllerWrapper.Update(_saved, expectSuccess: true);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields__should_return_a_success_alert()
        {
            _saved.Attorney.Name += "x";

            SubcutaneousPlaintiffsControllerWrapper.Update(_saved); // implicit
        }

        [Test][Retry(2)]
        public void Given_Attorney_BarNumber_is_changed__should_populate_the_model()
        {
            _saved.Attorney.BarNumber = "8740109";

            var updated = SubcutaneousPlaintiffsControllerWrapper.Update(_saved);
            updated.Attorney.BarNumber.ShouldNotBeNull();
            updated.Attorney.BarNumber.ShouldBeEqualTo(_saved.Attorney.BarNumber);
        }

        [Test][Retry(2)]
        public void Given_Attorney_FirmName_is_changed__should_populate_the_model()
        {
            _saved.Attorney.FirmName = "MVBA";

            var updated = SubcutaneousPlaintiffsControllerWrapper.Update(_saved);
            updated.Attorney.FirmName.ShouldNotBeNull();
            updated.Attorney.FirmName.ShouldBeEqualTo(_saved.Attorney.FirmName);
        }

        [Test][Retry(2)]
        public void Given_Attorney_Email_is_changed__should_populate_the_model()
        {
            _saved.Attorney.Email = "a@b.com";

            var updated = SubcutaneousPlaintiffsControllerWrapper.Update(_saved);
            updated.Attorney.Email.ShouldNotBeNull();
            updated.Attorney.Email.ShouldBeEqualTo(_saved.Attorney.Email);
        }

        [Test][Retry(2)]
        public void Given_Attorney_EFileTexasServiceContactGuid_is_changed__should_populate_the_model()
        {
            _saved.Attorney.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();

            var updated = SubcutaneousPlaintiffsControllerWrapper.Update(_saved);
            updated.Attorney.EFileTexasServiceContactGuid.ShouldNotBeNull();
            updated.Attorney.EFileTexasServiceContactGuid.ShouldBeEqualTo(_saved.Attorney.EFileTexasServiceContactGuid);
        }

        [Test][Retry(2)]
        public void Given_Attorney_EFileTexasServiceContactEmail_is_changed__should_populate_the_model()
        {
            _saved.Attorney.EFileTexasServiceContactEmail = "b@c.com";

            var updated = SubcutaneousPlaintiffsControllerWrapper.Update(_saved);
            updated.Attorney.EFileTexasServiceContactEmail.ShouldNotBeNull();
            updated.Attorney.EFileTexasServiceContactEmail.ShouldBeEqualTo(_saved.Attorney.EFileTexasServiceContactEmail);
        }

        [Test][Retry(2)]
        public void Given_Attorney_Phone_is_changed__should_populate_the_model()
        {
            _saved.Attorney.Phone = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var updated = SubcutaneousPlaintiffsControllerWrapper.Update(_saved);
            updated.Attorney.Phone.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            updated.Attorney.Phone.ShouldBeEqualToPhone(_saved.Attorney.Phone);
        }

        [Test][Retry(2)]
        public void Given_Attorney_Fax_is_changed__should_populate_the_model()
        {
            _saved.Attorney.Fax = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var updated = SubcutaneousPlaintiffsControllerWrapper.Update(_saved);
            updated.Attorney.Fax.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            updated.Attorney.Fax.ShouldBeEqualToPhone(_saved.Attorney.Fax);
        }

        [Test][Retry(2)]
        public void Given_Attorney_Address_is_changed__should_populate_the_model()
        {
            _saved.Attorney.Address = new AngularUsAddressModel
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

            var updated = SubcutaneousPlaintiffsControllerWrapper.Update(_saved);
            updated.Attorney.Address.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            updated.Attorney.Address.ShouldBeEqualToAddress(_saved.Attorney.Address);
        }
    }
}