using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.TaxRecord
{
	[TestFixture]
	public class BankruptcyTaxRecordTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Given_a_tax_record_to_delete_should_delete_it()
		{
			var subjurisdiction =TestObjects.AnySubjurisdiction;
			var delinquencyDate = new DateTime(2011, 8, 29);
			const int taxYear = 2009;
			const decimal baseTax = 121.50m;
			TaxRecordAngularModel taxRecordModel = null;
			var jurisdiction =TestObjects.AnyJurisdiction;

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
				.GetModel(subjurisdiction, taxYear, m => taxRecordModel = m)
				.DeleteTaxRecord(taxRecordModel);

			var taxRecords = Repository.GetAll<BankruptcyTaxRecord>().ToList();
			taxRecords.Count.ShouldBeEqualTo(0);
		}

		[Test][Retry(2)]
		public void Given_a_tax_record_is_changed_should_save_updated_base_taxes()
		{
			var subjurisdiction =TestObjects.AnySubjurisdiction;
			var delinquencyDate = new DateTime(2011, 8, 29);
			const int taxYear = 2009;
			const decimal baseTax = 121.50m;
			const decimal newBaseTax = 21.50m;
			TaxRecordAngularModel taxRecordModel = null;
			var jurisdiction =TestObjects.AnyJurisdiction;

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
				.UpdateBaseTax(subjurisdiction.Id, taxYear, newBaseTax)
				.GetModel(subjurisdiction, taxYear, m => taxRecordModel = m);

			var taxRecord = Repository.TryGet(new GetBankruptcyTaxRecordBySubjurisdictionKeyAndTaxYear(taxRecordModel.Key));
			taxRecord.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
			taxRecord.BaseTax.ShouldBeEqualTo(newBaseTax);
		}

		[Test][Retry(2)]
		public void Given_a_tax_year_should_delete_all_tax_records_for_that_year()
		{
			var subjurisdiction =TestObjects.AnySubjurisdiction;
			var delinquencyDate = new DateTime(2011, 8, 29);
			const int taxYear = 2009;
			const decimal baseTax1 = 121.50m;
			const decimal baseTax2 = 21.50m;
			var jurisdiction =TestObjects.AnyJurisdiction;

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
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax1, delinquencyDate)
				.Update()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax2, delinquencyDate)
				.Update()
				.DeleteForTaxYear(taxYear);

			var taxRecords = Repository.GetAll<BankruptcyTaxRecord>().ToList();
			taxRecords.Count.ShouldBeEqualTo(0);
		}
	}
}