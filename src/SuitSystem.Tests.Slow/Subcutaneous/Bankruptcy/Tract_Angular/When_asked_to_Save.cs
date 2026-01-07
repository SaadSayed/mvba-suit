using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_Angular
{
    [TestFixture]
    public class When_asked_to_Save : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
    {
        private BankruptcyCase _bankruptcyCase;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            _bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = SubcutaneousBankruptcyTractControllerWrapper.New(_bankruptcyCase.Id.ToString());

            SubcutaneousBankruptcyTractControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_AccountNumber__should_return_an_error_alert()
        {
            var model = SubcutaneousBankruptcyTractControllerWrapper.New(_bankruptcyCase.Id.ToString());
            Common.SetRequiredFields(model, _bankruptcyCase);

            model.AccountNumber = null;

            SubcutaneousBankruptcyTractControllerWrapper.Save(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields__should_return_a_success_alert()
        {
            var model = SubcutaneousBankruptcyTractControllerWrapper.New(_bankruptcyCase.Id.ToString());
            Common.SetRequiredFields(model, _bankruptcyCase);

            SubcutaneousBankruptcyTractControllerWrapper.Save(model);
        }
        [Test][Retry(2)]
        public void Can_save_fully_populated_BankruptcyTract_with_bidirectional_link_to_Defendant()
        {
            const string accountNumber = "AN12312";
            const string legalDescription = "legal goo";
            const string assessedName = "joe bob";
            var propertyAccountType = PropertyAccountType.Real;
            const string careOf = "Mary";
            const string street = "123 Main";
            const string city = "Austin";
            var state = State.Texas;
            const string zipCode = "78787";
            const string zipPlus = "1212";

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Set(x => x.AccountNumber = accountNumber)
                .Set(x => x.LegalDescription = legalDescription)
                .Set(x => x.AssessedName = assessedName)
                .Set(x => x.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(propertyAccountType))
                .Set(x => x.SitusAddress.CareOf = careOf)
                .Set(x => x.SitusAddress.Street = street)
                .Set(x => x.SitusAddress.City = city)
                .Set(x => x.SitusAddress.State.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(state))
                .Set(x => x.SitusAddress.ZipCode = zipCode)
                .Set(x => x.SitusAddress.ZipPlus = zipPlus)
                .Save();

            var tracts = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyTract>().ToList();

            tracts.Count.ShouldBeEqualTo(1);
            var tract = tracts.First();
            tract.AccountNumber.ShouldBeEqualTo(accountNumber);
            tract.LegalDescription.ShouldBeEqualTo(legalDescription);
            tract.AssessedName.ShouldBeEqualTo(assessedName);
            tract.AccountType.ShouldBeEqualTo(propertyAccountType);
            tract.SitusAddress.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            tract.SitusAddress.CareOf.ShouldBeEqualTo(careOf);
            tract.SitusAddress.Street.ShouldBeEqualTo(street);
            tract.SitusAddress.City.ShouldBeEqualTo(city);
            tract.SitusAddress.State.ShouldBeEqualTo(state);
            tract.SitusAddress.ZipCode.ShouldBeEqualTo(zipCode);
            tract.SitusAddress.ZipPlus.ShouldBeEqualTo(zipPlus);
        }

        [Test][Retry(2)]
        public void Can_save_minimal_BankruptcyTract()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save();

            var tracts = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyTract>().ToList();

            tracts.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void When_the_Account_Number_has_leading_whitespace__should_trim_the_whitespace()
        {
            const string accountNumber = " \t\r\nAN12312";
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Set(x => x.AccountNumber = accountNumber)
                .Save();

            var tract = Repository.GetAll<BankruptcyTract>().Single();
            tract.AccountNumber.ShouldBeEqualTo("AN12312");
        }

        [Test][Retry(2)]
        public void When_the_Account_Number_has_trailing_whitespace__should_trim_the_whitespace()
        {
            const string accountNumber = "AN12312 \t\r\n";
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Set(x => x.AccountNumber = accountNumber)
                .Save();

            var tract = Repository.GetAll<BankruptcyTract>().Single();
            tract.AccountNumber.ShouldBeEqualTo("AN12312");
        }
        [Test][Retry(2)]
        public void Can_save_fully_populated_BankruptcyTract()
        {
            const string accountNumber = "AN12312";
            const string legalDescription = "legal goo";
            const string assessedName = "joe bob";
            var propertyAccountType = PropertyAccountType.Real;
            const string careOf = "Mary";
            const string street = "123 Main";
            const string city = "Austin";
            var state = State.Texas;
            const string zipCode = "78787";
            const string zipPlus = "1212";

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Set(x => x.AccountNumber = accountNumber)
                .Set(x => x.LegalDescription = legalDescription)
                .Set(x => x.AssessedName = assessedName)
                .Set(x => x.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(propertyAccountType))
                .Set(x => x.SitusAddress.CareOf = careOf)
                .Set(x => x.SitusAddress.Street = street)
                .Set(x => x.SitusAddress.City = city)
                .Set(x => x.SitusAddress.State.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(state))
                .Set(x => x.SitusAddress.ZipCode = zipCode)
                .Set(x => x.SitusAddress.ZipPlus = zipPlus)
                .Save();

            var tracts = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyTract>().ToList();

            tracts.Count.ShouldBeEqualTo(1);
            var tract = tracts.First();
            tract.AccountNumber.ShouldBeEqualTo(accountNumber);
            tract.LegalDescription.ShouldBeEqualTo(legalDescription);
            tract.AssessedName.ShouldBeEqualTo(assessedName);
            tract.AccountType.ShouldBeEqualTo(propertyAccountType);
            tract.SitusAddress.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            tract.SitusAddress.CareOf.ShouldBeEqualTo(careOf);
            tract.SitusAddress.Street.ShouldBeEqualTo(street);
            tract.SitusAddress.City.ShouldBeEqualTo(city);
            tract.SitusAddress.State.ShouldBeEqualTo(state);
            tract.SitusAddress.ZipCode.ShouldBeEqualTo(zipCode);
            tract.SitusAddress.ZipPlus.ShouldBeEqualTo(zipPlus);
        }

    }
}