using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Extensions
{
	public static class JurisdictionExtensions
	{
		private const string OfflineDataMayBeInconsistent = " - offline, data may be inconsistent";
		private const string Inactive = " (inactive)";

		public static string GetContractSortNameWithOfflineStatus(this Jurisdiction jurisdiction)
		{
			var description = jurisdiction.ContractSortName;
			if (jurisdiction.Inactive)
			{
				description += Inactive;
			}
            else
            {
                if (!jurisdiction.HasDataloadKey)
                {
                    description += OfflineDataMayBeInconsistent;
                }
                else
                {
                    var jurisdictionDataLoadKey = jurisdiction.DataLoadKey;
                    if (string.IsNullOrEmpty(jurisdictionDataLoadKey) || jurisdictionDataLoadKey == Jurisdiction.DataloadStatus_Offline)
                    {
                        description += OfflineDataMayBeInconsistent;
                    }
                }
            }
			return description;
		}
	}
}