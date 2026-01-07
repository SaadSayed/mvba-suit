using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class MassMailLetterReportTemplateData : IXpertdocTemplateData
	{
		public string Client { get; set; }
		public string LetterDate { get; set; }
		public string CutoffDate { get; set; }
		public string CalcMonthYear1 { get; set; }
		public bool HaveLetterDate { get; set; }
		public bool HaveCutoffDate { get; set; }
		public string CalcMonthYear2 { get; set; }
		public string CalcMonthYear3 { get; set; }
		public int NumberOfMonths { get; set; }
		public string OutputPath { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public List<MassMailLetterReportAccountDetails> Accounts { get; set; }
	}
}