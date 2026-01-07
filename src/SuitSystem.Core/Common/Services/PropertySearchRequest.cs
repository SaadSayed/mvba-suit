using System;

namespace SuitSystem.Core.Common.Services
{
	[Serializable]
	public class PropertySearchRequest
	{
		public string AccountNumber { get; set; }
		public string AccountNumberRangeEnd { get; set; }
		public string AccountNumberRangeStart { get; set; }
		public AccountNumberSearchType AccountSearchType { get; set; }
		public string GeoNumber { get; set; }
		public string GeoNumberRangeEnd { get; set; }
		public string GeoNumberRangeStart { get; set; }
		public GeoNumberSearchType GeoNumberSearchType { get; set; }
		public string Name { get; set; }
		public NameSearchType NameSearchType { get; set; }
		public string RequestingUser { get; set; }
		public string SelectedJurisdictionKey { get; set; }
	}
}