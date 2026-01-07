using System;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Answers
{
    [TestFixture]
    public class When_asked_to_Save : SubcutaneousIntegrationTestBase
    {
        private Defendant _defendant;
        private string _caseIdentifier;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            (_defendant, _caseIdentifier) = Common.CreateCaseAndDefendant();
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);

            SubcutaneousAnswersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_selected_Defendants__should_return_an_error_alert()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);

            model.AnswerDefendants.Clear();

            SubcutaneousAnswersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_Attorney_Name__should_return_an_error_alert()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);

            model.Attorney.Name = null;

            SubcutaneousAnswersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields__should_return_a_success_alert()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);

            SubcutaneousAnswersControllerWrapper.Save(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_and_AdLitemAppointmentDate_year_is_before_MinDateYear__should_return_an_error_alert()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.AdLitemAppointmentDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 1, 1);

            SubcutaneousAnswersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_and_AdLitemAppointmentDate_year_equals_MinDateYear__should_return_a_success_alert()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.AdLitemAppointmentDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear, 1, 1);

            SubcutaneousAnswersControllerWrapper.Save(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_and_AnswerDate_year_is_before_MinDateYear__should_return_an_error_alert()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.AnswerDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 1, 1);

            SubcutaneousAnswersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_and_AnswerDate_year_equals_MinDateYear__should_return_a_success_alert()
        {
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);
            model.AnswerDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear, 1, 1);

            SubcutaneousAnswersControllerWrapper.Save(model); // implicit
        }
    }
}