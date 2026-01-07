using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class TeaLevyCollectionReportTemplateData : IXpertdocTemplateData
	{
        public IList<TeaLevyCollectionStatistic> SchoolDistrictEntries { get; set; } = new List<TeaLevyCollectionStatistic>();
        public int Year { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
	}
}