using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[TestFixture]
	public class TractPropertyAccountEditTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Given_Tax_Record_with_null_delinquency_date_should_set_the_delinquency_date_to_February_1st_of_the_year_after_the_tax_year_and_save_the_Tax_Record()
		{
			var subjurisdiction = TestObjects.AnySubjurisdiction;
			const int taxYear = 2009;
			const decimal baseTax = 121.50m;
			var jurisdiction = TestObjects.AnyJurisdiction;

			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = "ABC123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, null)
				.Update();

			var taxRecords = Repository.GetAll<TractTaxRecord>().ToList();
			taxRecords.Count.ShouldBeEqualTo(1);
			var tractTaxRecord = taxRecords.First();
			tractTaxRecord.Subjurisdiction.ShouldBeEqualTo(subjurisdiction);
			tractTaxRecord.TaxYear.ShouldBeEqualTo(taxYear);
			tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
			tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear));
		}

		[Test][Retry(2)]
		public void Given_an_Account_Number_with_leading_whitespace__should_trim_the_whitespace()
		{
// ReSharper disable InconsistentNaming
			const string accountNumber_1 = "abc123";
			var jurisdiction_1 = TestObjects.AnyJurisdiction;

			const string accountNumber_2 = " \t\r\nzzz888";
			// ReSharper restore InconsistentNaming

			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = accountNumber_1)
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction_1, false))
				.Save()
				.Set(x => x.AccountNumber = accountNumber_2)
				.Update();

			var tractPropertyAccount = Repository.GetAll<TractPropertyAccount>().Single();
			tractPropertyAccount.AccountNumber.ShouldBeEqualTo("zzz888");
		}

		[Test][Retry(2)]
		public void Given_an_Account_Number_with_trailing_whitespace__should_trim_the_whitespace()
		{
// ReSharper disable InconsistentNaming
			const string accountNumber_1 = "abc123";
			var jurisdiction_1 = TestObjects.AnyJurisdiction;

			const string accountNumber_2 = "zzz888 \t\r\n";
			// ReSharper restore InconsistentNaming

			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = accountNumber_1)
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction_1, false))
				.Save()
				.Set(x => x.AccountNumber = accountNumber_2)
				.Update();

			var tractPropertyAccount = Repository.GetAll<TractPropertyAccount>().Single();
			tractPropertyAccount.AccountNumber.ShouldBeEqualTo("zzz888");
		}

		[Test][Retry(2)]
		public void Given_fully_populated_Tax_Record_should_save_the_Tax_Record()
		{
			var subjurisdiction = TestObjects.AnySubjurisdiction;
			var delinquencyDate = new DateTime(2011, 8, 29);
			const int taxYear = 2009;
			const decimal baseTax = 121.50m;
			var jurisdiction = TestObjects.AnyJurisdiction;

			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = "ABC123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, delinquencyDate)
				.Update();

			var taxRecords = Repository.GetAll<TractTaxRecord>().ToList();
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
			const int taxYear = 2009;
			const decimal baseTax = 121.50m;
			var jurisdiction = TestObjects.AnyJurisdiction;

			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = "ABC123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, delinquencyDate)
				.Update()
				.Update();

			var taxRecords = Repository.GetAll<TractTaxRecord>().ToList();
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
			var delinquencyDate = new DateTime(2011, 8, 29);
			var taxYear = DateTime.Now.AddYears(20).Year;
			const decimal baseTax = 121.50m;
			var jurisdiction = TestObjects.AnyJurisdiction;

			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = "ABC123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, delinquencyDate)
				.Update();

			var taxRecords = Repository.GetAll<TractTaxRecord>().ToList();
			taxRecords.Count.ShouldBeEqualTo(1);
			var tractTaxRecord = taxRecords.First();
			tractTaxRecord.Subjurisdiction.ShouldBeEqualTo(subjurisdiction);
			tractTaxRecord.TaxYear.ShouldBeEqualTo(taxYear);
			tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
			tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(delinquencyDate);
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

			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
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

			var tractPropertyAccount = Repository.GetAll<TractPropertyAccount>().Single();
			tractPropertyAccount.AccountNumber.ShouldBeEqualTo(accountNumber_2);
			tractPropertyAccount.GeoNumber.ShouldBeEqualTo(geoNumber_2);
			tractPropertyAccount.AccountType.ShouldBeEqualTo(propertyAccountType_2);
			tractPropertyAccount.Jurisdiction.ShouldBeEqualTo(jurisdiction_2);

			tractPropertyAccount.Tract.ShouldNotBeNull();
		}

		[Test][Retry(2)]
		public void Should_be_able_to_delete_a_Property_Account_if_the_Case_has_not_been_filed()
		{
			var jurisdiction = TestObjects.AnyJurisdiction;
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = "abc123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
				.Save()
				.Delete();

			Repository.GetAll<TractPropertyAccount>().Count.ShouldBeEqualTo(0);
		}

		[Test][Retry(2)]
		public void Should_not_be_able_to_delete_a_Property_Account_once_the_Case_has_been_filed()
		{
			var jurisdiction = TestObjects.AnyJurisdiction;
			var court = TestObjects.AnyCourt;
			var accountWrapper = Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = "abc123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
				.Save();

			accountWrapper
				.ReturnToCase()
                .Edit()
				.Set(x => x.CauseNumber = "cause")
				.Set(x => x.FileDate = new DateTime(2011, 7, 27))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Update();

			accountWrapper
				.Delete(DeleteTractPropertyAccountByIdAngular.CannotDeletePropertyAccountBecauseTheCaseHasBeenFiledMessage, false, 422);
		}
	}
}