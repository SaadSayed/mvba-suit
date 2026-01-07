using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_Angular
{
    [TestFixture]
    public class BankruptcyPropertyAccountEditTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
    {
        [Test][Retry(2)]
        public void Given_Tax_Record_with_null_delinquency_date_should_set_the_delinquency_date_to_February_1st_of_the_year_after_the_tax_year_and_save_the_Tax_Record()
        {
            var subjurisdiction = TestObjects.AnySubjurisdiction;
            const int taxYear = 2009;
            const decimal baseTax = 121.50m;
            var jurisdiction = TestObjects.AnyJurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "ABC123")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, null)
                .Update();

            var taxRecords = Repository.GetAll<BankruptcyTaxRecord>().ToList();
            taxRecords.Count.ShouldBeEqualTo(1);
            var tractTaxRecord = taxRecords.First();
            tractTaxRecord.Subjurisdiction.ShouldBeEqualTo(subjurisdiction);
            tractTaxRecord.TaxYear.ShouldBeEqualTo(taxYear);
            tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
            tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear));
        }

        [Test][Retry(2)]
        public void Given_a_property_account_model_should_not_save_estimated_taxes_if_there_are_no_prior_year_taxes()
        {
            var subjurisdiction = TestObjects.AnySubjurisdiction;
            var delinquencyDate = new DateTime(2011, 8, 29);
            const int taxYear = 2010;
            const decimal baseTax = 121.50m;
            var jurisdiction = TestObjects.AnyJurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "ABC123")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, delinquencyDate)
                .Update()
                .SaveEstimatedTaxes(taxYear + 4, "There are no 2013 taxes to use for estimation.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_an_Account_Number_with_leading_whitespace__should_trim_the_whitespace()
        {
            // ReSharper disable InconsistentNaming
            const string accountNumber_1 = "abc123";
            var jurisdiction_1 = TestObjects.AnyJurisdiction;

            const string accountNumber_2 = " \t\r\nzzz888";
            // ReSharper restore InconsistentNaming

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = accountNumber_1)
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction_1, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .Set(x => x.AccountNumber = accountNumber_2)
                .Update();

            var bankruptcyPropertyAccount = Repository.GetAll<BankruptcyPropertyAccount>().Single();
            bankruptcyPropertyAccount.AccountNumber.ShouldBeEqualTo("zzz888");
        }

        [Test][Retry(2)]
        public void Given_an_Account_Number_with_trailing_whitespace__should_trim_the_whitespace()
        {
            // ReSharper disable InconsistentNaming
            const string accountNumber_1 = "abc123";
            var jurisdiction_1 = TestObjects.AnyJurisdiction;

            const string accountNumber_2 = "zzz888 \t\r\n";
            // ReSharper restore InconsistentNaming

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = accountNumber_1)
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction_1, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .Set(x => x.AccountNumber = accountNumber_2)
                .Update();

            var tractPropertyAccount = Repository.GetAll<BankruptcyPropertyAccount>().Single();
            tractPropertyAccount.AccountNumber.ShouldBeEqualTo("zzz888");
        }

        [Test][Retry(2)]
        public void Given_fully_populated_Tax_Record_should_save_the_Tax_Record()
        {
            var subjurisdiction = TestObjects.AnySubjurisdiction;
            var delinquencyDate = new DateTime(2011, 8, 29);
            const int taxYear = 2010;
            const decimal baseTax = 121.50m;
            var jurisdiction = TestObjects.AnyJurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "ABC123")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, delinquencyDate)
                .Update();

            var taxRecords = Repository.GetAll<BankruptcyTaxRecord>().ToList();
            taxRecords.Count.ShouldBeEqualTo(1);
            var tractTaxRecord = taxRecords.First();
            tractTaxRecord.Subjurisdiction.ShouldBeEqualTo(subjurisdiction);
            tractTaxRecord.TaxYear.ShouldBeEqualTo(taxYear);
            tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
            tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(delinquencyDate);
        }

        [Test][Retry(2)]
        public void Given_fully_populated_Tax_Record_should_save_the_Tax_Record_only_once()
        {
            var subjurisdiction = TestObjects.AnySubjurisdiction;
            var delinquencyDate = new DateTime(2011, 8, 29);
            const int taxYear = 2010;
            const decimal baseTax = 121.50m;
            var jurisdiction = TestObjects.AnyJurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "ABC123")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, delinquencyDate)
                .Update()
                .Update();

            var taxRecords = Repository.GetAll<BankruptcyTaxRecord>().ToList();
            taxRecords.Count.ShouldBeEqualTo(1);
            var tractTaxRecord = taxRecords.First();
            tractTaxRecord.Subjurisdiction.ShouldBeEqualTo(subjurisdiction);
            tractTaxRecord.TaxYear.ShouldBeEqualTo(taxYear);
            tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
            tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(delinquencyDate);
        }

        [Test][Retry(2)]
        public void Given_fully_populated_Tax_Record_with_future_tax_year_should_save_the_Tax_Record()
        {
            var subjurisdiction = TestObjects.AnySubjurisdiction;
            var delinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2014);
            const int taxYear = 2014;
            const decimal baseTax = 121.50m;
            var jurisdiction = TestObjects.AnyJurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "ABC123")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, delinquencyDate)
                .Update();

            var taxRecords = Repository.GetAll<BankruptcyTaxRecord>().ToList();
            taxRecords.Count.ShouldBeEqualTo(1);
            var tractTaxRecord = taxRecords.First();
            tractTaxRecord.Subjurisdiction.ShouldBeEqualTo(subjurisdiction);
            tractTaxRecord.TaxYear.ShouldBeEqualTo(taxYear);
            tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
            tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(delinquencyDate);
        }

        [Test][Retry(2)]
        public void Given_fully_populated_Tax_Record_with_x_year_should_save_the_estimated_taxes_for_x_plus_one_year()
        {
            var subjurisdiction = TestObjects.AnySubjurisdiction;
            var delinquencyDate = new DateTime(2011, 8, 29);
            const int taxYear = 2010;
            const decimal baseTax = 121.50m;
            const int estimatedTaxYear = taxYear + 1;
            var jurisdiction = TestObjects.AnyJurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "ABC123")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, delinquencyDate)
                .Update()
                .SaveEstimatedTaxes(estimatedTaxYear);

            var taxRecords = Repository.GetAll<BankruptcyTaxRecord>().OrderBy(x => x.TaxYear).ToList();
            taxRecords.Count.ShouldBeEqualTo(2);
            taxRecords.First().TaxYear.ShouldBeEqualTo(taxYear);
            taxRecords.Last().TaxYear.ShouldBeEqualTo(estimatedTaxYear);
        }

        [Test][Retry(2)]
        public void Should_be_able_to_change_all_Property_Account_fields()
        {
            // ReSharper disable InconsistentNaming
            const string accountNumber_1 = "abc123";
            const string geoNumber_1 = "nspojd";
            var propertyAccountType_1 = PropertyAccountType.Real;
            var jurisdiction_1 = TestObjects.AnyJurisdiction;

            const string accountNumber_2 = "zzz888";
            const string geoNumber_2 = "adasdas";
            var propertyAccountType_2 = PropertyAccountType.Personal;
            var jurisdiction_2 = TestObjects.GetOrCreateJurisdiction();
            // ReSharper restore InconsistentNaming

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = accountNumber_1)
                .Set(x => x.GeoNumber = geoNumber_1)
                .Set(x => x.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(propertyAccountType_1))
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction_1, false))
                .Save()
                .Set(x => x.AccountNumber = accountNumber_2)
                .Set(x => x.GeoNumber = geoNumber_2)
                .Set(x => x.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(propertyAccountType_2))
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction_2, false))
                .Update();

            var tractPropertyAccount = Repository.GetAll<BankruptcyPropertyAccount>().Single();
            tractPropertyAccount.AccountNumber.ShouldBeEqualTo(accountNumber_2);
            tractPropertyAccount.GeoNumber.ShouldBeEqualTo(geoNumber_2);
            tractPropertyAccount.AccountType.ShouldBeEqualTo(propertyAccountType_2);
            tractPropertyAccount.Jurisdiction.ShouldBeEqualTo(jurisdiction_2);

            tractPropertyAccount.BankruptcyTract.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Should_be_able_to_delete_a_Property_Account()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "abc123")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .Delete();

            Repository.GetAll<BankruptcyPropertyAccount>().Count.ShouldBeEqualTo(0);
        }
    }
}