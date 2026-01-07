using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class TeaDelinquentCollectionReportTemplateData : IXpertdocTemplateData
	{
        public IList<TeaDelinquentCollectionStatistic> SchoolDistrictEntries { get; set; } = new List<TeaDelinquentCollectionStatistic>();
        public int Year { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
	}
}