using System;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenNonMvbaAttorney
	{
		public RavenUsAddress Address { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string BarNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string EmailAddress { get; set; }
		public RavenPhone Fax { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string FirmName { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string Name { get; set; }
		public RavenPhone Phone { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string EFileTexasServiceContactGuid { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string EFileTexasServiceContactEmail { get; set; }
		public DateTime? EFileTexasServiceContactLastUpdated { get; set; }

	}
}