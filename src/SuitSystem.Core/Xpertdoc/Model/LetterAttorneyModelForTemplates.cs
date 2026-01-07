using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class LetterAttorneyModelForTemplates
	{
        public bool AddPageBreak { get; set; } = true;
        public ContactDetails Address { get; set; }
		public CaseDetailsModelForTemplates CaseDetails { get; set; }
		public IList<CoPlaintiffTaxSummaryModelForTemplates> CoPlaintiffs { get; set; } = new List<CoPlaintiffTaxSummaryModelForTemplates>();
        public string ControlNumber { get; set; }
		public decimal CourtCosts { get; set; }
		public IList<string> DefendantsRepresented { get; set; } = new List<string>();
        public string DistrictClerkMailingAddress { get; set; }
		public string DistrictClerkPhoneNumber { get; set; }
		public IList<JurisdictionTaxSummaryModelForTemplates> Jurisdictions { get; set; } = new List<JurisdictionTaxSummaryModelForTemplates>();
        public string LetterHeadOfficeAddress { get; set; }
		public MvbaContactModelForTemplates MvbaContact { get; set; }
		public string Name { get; set; }
		public bool NeedSeparatePage { get; set; }
		public TitleResearchFeeSummaryModelForTemplates TitleResearchFeeSummary { get; set; }
		public IReadOnlyList<TractModelForTemplates> Tracts { get; set; } = new List<TractModelForTemplates>();
    }
}