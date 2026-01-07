using System.Linq;
using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class BankruptcyTractAccountInfoIndex
		: AbstractIndexCreationTask<RavenBankruptcyCaseTract, SuitTractAccountInfoRow>
	{

		public BankruptcyTractAccountInfoIndex()
		{
			Map = tracts => from tract in tracts
				from pa in tract.PropertyAccounts
				select new BankruptcyTractAccountInfoRow
							{
								BankruptcyCaseId = tract.BankruptcyCaseId,
								TractId = tract.TractId,
								PropertyAccountId = pa.PropertyAccountId,
								TractAccountNumber = tract.AccountNumber,
								PropertyAccountNumber = pa.AccountNumber,
								JurisdictionKey = pa.JurisdictionKey,
								EnterprisePropertyAccountId = pa.EnterprisePropertyAccountId
							};

			// Optional but useful: optimize for filtering on these fields
			Indexes.Add(x => x.JurisdictionKey, FieldIndexing.Search);
			Indexes.Add(x => x.PropertyAccountNumber, FieldIndexing.Search);
			Indexes.Add(x => x.TractAccountNumber, FieldIndexing.Search);

			// Store all projected fields so they can be selected directly
			Stores.Add(x => x.SuitCaseId, FieldStorage.Yes);
			Stores.Add(x => x.TractId, FieldStorage.Yes);
			Stores.Add(x => x.PropertyAccountId, FieldStorage.Yes);
			Stores.Add(x => x.TractAccountNumber, FieldStorage.Yes);
			Stores.Add(x => x.PropertyAccountNumber, FieldStorage.Yes);
			Stores.Add(x => x.JurisdictionKey, FieldStorage.Yes);
			Stores.Add(x => x.EnterprisePropertyAccountId, FieldStorage.Yes);
		}
	}

	public class BankruptcyTractAccountInfoRow
	{
		public long BankruptcyCaseId { get; set; }
		public long TractId { get; set; }
		public int PropertyAccountId { get; set; }
		public string TractAccountNumber { get; set; }
		public string PropertyAccountNumber { get; set; }
		public string JurisdictionKey { get; set; }
		public string EnterprisePropertyAccountId { get; set; }
	}
}

