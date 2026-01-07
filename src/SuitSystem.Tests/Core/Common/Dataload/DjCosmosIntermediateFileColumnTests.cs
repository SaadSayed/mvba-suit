using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload
{
	[TestFixture]
	public class DjCosmosIntermediateFileColumnTests
	{
		[Test][Retry(2)]
		public void Should_be_no_gaps_in_column_indexes()
		{
			var columns = MapoutFileColumn.GetAll().ToList();
			var expect = Enumerable.Range(0, columns.Count).ToHashSet();
			foreach (var column in columns)
			{
				expect.Remove(column.ColumnIndex);
			}

			var missing = expect.Select(x=>x.ToString()).Join(", ");
			missing.ShouldBeEqualTo("");
		}

		[Test][Retry(2)]
		public void Should_be_no_duplicate_keys()
		{
			var columns = MapoutFileColumn.GetAll().ToList();
			var seen = new HashSet<string>();
			foreach (var column in columns)
			{
				if (!seen.Add(column.Key.ToLower()))
				{
					Assert.Fail("key "+column.Key+" is a duplicate");
				}
			}
		}
		[Test][Retry(2)]
		public void Should_be_no_duplicate_indexes()
		{
			var columns = MapoutFileColumn.GetAll().ToList();
			var seen = new HashSet<int>();
			foreach (var column in columns)
			{
				if (!seen.Add(column.ColumnIndex))
				{
					Assert.Fail("index "+column.ColumnIndex+" is a duplicate");
				}
			}
		}

		[Test][Retry(2)]
		public void Given_Id_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.Id.SetValue(target, input);
			target.Id.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_TaxRollKey_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.TaxRollKey.SetValue(target, input);
			target.TaxRollKey.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_JurisdictionKey_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.JurisdictionCode.SetValue(target, input);
			target.JurisdictionCode.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_TaxType_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.TaxType.SetValue(target, input);
			target.PropertyType.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_AccountNumber_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.AccountNumber.SetValue(target, input);
			target.AccountNumber.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_GeoNumber_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.GeoNumber.SetValue(target, input);
			target.GeoNumber.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_SubjurisdictionCode_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.SubjurisdictionCode.SetValue(target, input);
			target.SubjurisdictionCode.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_TaxYear_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.TaxYear.SetValue(target, input);
			target.TaxYear.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_Name1_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.Name1.SetValue(target, input);
			target.Name1.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_Name2_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.Name2.SetValue(target, input);
			target.Name2.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_MailingAddress1_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.MailingAddress1.SetValue(target, input);
            Debug.Assert(!(target.MailingAddress is null));
            target.MailingAddress.Street.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_MailingAddress2_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.MailingAddress2.SetValue(target, input);
            Debug.Assert(!(target.MailingAddress is null));
            target.MailingAddress.CareOf.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_MailingAddressCity_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.MailingAddressCity.SetValue(target, input);
            Debug.Assert(!(target.MailingAddress is null));
            target.MailingAddress.City.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_MailingAddressState_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.MailingAddressState.SetValue(target, input);
            Debug.Assert(!(target.MailingAddress is null));
            target.MailingAddress.State.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_MailingAddressZipCode_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.MailingAddressZipCode.SetValue(target, input);
            Debug.Assert(!(target.MailingAddress is null));
            target.MailingAddress.ZipCode.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_MailingAddressZipPlus_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.MailingAddressZipPlus.SetValue(target, input);
            Debug.Assert(!(target.MailingAddress is null));
            target.MailingAddress.ZipPlus.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_ReturnIndicator_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.ReturnIndicator.SetValue(target, input);
			target.ReturnIndicator.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_LegalPropertyDescription_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.LegalPropertyDescription.SetValue(target, input);
			target.LegalDescription.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_HoldIndicator_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.HoldIndicator.SetValue(target, input);
			target.HoldIndicator.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_SitusAddress1_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.SitusAddress1.SetValue(target, input);
            Debug.Assert(!(target.SitusAddress is null));
            target.SitusAddress.Street.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_SitusAddress2_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.SitusAddress2.SetValue(target, input);
            Debug.Assert(!(target.SitusAddress is null));
            target.SitusAddress.CareOf.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_SitusAddressCity_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.SitusAddressCity.SetValue(target, input);
            Debug.Assert(!(target.SitusAddress is null));
            target.SitusAddress.City.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_SitusAddressState_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.SitusAddressState.SetValue(target, input);
            Debug.Assert(!(target.SitusAddress is null));
            target.SitusAddress.State.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_SitusAddressZipCode_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.SitusAddressZipCode.SetValue(target, input);
            Debug.Assert(!(target.SitusAddress is null));
            target.SitusAddress.ZipCode.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_SitusAddressZipPlus_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.SitusAddressZipPlus.SetValue(target, input);
            Debug.Assert(!(target.SitusAddress is null));
            target.SitusAddress.ZipPlus.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_OriginalTax_is_used__should_populate_the_associated_field()
		{
			const decimal input = 121.53m;
			var target = new MapoutFileRecord();
			MapoutFileColumn.OriginalTax.SetValue(target, input.ToString());
			target.OriginalTax.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_MaintenanceOperationsTax_is_used__should_populate_the_associated_field()
		{
			const decimal input = 121.53m;
			var target = new MapoutFileRecord();
			MapoutFileColumn.MaintenanceOperationsTax.SetValue(target, input.ToString());
			target.MaintenanceOperationsTax.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_InterestSinkingTax_is_used__should_populate_the_associated_field()
		{
			const decimal input = 121.53m;
			var target = new MapoutFileRecord();
			MapoutFileColumn.InterestSinkingTax.SetValue(target, input.ToString());
			target.InterestSinkingTax.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_BaseTax_is_used__should_populate_the_associated_field()
		{
			const decimal input = 121.53m;
			var target = new MapoutFileRecord();
			MapoutFileColumn.BaseTax.SetValue(target, input.ToString());
			target.BaseTax.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_Comment_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.Comment.SetValue(target, input);
			target.Comment.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_SueIndicator_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.SueIndicator.SetValue(target, input);
			target.SueIndicator.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_CancelIndicator_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.CancelIndicator.SetValue(target, input);
			target.CancelIndicator.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_PaidIndicator_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.PaidIndicator.SetValue(target, input);
			target.PaidIndicator.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_Cause_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.Cause.SetValue(target, input);
			target.Cause.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_Bankruptcy_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.Bankruptcy.SetValue(target, input);
			target.Bankruptcy.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_JurisCause_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.JurisCause.SetValue(target, input);
			target.JurisCause.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_RollbackSupIndicator_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.RollbackSupIndicator.SetValue(target, input);
			target.RollbackSupIndicator.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_RollbackSupDate_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.RollbackSupDate.SetValue(target, input);
			target.RollbackSupDate.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_JudgmentDate_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.JudgmentDate.SetValue(target, input);
			target.JudgmentDate.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_LastPersonToUpdate_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.LastPersonToUpdate.SetValue(target, input);
			target.LastPersonToUpdate.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_LastUpdate_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.FileDate.SetValue(target, input);
			target.FileDate.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_Acres_is_used__should_populate_the_associated_field()
		{
			const decimal input = 121.5345m;
			var target = new MapoutFileRecord();
			MapoutFileColumn.Acres.SetValue(target, input.ToString());
            Debug.Assert(!(target.LegalInfo is null));
            target.LegalInfo.Acres.ShouldBeEqualTo(input);
		}
		
		[Test][Retry(2)]
		public void Given_Tract_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.Tract.SetValue(target, input);
            Debug.Assert(!(target.LegalInfo is null));
            target.LegalInfo.Tract.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_Block_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.Block.SetValue(target, input);
            Debug.Assert(!(target.LegalInfo is null));
            target.LegalInfo.Block.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_Lot_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.Lot.SetValue(target, input);
            Debug.Assert(!(target.LegalInfo is null));
            target.LegalInfo.Lot.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_Addition_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.Addition.SetValue(target, input);
            Debug.Assert(!(target.LegalInfo is null));
            target.LegalInfo.Addition.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_MineralInterest_is_used__should_populate_the_associated_field()
		{
			const decimal input = 121.538732m;
			var target = new MapoutFileRecord();
			MapoutFileColumn.MineralInterest.SetValue(target, input.ToString());
            Debug.Assert(!(target.LegalInfo is null));
            target.LegalInfo.MineralInterest.ShouldBeEqualTo(input);
		}
		
		[Test][Retry(2)]
		public void Given_TypeInterest_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.TypeInterest.SetValue(target, input);
            Debug.Assert(!(target.LegalInfo is null));
            target.LegalInfo.TypeInterest.ShouldBeEqualTo(input);
		}
		
		[Test][Retry(2)]
		public void Given_DecimalInterest_is_used__should_populate_the_associated_field()
		{
			const decimal input = 121.538732m;
			var target = new MapoutFileRecord();
			MapoutFileColumn.DecimalInterest.SetValue(target, input.ToString());
            Debug.Assert(!(target.LegalInfo is null));
            target.LegalInfo.DecimalInterest.ShouldBeEqualTo(input);
		}
		
		
		[Test][Retry(2)]
		public void Given_LeaseType_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.LeaseType.SetValue(target, input);
            Debug.Assert(!(target.LegalInfo is null));
            target.LegalInfo.LeaseType.ShouldBeEqualTo(input);
		}
		
		[Test][Retry(2)]
		public void Given_MineralLeaseNumber_is_used__should_populate_the_associated_field()
		{
			const string input = "121a-6";
			var target = new MapoutFileRecord();
			MapoutFileColumn.MineralLeaseNumber.SetValue(target, input);
            Debug.Assert(!(target.LegalInfo is null));
            target.LegalInfo.MineralLeaseNumber.ShouldBeEqualTo(input);
		}
		
		[Test][Retry(2)]
		public void Given_Receipt_is_used__should_populate_the_associated_field()
		{
			const string input = "a";
			var target = new MapoutFileRecord();
			MapoutFileColumn.Receipt.SetValue(target, input);
			target.Receipt.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_JudgmentFromYear_is_used__should_populate_the_associated_field()
		{
			const string input = "1955";
			var target = new MapoutFileRecord();
			MapoutFileColumn.JudgmentFromYear.SetValue(target, input);
			target.JudgmentFromYear.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_JudgmentToYear_is_used__should_populate_the_associated_field()
		{
			const string input = "2018";
			var target = new MapoutFileRecord();
			MapoutFileColumn.JudgmentToYear.SetValue(target, input);
			target.JudgmentToYear.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_PayoutYear_is_used__should_populate_the_associated_field()
		{
			const string input = "99";
			var target = new MapoutFileRecord();
			MapoutFileColumn.PayoutYear.SetValue(target, input);
			target.PayoutYear.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_PayoutMonth_is_used__should_populate_the_associated_field()
		{
			const string input = "12";
			var target = new MapoutFileRecord();
			MapoutFileColumn.PayoutMonth.SetValue(target, input);
			target.PayoutMonth.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_PayoutDay_is_used__should_populate_the_associated_field()
		{
			const string input = "31";
			var target = new MapoutFileRecord();
			MapoutFileColumn.PayoutDay.SetValue(target, input);
			target.PayoutDay.ShouldBeEqualTo(input);
		}
		[Test][Retry(2)]
		public void Given_Law3311Flag_is_used__should_populate_the_associated_field()
		{
			const string input = "Y";
			var target = new MapoutFileRecord();
			MapoutFileColumn.Law3311Flag.SetValue(target, input);
			target.Law3311Flag.ShouldBeEqualTo(input);
		}

	}
}