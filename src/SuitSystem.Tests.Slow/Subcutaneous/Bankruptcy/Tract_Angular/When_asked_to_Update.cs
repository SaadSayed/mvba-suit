using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_Angular
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
    {
        private BankruptcyTractAngularModel _saved;
        private BankruptcyCase _bankruptcyCase;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            _bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
            var model = SubcutaneousBankruptcyTractControllerWrapper.New(_bankruptcyCase.Id.ToString());
            Common.SetRequiredFields(model, _bankruptcyCase);

            var saveResult = SubcutaneousBankruptcyTractControllerWrapper.Save(model);
            model.Id = saveResult.Id;
            _saved = model;
        }

        // [Test][Retry(2)]
        // public void Given_all_required_fields_except_Jurisdiction__should_return_an_error_alert()
        // {
        //     _saved.Jurisdiction = null;
        //
        //     var saveResult = SubcutaneousBankruptcyTractControllerWrapper.Update(_saved);
        //     saveResult.IsError().ShouldBeTrue();
        // }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_AccountNumber__should_return_an_error_alert()
        {
            _saved.AccountNumber = null;

            SubcutaneousBankruptcyTractControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields__should_return_a_success_alert()
        {
            SubcutaneousBankruptcyTractControllerWrapper.Update(_saved); // implicit
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_is_changed__should_populate_the_model()
        {
            _saved.AccountNumber = Guid.NewGuid().ToString();

            var updated = SubcutaneousBankruptcyTractControllerWrapper.Update(_saved);
            updated.AccountNumber.ShouldBeEqualTo(_saved.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_PropertyType_is_changed__should_populate_the_model()
        {
            _saved.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Oil);

            var updated = SubcutaneousBankruptcyTractControllerWrapper.Update(_saved);
            updated.PropertyType.SelectedValue?.Key.ShouldBeEqualTo(_saved.PropertyType.SelectedValue?.Key);
        }

        [Test][Retry(2)]
        public void When_the_Account_Number_has_leading_whitespace__should_trim_the_whitespace()
        {
            const string accountNumber = " \t\r\nabc123";
            _saved.AccountNumber = accountNumber;

            var updated = SubcutaneousBankruptcyTractControllerWrapper.Update(_saved);
            updated.AccountNumber.ShouldBeEqualTo("abc123");
        }

        [Test][Retry(2)]
        public void When_the_Account_Number_has_trailing_whitespace__should_trim_the_whitespace()
        {
            const string accountNumber = "abc123 \t\r\n";
            _saved.AccountNumber = accountNumber;

            var updated = SubcutaneousBankruptcyTractControllerWrapper.Update(_saved);
            updated.AccountNumber.ShouldBeEqualTo("abc123");
        }
    }
}