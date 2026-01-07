using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class PropertyAccountModelForTemplates
	{
        public string AccountNumber { get; set; }
		public string GeoNumber { get; set; }
		public string AssessedName { get; set; }
		public IList<PlaintiffTaxRecordSummaryModelForTemplates> TaxRecordSummaries { get; set; } = new List<PlaintiffTaxRecordSummaryModelForTemplates>();
    }
}