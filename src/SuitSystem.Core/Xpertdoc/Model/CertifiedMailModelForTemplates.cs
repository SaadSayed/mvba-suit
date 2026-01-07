using System;

using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class CertifiedMailModelForTemplates
	{
        public bool AddPageBreak { get; set; } = true;
        public bool AddPageBreakForDefendantsGroupedByCase { get; set; }
		public ContactDetails Address { get; set; }
		public string CauseNumber { get; set; }
		public string DefendantStyling { get; set; }
		public bool HasServiceParty { get; set; }
		public string Name { get; set; }
		public string PlaintiffStyling { get; set; }
		public string ServicePartyDescription { get; set; }
	}
}