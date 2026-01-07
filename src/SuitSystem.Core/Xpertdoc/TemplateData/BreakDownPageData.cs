using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class BreakDownPageData
	{
		public const int NumberOfColumns = 5;

        public IList<BreakDownTotal> BreakDownTotals { get; set; } = new List<BreakDownTotal>();

        public string Column1Name { get; set; }
		public string Column2Name { get; set; }
		public string Column3Name { get; set; }
		public string Column4Name { get; set; }
		public string Column5Name { get; set; }
		public BreakDownTotal Summary { get; set; }
	}
}