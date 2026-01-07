using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Answers
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {
        private AnswerModel _saved;
        private Defendant _defendant;
        private string _caseIdentifier;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            (_defendant, _caseIdentifier) = Common.CreateCaseAndDefendant();
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);

            var saveResult = SubcutaneousAnswersControllerWrapper.Save(model);
            model.Id = saveResult.Id;
            _saved = model;
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_selected_Defendants__should_return_an_error_alert()
        {
            _saved.AnswerDefendants.Clear();

            SubcutaneousAnswersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_Attorney_Name__should_return_an_error_alert()
        {
            _saved.Attorney.Name = null;

            SubcutaneousAnswersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields__should_return_a_success_alert()
        {
            _saved.Attorney.Name += "x";

            SubcutaneousAnswersControllerWrapper.Update(_saved); // implicit
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_and_AdLitemAppointmentDate_year_is_before_MinDateYear__should_return_an_error_alert()
        {
            _saved.AdLitemAppointmentDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 1, 1);

            SubcutaneousAnswersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_and_AdLitemAppointmentDate_year_equals_MinDateYear__should_return_a_success_alert()
        {
            _saved.AdLitemAppointmentDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear, 1, 1);

            SubcutaneousAnswersControllerWrapper.Update(_saved); // implicit
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_and_AnswerDate_year_is_before_MinDateYear__should_return_an_error_alert()
        {
            _saved.AnswerDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 1, 1);

            SubcutaneousAnswersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_and_AnswerDate_year_equals_MinDateYear__should_return_a_success_alert()
        {
            _saved.AnswerDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear, 1, 1);

            SubcutaneousAnswersControllerWrapper.Update(_saved); // implicit
        }

        [Test][Retry(2)]
        public void Given_AnswerType_is_changed__should_populate_the_model()
        {
            _saved.AnswerType = new SemanticDropDownListModel
            {
                SelectedValue = GetAnswerTypesDropDownList.GetItem(AnswerType.Disclaimer)
            };

            var updated = SubcutaneousAnswersControllerWrapper.Update(_saved);
            updated.AnswerType.ShouldNotBeNull();
            updated.AnswerType.SelectedValue?.Key.ShouldBeEqualTo(_saved.AnswerType.SelectedValue.Key);
        }

        [Test][Retry(2)]
        public void Given_AnswerDate_is_changed__should_populate_the_model()
        {
            _saved.AnswerDate = new DateTime(2022, 10, 21);

            var updated = SubcutaneousAnswersControllerWrapper.Update(_saved);
            updated.AnswerDate.ShouldNotBeNull();
            // ReSharper disable once PossibleInvalidOperationException
            updated.AnswerDate.Value.Date.ShouldBeEqualTo(_saved.AnswerDate.Value.Date);
        }

        [Test][Retry(2)]
        public void Given_AdLitemAppointmentDate_is_changed__should_populate_the_model()
        {
            _saved.AdLitemAppointmentDate = new DateTime(2022, 10, 21);

            var updated = SubcutaneousAnswersControllerWrapper.Update(_saved);
            updated.AdLitemAppointmentDate.ShouldNotBeNull();
            // ReSharper disable once PossibleInvalidOperationException
            updated.AdLitemAppointmentDate.Value.Date.ShouldBeEqualTo(_saved.AdLitemAppointmentDate.Value.Date);
        }

        [Test][Retry(2)]
        public void Given_Attorney_BarNumber_is_changed__should_populate_the_model()
        {
            _saved.Attorney.BarNumber = "8740109";

            var updated = SubcutaneousAnswersControllerWrapper.Update(_saved);
            updated.Attorney.BarNumber.ShouldNotBeNull();
            updated.Attorney.BarNumber.ShouldBeEqualTo(_saved.Attorney.BarNumber);
        }

        [Test][Retry(2)]
        public void Given_Attorney_FirmName_is_changed__should_populate_the_model()
        {
            _saved.Attorney.FirmName = "MVBA";

            var updated = SubcutaneousAnswersControllerWrapper.Update(_saved);
            updated.Attorney.FirmName.ShouldNotBeNull();
            updated.Attorney.FirmName.ShouldBeEqualTo(_saved.Attorney.FirmName);
        }

        [Test][Retry(2)]
        public void Given_Attorney_Email_is_changed__should_populate_the_model()
        {
            _saved.Attorney.Email = "a@b.com";

            var updated = SubcutaneousAnswersControllerWrapper.Update(_saved);
            updated.Attorney.Email.ShouldNotBeNull();
            updated.Attorney.Email.ShouldBeEqualTo(_saved.Attorney.Email);
        }

        [Test][Retry(2)]
        public void Given_Attorney_EFileTexasServiceContactGuid_is_changed__should_populate_the_model()
        {
            _saved.Attorney.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();

            var updated = SubcutaneousAnswersControllerWrapper.Update(_saved);
            updated.Attorney.EFileTexasServiceContactGuid.ShouldNotBeNull();
            updated.Attorney.EFileTexasServiceContactGuid.ShouldBeEqualTo(_saved.Attorney.EFileTexasServiceContactGuid);
        }

        [Test][Retry(2)]
        public void Given_Attorney_EFileTexasServiceContactEmail_is_changed__should_populate_the_model()
        {
            _saved.Attorney.EFileTexasServiceContactEmail = "b@c.com";

            var updated = SubcutaneousAnswersControllerWrapper.Update(_saved);
            updated.Attorney.EFileTexasServiceContactEmail.ShouldNotBeNull();
            updated.Attorney.EFileTexasServiceContactEmail.ShouldBeEqualTo(_saved.Attorney.EFileTexasServiceContactEmail);
        }

        [Test][Retry(2)]
        public void Given_Attorney_Phone_is_changed__should_populate_the_model()
        {
            _saved.Attorney.Phone = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var updated = SubcutaneousAnswersControllerWrapper.Update(_saved);
            updated.Attorney.Phone.ShouldBeEqualToPhone(_saved.Attorney.Phone);
        }

        [Test][Retry(2)]
        public void Given_Attorney_Fax_is_changed__should_populate_the_model()
        {
            _saved.Attorney.Fax = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var updated = SubcutaneousAnswersControllerWrapper.Update(_saved);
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

            var updated = SubcutaneousAnswersControllerWrapper.Update(_saved);
            updated.Attorney.Address.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            updated.Attorney.Address.ShouldBeEqualToAddress(_saved.Attorney.Address);
        }
    }
}