using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class LetterDefendantModelForTemplates
	{
        public bool AddPageBreak { get; set; } = true;
        public ContactDetails Address { get; set; }
		public CaseDetailsModelForTemplates CaseDetails { get; set; }
		public IList<CoPlaintiffTaxSummaryModelForTemplates> CoPlaintiffs { get; set; } = new List<CoPlaintiffTaxSummaryModelForTemplates>();
        public string ControlNumber { get; set; }
		public decimal CourtCosts { get; set; }
		public string Description { get; set; }
		public string DistrictClerkMailingAddress { get; set; }
		public string DistrictClerkPhoneNumber { get; set; }
		public bool HasLienHolders { get; set; }
		public IList<JurisdictionTaxSummaryModelForTemplates> Jurisdictions { get; set; } = new List<JurisdictionTaxSummaryModelForTemplates>();
        public string LetterHeadOfficeAddress { get; set; }
		public string LienHolders { get; set; }
		public MvbaContactModelForTemplates MvbaContact { get; set; }
		public string Name { get; set; }
		public bool NeedSeparatePage { get; set; }
		public List<string> Plaintiffs { get; set; }
		public bool PrintGovernmentLienHolderLetter { get; set; }
		public bool PrintLienHolderLetter { get; set; }
		public bool PrintNoPersonalLiabilityLetter { get; set; }
		public bool PrintPersonalLiabilityLetter { get; set; }
		public TitleResearchFeeSummaryModelForTemplates TitleResearchFeeSummary { get; set; }
		public TitleStylingTemplateData TitleStyling { get; set; }
		public IReadOnlyList<TractModelForTemplates> Tracts { get; set; } = new List<TractModelForTemplates>();
        public string WaiverOfServiceNameWithLanguage { get; set; }
		public string WaiverOfServiceName { get; set; }
		public string WaiverOfServicePartyTypeDescription { get; set; }
		public bool HasWaiverOfServicePartyTypeDescription { get; set; }
	}
}