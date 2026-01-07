using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class CourtModelForTemplates
	{
        public bool AddPageBreak { get; set; } = true;

        public string CaseCountyName { get; set; }
		public IList<CaseModelForTemplates> Cases { get; set; } = new List<CaseModelForTemplates>();
        public string CourtDescription { get; set; }
	}
}