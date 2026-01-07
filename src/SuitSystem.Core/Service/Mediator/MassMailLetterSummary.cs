using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Service.Mediator
{
	[Serializable]
	public class MassMailLetterSummary
	{
        public SubjurisdictionModel Subjurisdiction { get; set; }
		public HashSet<int> EnvelopeNumbers { get; } = new HashSet<int>();
        public HashSet<int> LetterNumbers { get; } = new HashSet<int>();
        public HashSet<string> EnterprisePropertyAccountIds { get; set; } = new HashSet<string>();
        public decimal TotalBaseTax { get; set; }
		public decimal TotalTaxPenaltyAndInterest { get; set; }
		public int LetterCount { get; set; }
        public int EnvelopeCount { get; set; }
        public int PropertyCount { get; set; }
    }
}