using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Xpertdoc;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	[UsedImplicitly]
	public class BTotalsTemplateData : IXpertdocTemplateData
	{
        public string ClientName { get; set; }
		public string CompanyName { get; set; }
		public DateTime CurrentDate { get; set; }
		public string DataLoadFileDate { get; set; }
		public string Holds { get; set; }
		public IList<YearTotalsPageData> PageData { get; set; } = new List<YearTotalsPageData>();
        public List<string> SelectedSubjurisdictions { get; set; } = new List<string>();
        public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
		public string InsolventType { get; set; }
		public string SelectedPropertyAccountTypes { get; set; }
	}

	[Serializable]
	public class BreakDownTotal
	{
		public TaxStatistics BreakDown1 { get; set; }
		public TaxStatistics BreakDown2 { get; set; }
		public TaxStatistics BreakDown3 { get; set; }
		public TaxStatistics BreakDown4 { get; set; }
		public TaxStatistics BreakDown5 { get; set; }
		public string TaxYear { get; set; }
	}
}