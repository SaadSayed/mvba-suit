using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class SummaryReportTemplateData : IXpertdocTemplateData
	{
		public string ReportDate { get; set; }
		public string StartDate { get; set; }
		public string EndDate { get; set; }

        public IList<JurisdictionSummaryModelForSummaryReport> JurisdictionSummaries { get; set; } = new List<JurisdictionSummaryModelForSummaryReport>();

        public string OutputPath { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
	}
}