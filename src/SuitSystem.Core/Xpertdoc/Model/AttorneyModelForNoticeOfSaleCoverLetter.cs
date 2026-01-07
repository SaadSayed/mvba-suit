using System;

using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class AttorneyModelForNoticeOfSaleCoverLetter
	{
        public bool AddPageBreak { get; set; } = true;
        public ContactDetails Address { get; set; }
		public CaseDetailsModelForTemplates CaseDetails { get; set; }
		public string Defendant { get; set; }
		public string LetterHeadOfficeAddress { get; set; }
		public MvbaContactModelForTemplates MvbaContact { get; set; }
		public string Name { get; set; }
		public bool multipleDefendants { get; set; }
	}
}