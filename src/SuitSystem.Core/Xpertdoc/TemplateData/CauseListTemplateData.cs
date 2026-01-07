using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class CauseListTemplateData : IXpertdocTemplateData
	{
        public string ControlNumber { get; set; }
		public List<CourtModelForTemplates> Courts { get; set; } = new List<CourtModelForTemplates>();
        public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
		public bool IncludeAccountNumbers { get; set; }
	}
}