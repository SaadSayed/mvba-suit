using System;
using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class TeaSchoolDistrictReport
	{
		public string County { get; set; }
		public IList<DelinquentCollectionStatisticModelForTemplates> CumulativeDelinquentCollectionEntries { get; set; }
		public IList<DelinquentCollectionStatisticModelForTemplates> FirstYearDelinquentCollectionEntries { get; set; }
		public string FiscalYearEndingDate { get; set; }
		public IList<string> FiscalYearsWithErrors { get; set; }
		public bool HasComments { get; set; }
		public IList<LevyCollectedStatisticModelForTemplates> LevyEntries { get; set; }
		public string Name { get; set; }
		public string Number { get; set; }
		public IList<TotalDelinquentCollectionStatisticModelForTemplates> TotalDelinquentCollectionEntries { get; set; }
		public bool IsInactive { get; set; }
	}
}