using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[TestFixture]
	public class TractTaxRecordTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Given_a_tax_record_to_delete_should_delete_it()
		{
			var subjurisdiction = TestObjects.AnySubjurisdiction;
			var delinquencyDate = new DateTime(2011, 8, 29);
			const int taxYear = 2009;
			const decimal baseTax = 121.50m;
			TaxRecordAngularModel taxRecordModel = null;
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
				.GetTaxRecordModel(subjurisdiction, taxYear, m => taxRecordModel = m)
				.DeleteTaxRecord(taxRecordModel);

			var taxRecords = Repository.GetAll<TractTaxRecord>().ToList();
			taxRecords.Count.ShouldBeEqualTo(0);
		}

		[Test][Retry(2)]
		public void Given_a_tax_record_is_updated_should_update_totals()
		{
			var subjurisdiction = TestObjects.AnySubjurisdiction;
			var delinquencyDate = new DateTime(2011, 8, 29);
			const int taxYear = 2009;
			const decimal baseTax = 121.50m;
			const decimal newBaseTax = 21.50m;
			TaxRecordAngularModel taxRecordModel = null;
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
				.GetTaxRecordModel(subjurisdiction, taxYear, m => taxRecordModel = m)
				.CalculateTotalDue(taxRecordModel, newBaseTax);
		}

		[Test][Retry(2)]
		public void Given_a_tax_year_should_delete_all_tax_records_for_that_year()
		{
			var subjurisdiction = TestObjects.AnySubjurisdiction;
			var delinquencyDate = new DateTime(2011, 8, 29);
			const int taxYear = 2009;
			const decimal baseTax1 = 121.50m;
			const decimal baseTax2 = 21.50m;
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
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax1, delinquencyDate)
				.Update()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax2, delinquencyDate)
				.Update()
				.DeleteForTaxYear(taxYear);

			var taxRecords = Repository.GetAll<TractTaxRecord>().ToList();
			taxRecords.Count.ShouldBeEqualTo(0);
		}
	}
}