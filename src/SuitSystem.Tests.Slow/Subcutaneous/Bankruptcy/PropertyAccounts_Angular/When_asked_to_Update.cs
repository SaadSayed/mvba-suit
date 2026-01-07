using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_Angular
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {
        private BankruptcyPropertyAccountAngularModel _saved;
        private BankruptcyTract _bankruptcyTract;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            _bankruptcyTract = Common.CreateCaseAndTract();
            var model = SubcutaneousBankruptcyPropertyAccountControllerWrapper.New(_bankruptcyTract.Id.ToString());
            Common.SetRequiredFields(model, _bankruptcyTract);

            var saveResult = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Save(model);
            model.Id = saveResult.Id;
            _saved = model;
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_Jurisdiction__should_return_an_error_alert()
        {
            _saved.Jurisdiction = null;

            SubcutaneousBankruptcyPropertyAccountControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_AccountNumber__should_return_an_error_alert()
        {
            _saved.AccountNumber = null;

            SubcutaneousBankruptcyPropertyAccountControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields__should_return_a_success_alert()
        {
            SubcutaneousBankruptcyPropertyAccountControllerWrapper.Update(_saved); // implicit
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_is_changed__should_populate_the_model()
        {
            _saved.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(TestObjects.GetOrCreateJurisdiction());

            var updated = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Update(_saved);
            updated.Jurisdiction.SelectedValue?.Key.ShouldBeEqualTo(_saved.Jurisdiction.SelectedValue?.Key);
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_is_changed__should_populate_the_model()
        {
            _saved.AccountNumber = Guid.NewGuid().ToString();

            var updated = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Update(_saved);
            updated.AccountNumber.ShouldBeEqualTo(_saved.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_GeoNumber_is_changed__should_populate_the_model()
        {
            _saved.GeoNumber = Guid.NewGuid().ToString();

            var updated = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Update(_saved);
            updated.GeoNumber.ShouldBeEqualTo(_saved.GeoNumber);
        }

        [Test][Retry(2)]
        public void Given_PropertyType_is_changed__should_populate_the_model()
        {
            _saved.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Oil);

            var updated = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Update(_saved);
            updated.PropertyType.SelectedValue?.Key.ShouldBeEqualTo(_saved.PropertyType.SelectedValue?.Key);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_but_the_Tract_is_deactivated__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyTractControllerWrapper.Deactivate(new DeactivateBankruptcyTractAngular.Request { Id = _saved.TractId.ToString() });
            SubcutaneousBankruptcyPropertyAccountControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_and_a_tax_record_to_add__should_return_a_success_alert()
        {
            _saved.AddTaxRecords = new List<TaxRecordAngularModel>
            {
                Common.CreateTaxRecord()
            };
            var saveResult = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Update(_saved);
            saveResult.TaxRecords.Count.ShouldBeEqualTo(3); // record + subtotal + total
            var taxRecord = saveResult.TaxRecords.First(x=>!x.IsSubTotal && !x.IsTotal);
            taxRecord.TaxYear.ShouldBeEqualTo(_saved.AddTaxRecords.First().TaxYear);
            taxRecord.BaseTax.ShouldBeEqualTo(_saved.AddTaxRecords.First().BaseTax);
            taxRecord.SubjurisdictionId.ShouldBeEqualTo(_saved.AddTaxRecords.First().SubjurisdictionId);
        }
    }
}