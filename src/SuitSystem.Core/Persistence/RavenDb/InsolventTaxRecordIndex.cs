using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class InsolventTaxRecordIndex : AbstractIndexCreationTask<EnterprisePropertyAccount, InsolventTaxRecordIndexRow>
	{
		public InsolventTaxRecordIndex()
		{
			Map = accounts =>
				from account in accounts
				from taxRecord in account.TaxRecords
				where taxRecord.CancelIndicator == "Insolvent"
				select new InsolventTaxRecordIndexRow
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

	public class InsolventTaxRecordIndexRow
	{
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string Id { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string TaxRecordKey { get; set; }
		public string JurisdictionKey { get; set; }
		public string AccountNumber { get; set; }
		public string AssessedName { get; set; }
		public string SubjurisdictionKey { get; set; }
		public int TaxYear { get; set; }
		public decimal BaseTax { get; set; }
	}
}