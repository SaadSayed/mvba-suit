using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class TeaCumulativeCollectionReportTemplateData : IXpertdocTemplateData
	{
        public int Year { get; set; }
		public List<List<TeaDelinquentCollectionStatistic>> YearEntries { get; } = new List<List<TeaDelinquentCollectionStatistic>>();
        public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
	}
}