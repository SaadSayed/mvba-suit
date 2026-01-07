using System.Collections.Generic;
using System.Linq;

namespace SuitSystem.Core.Infrastructure.Messaging
{
	public class DataloadStatistics
	{
		public int Added;
		public int Changed;
		public int Removed;
		public int Unchanged;
		public int ZeroTaxes;
		// ReSharper disable once UnassignedField.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int EnterprisePropertyAccountIdsRemovedFromAccounts;
		public int Preserved;
		public int PreservedHadTaxRecords;

		public int Sum => Added + Removed + Preserved + Changed + Unchanged + ZeroTaxes;

		public override string ToString()
		{
			var summary = new[]
				{
					new KeyValuePair<string, int>("accounts to be added", Added),
					new KeyValuePair<string, int>("accounts to be removed", Removed),
					new KeyValuePair<string, int>("accounts to be preserved", Preserved),
					new KeyValuePair<string, int>("accounts to be preserved that had tax records", PreservedHadTaxRecords),
					new KeyValuePair<string, int>("accounts changed", Changed),
					new KeyValuePair<string, int>("accounts unchanged", Unchanged),
					new KeyValuePair<string, int>("suit and/or bankruptcy accounts without taxes due", ZeroTaxes),
					new KeyValuePair<string, int>("EPAIds removed from suit and/or bankruptcy accounts", EnterprisePropertyAccountIdsRemovedFromAccounts)
				}
				.Where(x => x.Value > 0)
				.Select(x => x.Value.ToString("N0") + " " + x.Key)
				.Join(", ");

			return summary;
		}
	}
}