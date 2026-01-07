using System.Linq;

using Newtonsoft.Json;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class PropertyAccountHashIndex : AbstractIndexCreationTask<EnterprisePropertyAccount, PropertyAccountHashIndexRow>
	{
		public PropertyAccountHashIndex()
		{
			Map = propertyAccounts =>
				from propertyAccount in propertyAccounts
				select new PropertyAccountHashIndexRow
				{
					AccountNumber = propertyAccount.AccountNumber,
					GeoNumber = propertyAccount.GeoNumber,
					JurisdictionKey = propertyAccount.JurisdictionKey,
					Hash = propertyAccount.Hash,
					HoldsHash = propertyAccount.HoldsHash,
					HistoryHash = propertyAccount.HistoryHash,
					TaxRollOwnerHash = propertyAccount.TaxRollOwner == null  // *** do not replace == with is here
						? 0 : propertyAccount.TaxRollOwner.Hash  
				};
			StoreAllFields(FieldStorage.Yes);
			Index(x => x.JurisdictionKey, FieldIndexing.Search);
		}
	}

	public class PropertyAccountHashIndexRow
	{
		public string AccountNumber { get; set; }
		public string GeoNumber { get; set; }
		public string JurisdictionKey { get; set; }
		public int Hash { get; set; }
		public int HoldsHash { get; set; }
		public int HistoryHash { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int TaxRollOwnerHash { get; set; }

		[JsonIgnore]
		public string Key => PropertyAccount.TryCreateEnterprisePropertyAccountId(JurisdictionKey, AccountNumber);
	}
}