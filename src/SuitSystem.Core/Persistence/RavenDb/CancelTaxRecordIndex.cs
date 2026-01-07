using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class CancelTaxRecordIndex : AbstractIndexCreationTask<EnterprisePropertyAccount, CancelTaxRecordIndexRow>
	{
		public CancelTaxRecordIndex()
		{
			Map = accounts =>
				from account in accounts
				from taxRecord in account.TaxRecords
				where taxRecord.CancelIndicator == "Yes"
				select new CancelTaxRecordIndexRow
				{
					Id = account.Id+","+taxRecord.Key,
					TaxRecordKey = taxRecord.Key,
					JurisdictionKey = account.JurisdictionKey,
					AccountNumber = account.AccountNumber,
					AssessedName = account.OwnerName,
					SubjurisdictionKey = taxRecord.SubjurisdictionKey,
					TaxYear = taxRecord.TaxYear,
					BaseTax = taxRecord.BaseTax
				};
			StoreAllFields(FieldStorage.Yes);
		}
	}

	public class CancelTaxRecordIndexRow
	{
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string Id { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string TaxRecordKey { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string JurisdictionKey { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string AccountNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string AssessedName { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string SubjurisdictionKey { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int TaxYear { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public decimal BaseTax { get; set; }
	}
}