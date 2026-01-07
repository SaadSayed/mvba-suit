using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class CaseModelForTemplates
	{
		public string ControlNumber { get; set; }
		public string CauseNumber { get; set; }
		public string DefendantStyling { get; set; }
		public string PlaintiffStyling { get; set; }
		public decimal TitleResearchFees { get; set; }
		public List<List<string>> AccountNumbers { get; set; }
 	}
}