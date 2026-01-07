using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class TeaSummaryReportTemplateData : IXpertdocTemplateData
	{
        public IList<TeaSchoolDistrictReport> SchoolDistrictReports { get; } = new List<TeaSchoolDistrictReport>();
        public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
	}
}