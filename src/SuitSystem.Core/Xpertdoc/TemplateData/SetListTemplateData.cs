using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class SetListTemplateData :
		IXpertdocTemplateData
	{
        public List<JudgmentCase> JudgmentCases { get; set; } = new List<JudgmentCase>();

        public string JudgmentCounty { get; set; }
		public string JudgmentCourt { get; set; }

		public string SetDate { get; set; }
		public string SetTime { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
		public bool IncludeAccountNumbers { get; set; }
	}

	[Serializable]
	public class JudgmentCase
	{
        public List<string> Answers { get; set; } = new List<string>();

        public string CauseNumber { get; set; }
		public bool HasJudgmentStatus { get; set; }
		public bool HasCitationByPostingOrPublication { get; set; }
		public string CitationByPostingOrPublication { get; set; }
		public string JudgmentStatus { get; set; }
		public string NonMvbaClients { get; set; }
		public bool HasNonMvbaClients { get; set; }
		public string Styling { get; set; }
		public List<List<string>> AccountNumbers { get; set; } = new List<List<string>>();
    }
}