using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload
{
	[TestFixture]
	public class DjCosmosIntermediateFileReaderTests
	{
		[Test][Retry(2)]
		public void Given_a_record__Should_return_a_populated_account()
		{
			const string input = @"""1"",""000010"",""L233S1"",""R"",""000000010090"",""0007-0849-0020"",""903"",""2017"",""FRANKENS HTI LTD"",""%JAMES & NORA ROSS"",""215 COLONIAL HILL DRIVE"",""%P O BOX 421013"",""Lufkin"",""TX"",""75901"",""115"",""Y"",""ABST 0007 SUR 1 BLK N2 CCSD & RGNG RR CO, ACRES 672.384"",""O"",""A"",""B"",""C"",""D"",""E"",""F"",""121.53"",""106.94"",""13.71"",""120.65"",""TAX DEFERRAL"",""G"",""H"",""Q"",""30609"",""TX13245"",""23456"",""S"",""0000000"",""02/20/2018"",""B20"",""2/19/2018"",""121.5432"",""I"",""J"",""K"",""L"",""1.234579"",""M"",""2.345678"",""N"",""231a-6"",""P"",""1943"",""1999"",""99"",""12"",""31"",""T""";
			var stream = new MemoryStream(Encoding.ASCII.GetBytes(input));
			var result = ReadFromMapoutFile.ReadFrom(stream).ToList();
			result.Count.ShouldBeEqualTo(1);
			var account = result.Single();
			account.Id.ShouldBeEqualTo("1");
			account.TaxRollKey.ShouldBeEqualTo("000010");
			account.JurisdictionCode.ShouldBeEqualTo("L233S1");
			account.PropertyType.ShouldBeEqualTo("R");
			account.AccountNumber.ShouldBeEqualTo("000000010090");
			account.GeoNumber.ShouldBeEqualTo("0007-0849-0020");
			account.SubjurisdictionCode.ShouldBeEqualTo("903");
			account.TaxYear.ShouldBeEqualTo("2017");
			account.Name1.ShouldBeEqualTo("FRANKENS HTI LTD");
			account.Name2.ShouldBeEqualTo("%JAMES & NORA ROSS");
            Debug.Assert(!(account.MailingAddress is null));
            account.MailingAddress.Street.ShouldBeEqualTo("215 COLONIAL HILL DRIVE");
			account.MailingAddress.CareOf.ShouldBeEqualTo("%P O BOX 421013");
			account.MailingAddress.City.ShouldBeEqualTo("Lufkin");
			account.MailingAddress.State.ShouldBeEqualTo("TX");
			account.MailingAddress.ZipCode.ShouldBeEqualTo("75901");
			account.MailingAddress.ZipPlus.ShouldBeEqualTo("115");
			account.ReturnIndicator.ShouldBeEqualTo("Y");
			account.LegalDescription.ShouldBeEqualTo("ABST 0007 SUR 1 BLK N2 CCSD & RGNG RR CO, ACRES 672.384");
			account.HoldIndicator.ShouldBeEqualTo("O");
            Debug.Assert(!(account.SitusAddress is null));
            account.SitusAddress.Street.ShouldBeEqualTo("A");
			account.SitusAddress.CareOf.ShouldBeEqualTo("B");
			account.SitusAddress.City.ShouldBeEqualTo("C");
			account.SitusAddress.State.ShouldBeEqualTo("D");
			account.SitusAddress.ZipCode.ShouldBeEqualTo("E");
			account.SitusAddress.ZipPlus.ShouldBeEqualTo("F");
			account.OriginalTax.ShouldBeEqualTo(121.53m);
			account.MaintenanceOperationsTax.ShouldBeEqualTo(106.94m);
			account.InterestSinkingTax.ShouldBeEqualTo(13.71m);
			account.BaseTax.ShouldBeEqualTo(120.65m);
			account.Comment.ShouldBeEqualTo("TAX DEFERRAL");
			account.SueIndicator.ShouldBeEqualTo("G");
			account.CancelIndicator.ShouldBeEqualTo("H");
			account.PaidIndicator.ShouldBeEqualTo("Q");
			account.Cause.ShouldBeEqualTo("30609");
			account.Bankruptcy.ShouldBeEqualTo("TX13245");
			account.JurisCause.ShouldBeEqualTo("23456");
			account.RollbackSupIndicator.ShouldBeEqualTo("S");
			account.RollbackSupDate.ShouldBeEqualTo("0000000");
			account.JudgmentDate.ShouldBeEqualTo("02/20/2018");
			account.LastPersonToUpdate.ShouldBeEqualTo("B20");
			account.FileDate.ShouldBeEqualTo("2/19/2018");
            Debug.Assert(!(account.LegalInfo is null));
            account.LegalInfo.Acres.ShouldBeEqualTo(121.5432m);
			account.LegalInfo.Tract.ShouldBeEqualTo("I");
			account.LegalInfo.Block.ShouldBeEqualTo("J");
			account.LegalInfo.Lot.ShouldBeEqualTo("K");
			account.LegalInfo.Addition.ShouldBeEqualTo("L");
			account.LegalInfo.MineralInterest.ShouldBeEqualTo(1.234579m);
			account.LegalInfo.TypeInterest.ShouldBeEqualTo("M");
			account.LegalInfo.DecimalInterest.ShouldBeEqualTo(2.345678m);
			account.LegalInfo.LeaseType.ShouldBeEqualTo("N");
			account.LegalInfo.MineralLeaseNumber.ShouldBeEqualTo("231a-6");
			account.Receipt.ShouldBeEqualTo("P");
			account.JudgmentFromYear.ShouldBeEqualTo("1943");
			account.JudgmentToYear.ShouldBeEqualTo("1999");
			account.PayoutYear.ShouldBeEqualTo("99");
			account.PayoutMonth.ShouldBeEqualTo("12");
			account.PayoutDay.ShouldBeEqualTo("31");
			account.Law3311Flag.ShouldBeEqualTo("T");
		}
	}
}