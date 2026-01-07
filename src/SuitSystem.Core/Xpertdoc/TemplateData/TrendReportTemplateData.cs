using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class TrendReportTemplateData : IXpertdocTemplateData
	{
		public string ReportDate { get; set; }
		public string ReportEndDate { get; set; }
		public string JurisdictionName { get; set; }

        public IList<JurisdictionTrendInfoForYearRange> TrendInfo { get; set; } = new List<JurisdictionTrendInfoForYearRange>();

        public string OutputPath { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string[] ChartCategories { get; set; }
		public IList<double[]> ChartSeriesData { get; set; } = new List<double[]>();
        public string[] ChartSeriesLabels { get; set; }
	}

	[Serializable]
	public class JurisdictionTrendInfoForYearRange
	{
		public string JurisdictionName { get; set; }
		public string DateRange => StartDate.DisplayAs_9_23_1976() + " - " + EndDate.DisplayAs_9_23_1976();
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public int SuitsAndWarrantsItems { get; set; }
		public int SuitsAndWarrantsProperties { get; set; }
		public int JudgmentsItems { get; set; }
		public int JudgmentsProperties { get; set; }
		public int TaxSalesCount => TaxSalesPosted + TaxSalesWithdrawn + TaxSalesSold + TaxSalesBidInTrust;
		public int TaxSalesPosted { get; set; }
		public int TaxSalesWithdrawn { get; set; }
		public int TaxSalesSold { get; set; }
		public int TaxSalesBidInTrust { get; set; }
	}
}