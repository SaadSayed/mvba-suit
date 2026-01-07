using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class YearTotalsPageData
	{
        public IList<BreakDownPageData> BreakDownPages { get; set; } = new List<BreakDownPageData>();

        public string ClientName { get; set; }
		public string SubjurisdictionName { get; set; }

		public YearTotal Summary { get; set; }
		public IList<YearTotal> YearTotals { get; set; } = new List<YearTotal>();
    }
}