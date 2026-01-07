using System;
using System.Linq;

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
    public class When_asked_to_Edit : SubcutaneousIntegrationTestBase
    {
        private Defendant _defendant;
        private string _caseIdentifier;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            (_defendant, _caseIdentifier) = Common.CreateCaseAndDefendant();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);

            var saveResult = SubcutaneousAnswersControllerWrapper.Save(model);

            var saved = SubcutaneousAnswersControllerWrapper.Edit(saveResult.Id);
            saved.Attorney.ShouldNotBeNull();
            saved.Attorney.Name.ShouldBeEqualTo(model.Attorney.Name);
            saved.AnswerDefendants.Count.ShouldBeEqualTo(1);
            saved.AnswerDefendants.First().Key.ShouldBeEqualTo(model.AnswerDefendants.First().Key);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_AnswerType__should_populate_the_model()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.AnswerType = new SemanticDropDownListModel
            {
                SelectedValue = GetAnswerTypesDropDownList.GetItem(AnswerType.AdLitem)
            };

            var saved = SubcutaneousAnswersControllerWrapper.Save(model);
            saved.AnswerType.ShouldNotBeNull();
            saved.AnswerType.SelectedValue?.Key.ShouldBeEqualTo(model.AnswerType.SelectedValue.Key);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_AnswerDate__should_populate_the_model()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.AnswerDate = new DateTime(2022, 10, 21);

            var saved = SubcutaneousAnswersControllerWrapper.Save(model);
            saved.AnswerDate.ShouldNotBeNull();
            // ReSharper disable once PossibleInvalidOperationException
            saved.AnswerDate.Value.Date.ShouldBeEqualTo(model.AnswerDate.Value.Date);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_AdLitemAppointmentDate__should_populate_the_model()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.AdLitemAppointmentDate = new DateTime(2022, 10, 21);

            var saved = SubcutaneousAnswersControllerWrapper.Save(model);
            saved.AdLitemAppointmentDate.ShouldNotBeNull();
            // ReSharper disable once PossibleInvalidOperationException
            saved.AdLitemAppointmentDate.Value.Date.ShouldBeEqualTo(model.AdLitemAppointmentDate.Value.Date);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_BarNumber__should_populate_the_model()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.Attorney.BarNumber = "8740109";

            var saved = SubcutaneousAnswersControllerWrapper.Save(model);
            saved.Attorney.BarNumber.ShouldNotBeNull();
            saved.Attorney.BarNumber.ShouldBeEqualTo(model.Attorney.BarNumber);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_FirmName__should_populate_the_model()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.Attorney.FirmName = "MVBA";

            var saved = SubcutaneousAnswersControllerWrapper.Save(model);
            saved.Attorney.FirmName.ShouldNotBeNull();
            saved.Attorney.FirmName.ShouldBeEqualTo(model.Attorney.FirmName);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_Email__should_populate_the_model()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.Attorney.Email = "a@b.com";

            var saved = SubcutaneousAnswersControllerWrapper.Save(model);
            saved.Attorney.Email.ShouldNotBeNull();
            saved.Attorney.Email.ShouldBeEqualTo(model.Attorney.Email);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_EFileTexasServiceContactGuid__should_populate_the_model()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.Attorney.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();

            var saved = SubcutaneousAnswersControllerWrapper.Save(model);
            saved.Attorney.EFileTexasServiceContactGuid.ShouldNotBeNull();
            saved.Attorney.EFileTexasServiceContactGuid.ShouldBeEqualTo(model.Attorney.EFileTexasServiceContactGuid);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_EFileTexasServiceContactEmail__should_populate_the_model()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.Attorney.EFileTexasServiceContactEmail = "b@c.com";

            var saved = SubcutaneousAnswersControllerWrapper.Save(model);
            saved.Attorney.EFileTexasServiceContactEmail.ShouldNotBeNull();
            saved.Attorney.EFileTexasServiceContactEmail.ShouldBeEqualTo(model.Attorney.EFileTexasServiceContactEmail);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_Phone__should_populate_the_model()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.Attorney.Phone = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var saved = SubcutaneousAnswersControllerWrapper.Save(model);
            saved.Attorney.Phone.ShouldBeEqualToPhone(model.Attorney.Phone);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_Fax__should_populate_the_model()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.Attorney.Fax = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var saved = SubcutaneousAnswersControllerWrapper.Save(model);
            saved.Attorney.Fax.ShouldBeEqualToPhone(model.Attorney.Fax);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Attorney_Address__should_populate_the_model()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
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

            var saved = SubcutaneousAnswersControllerWrapper.Save(model);
            saved.Attorney.Address.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            saved.Attorney.Address.ShouldBeEqualToAddress(model.Attorney.Address);
        }
    }
}