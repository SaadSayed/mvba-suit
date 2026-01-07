using JetBrains.Annotations;

namespace SuitSystem.Core.Service.Statistics
{
	[UsedImplicitly]
	public class SaleStatisticDtoDisplayModel
	{
		public string BaseTax { get; set; }
		public string EventDate { get; set; }
		public string JurisdictionName { get; set; }
		public string NumberOfPropertiesBidInTrust { get; set; }
		public string NumberOfPropertiesPosted { get; set; }
		public string NumberOfPropertiesSold { get; set; }
		public string NumberOfPropertiesStillPending { get; set; }
		public string NumberOfPropertiesWithdrawn { get; set; }
		public string PurchasePrice { get; set; }
		public string SubjurisdictionName { get; set; }
		public string TotalDue { get; set; }
		public string PrimaryCounty { get; set; }
	}
}