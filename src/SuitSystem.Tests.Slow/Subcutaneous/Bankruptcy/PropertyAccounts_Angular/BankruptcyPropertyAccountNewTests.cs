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
	public class BankruptcyPropertyAccountNewTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Given_an_Account_Number_and_Jurisdiction_should_save()
		{
			const string accountNumber = "abc123";
			var jurisdiction =TestObjects.AnyJurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewBankruptcy()
				.Save()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = accountNumber)
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
				.Save();

			var tractPropertyAccount = Repository.GetAll<BankruptcyPropertyAccount>().Single();
			tractPropertyAccount.BankruptcyTract.ShouldNotBeNull();
			tractPropertyAccount.AccountNumber.ShouldBeEqualTo(accountNumber);
			tractPropertyAccount.Jurisdiction.ShouldBeEqualTo(TestObjects.AnyJurisdiction);
		}

		[Test][Retry(2)]
		public void Given_an_Account_Number_with_leading_whitespace__should_trim_the_whitespace()
		{
			const string accountNumber = " \t\r\nabc123";
			var jurisdiction =TestObjects.AnyJurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewBankruptcy()
				.Save()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = accountNumber)
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
				.Save();

			var tractPropertyAccount = Repository.GetAll<BankruptcyPropertyAccount>().Single();
			tractPropertyAccount.AccountNumber.ShouldBeEqualTo("abc123");
		}

		[Test][Retry(2)]
		public void Given_an_Account_Number_with_trailing_whitespace__should_trim_the_whitespace()
		{
			const string accountNumber = "abc123 \t\r\n";
			var jurisdiction =TestObjects.AnyJurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewBankruptcy()
				.Save()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = accountNumber)
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
				.Save();

			var tractPropertyAccount = Repository.GetAll<BankruptcyPropertyAccount>().Single();
			tractPropertyAccount.AccountNumber.ShouldBeEqualTo("abc123");
		}

		[Test][Retry(2)]
		public void Given_fully_populated_form_should_save_all_values()
		{
			const string accountNumber = "abc123";
			const string geoNumber = "nspojd";
			var propertyAccountType = PropertyAccountType.Real;
			var jurisdiction =TestObjects.AnyJurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewBankruptcy()
				.Save()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = accountNumber)
				.Set(x => x.GeoNumber = geoNumber)
				.Set(x => x.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(propertyAccountType))
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
				.Save();

			var tractPropertyAccount = Repository.GetAll<BankruptcyPropertyAccount>().Single();
			tractPropertyAccount.AccountNumber.ShouldBeEqualTo(accountNumber);
			tractPropertyAccount.GeoNumber.ShouldBeEqualTo(geoNumber);
			tractPropertyAccount.AccountType.ShouldBeEqualTo(propertyAccountType);
			tractPropertyAccount.Jurisdiction.ShouldBeEqualTo(TestObjects.AnyJurisdiction);

			tractPropertyAccount.BankruptcyTract.ShouldNotBeNull();
		}

		[Test][Retry(2)]
		public void Given_only_a_selected_Jurisdiction_should_require_an_Account_Number()
		{
			var jurisdiction =TestObjects.AnyJurisdiction;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewBankruptcy()
				.Save()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = null)
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
				.Save("Account Number is required.", false);
		}

		[Test][Retry(2)]
		public void Given_only_an_Account_Number_should_require_a_Jurisdiction_to_be_chosen()
		{
			const string accountNumber = "abc123";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewBankruptcy()
				.Save()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = accountNumber)
				.Set(x => x.Jurisdiction.SelectedValue = new KeyValue())
				.Save("Jurisdiction is required.", false);
		}
	}
}