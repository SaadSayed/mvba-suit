using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[TestFixture]
	public class TractCoPlaintiffTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Given_a_co_plaintiff_amount_for_a_year_should_add_it_to_co_plaintiff()
		{
			const string accountNumber = "abc123";
			var coPlaintiffAmountType = TestObjects.AnyCommonCoPlaintiffAmountType;
			var delinquencyDate = new DateTime(2011, 8, 29);
			var year = delinquencyDate.Year;
			const decimal baseAmount = 121.50m;

			Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
                    .ReturnToCase()
                    .NewTract()
			        .Save()
			        .NewCoPlaintiff()
			        .Set(x => x.AccountNumber = accountNumber)
					.SelectACommonCoPlaintiff()
			        .Save()
			        .NewCoPlaintiffAmount(coPlaintiffAmountType, year, delinquencyDate, baseAmount)
			        .Update();

			var tractCoPlaintiffAmounts = Repository.GetAll<TractCoPlaintiffAmount>().ToList();
			tractCoPlaintiffAmounts.Count.ShouldBeEqualTo(1);
			var tractCoPlaintiffAmount = tractCoPlaintiffAmounts.First();
			tractCoPlaintiffAmount.CommonCoPlaintiffAmountType.ShouldBeEqualTo(coPlaintiffAmountType);
			tractCoPlaintiffAmount.Year.ShouldBeEqualTo(year);
			tractCoPlaintiffAmount.BaseAmount.ShouldBeEqualTo(baseAmount);
			tractCoPlaintiffAmount.DelinquencyDate.ShouldBeEqualTo(delinquencyDate);
		}

		[Test][Retry(2)]
		public void Given_a_co_plaintiff_amount_for_a_year_should_add_it_to_co_plaintiff_only_once()
		{
			const string accountNumber = "abc123";
			var coPlaintiffAmountType = TestObjects.AnyCommonCoPlaintiffAmountType;
			var delinquencyDate = new DateTime(2011, 8, 29);
			var year = delinquencyDate.Year;
			const decimal baseAmount = 121.50m;

			Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
                    .ReturnToCase()
                    .NewTract()
			        .Save()
			        .NewCoPlaintiff()
			        .Set(x => x.AccountNumber = accountNumber)
					.SelectACommonCoPlaintiff()
			        .Save()
			        .NewCoPlaintiffAmount(coPlaintiffAmountType, year, delinquencyDate, baseAmount)
			        .Update();

			var tractCoPlaintiffAmounts = Repository.GetAll<TractCoPlaintiffAmount>().ToList();
			tractCoPlaintiffAmounts.Count.ShouldBeEqualTo(1);
			var tractCoPlaintiffAmount = tractCoPlaintiffAmounts.First();
			tractCoPlaintiffAmount.CommonCoPlaintiffAmountType.ShouldBeEqualTo(coPlaintiffAmountType);
			tractCoPlaintiffAmount.Year.ShouldBeEqualTo(year);
			tractCoPlaintiffAmount.BaseAmount.ShouldBeEqualTo(baseAmount);
			tractCoPlaintiffAmount.DelinquencyDate.ShouldBeEqualTo(delinquencyDate);
		}

		[Test][Retry(2)]
		public void Given_a_co_plaintiff_amount_to_update_should_update_base_amount()
		{
			var coPlaintiffAmountType = TestObjects.AnyCommonCoPlaintiffAmountType;
			var delinquencyDate = new DateTime(2011, 8, 29);
			var year = delinquencyDate.Year;
			const decimal baseAmount = 121.50m;
			const decimal newBaseAmount = 21.50m;
			TractCoPlaintiffAmountModel2 tractCoPlaintiffAmountModel = null;

			Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
                    .ReturnToCase()
                    .NewTract()
			        .Save()
			        .NewCoPlaintiff()
			        .Set(x => x.AccountNumber = "ABC123")
			        .SelectACommonCoPlaintiff()
			        .Save()
			        .NewCoPlaintiffAmount(coPlaintiffAmountType, year, delinquencyDate, baseAmount)
			        .Update()
			        .GetModel(coPlaintiffAmountType, year, m => tractCoPlaintiffAmountModel = m)
			        .UpdateAmounts(tractCoPlaintiffAmountModel, newBaseAmount)
					.Update();

			var taxRecord = Repository.TryGet<TractCoPlaintiffAmount>(tractCoPlaintiffAmountModel.Id);
			taxRecord.ShouldNotBeNull();
			// ReSharper disable PossibleNullReferenceException
			taxRecord.BaseAmount.ShouldBeEqualTo(newBaseAmount);
			// ReSharper restore PossibleNullReferenceException
		}

		[Test][Retry(2)]
		public void Given_a_tract_co_plaintiff_amount_should_delete_all_tract_co_plaintiff_amounts_for_that_year()
		{
			const string accountNumber = "abc123";
			var coPlaintiffAmountType = TestObjects.AnyCommonCoPlaintiffAmountType;
			var delinquencyDate = new DateTime(2011, 8, 29);
			var year = delinquencyDate.Year;
			const decimal baseAmount1 = 121.50m;

			Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
                    .ReturnToCase()
                    .NewTract()
			        .Save()
			        .NewCoPlaintiff()
			        .Set(x => x.AccountNumber = accountNumber)
					.SelectACommonCoPlaintiff()
			        .Save()
			        .NewCoPlaintiffAmount(coPlaintiffAmountType, year, delinquencyDate, baseAmount1)
			        .Update()
			        .DeleteForYear(year);

			var tractCoPlaintiffAmounts = Repository.GetAll<TractCoPlaintiffAmount>().ToList();
			tractCoPlaintiffAmounts.Count.ShouldBeEqualTo(0);
		}

		[Test][Retry(2)]
		public void Given_a_tract_co_plaintiff_amount_to_delete_should_delete_it()
		{
			const string accountNumber = "abc123";
			var coPlaintiffAmountType = TestObjects.AnyCommonCoPlaintiffAmountType;
			var delinquencyDate = new DateTime(2011, 8, 29);
			var year = delinquencyDate.Year;
			const decimal baseAmount = 121.50m;
			TractCoPlaintiffAmountModel2 tractCoPlaintiffAmountModel = null;

			Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
                    .ReturnToCase()
                    .NewTract()
			        .Save()
			        .NewCoPlaintiff()
			        .Set(x => x.AccountNumber = accountNumber)
					.SelectACommonCoPlaintiff()
			        .Save()
			        .NewCoPlaintiffAmount(coPlaintiffAmountType, year, delinquencyDate, baseAmount)
			        .Update()
			        .GetModel(coPlaintiffAmountType, year, m => tractCoPlaintiffAmountModel = m)
			        .Delete(tractCoPlaintiffAmountModel);

			var taxRecords = Repository.GetAll<TractTaxRecord>().ToList();
			taxRecords.Count.ShouldBeEqualTo(0);
		}

		[Test][Retry(2)]
		public void Given_an_Account_Number_and_CommonCoPlaintiff_should_save()
		{
			const string accountNumber = "abc123";

			Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
                    .ReturnToCase()
                    .NewTract()
			        .Save()
			        .NewCoPlaintiff()
			        .Set(x => x.AccountNumber = accountNumber)
					.SelectACommonCoPlaintiff()
			        .Save();

			var tractCoPlaintiff = Repository.GetAll<TractCoPlaintiff>().Single();
			tractCoPlaintiff.Tract.ShouldNotBeNull();
			tractCoPlaintiff.AccountNumber.ShouldBeEqualTo(accountNumber);
			tractCoPlaintiff.CommonCoPlaintiff.ShouldBeEqualTo(TestObjects.AnyCommonCoPlaintiff);
		}
	}
}