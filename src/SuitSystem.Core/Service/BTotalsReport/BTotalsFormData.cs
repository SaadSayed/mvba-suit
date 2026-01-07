using System;
using System.Collections.Generic;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Service.BTotalsReport
{
	public class BTotalsFormData : IHaveCreatedBy
	{
		public DateTime CalculationMonth { get; set; }
		public string ClientName { get; set; }
		public DateTime CreateDate { get; set; }
		public DateTime? DataLoadFileDate { get; set; }
		public List<string> HoldsByPriority { get; set; }
		public List<string> SelectedSubjurisdictions { get; set; }
		public User CreatedBy { get; set; }
		public bool OutputSubjurisdictions { get; set; }
		public string JurisdictionCode { get; set; }
		public string JurisdictionName { get; set; }
		public string InsolventType { get; set; }
		public string SelectedPropertyAccountTypes { get; set; }
	}
}