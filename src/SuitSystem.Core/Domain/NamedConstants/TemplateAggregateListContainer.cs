using System.Collections.Generic;

using SuitSystem.Core.Service;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class RetainReasonForCase
	{
		public int CaseId { get; set; }
		public string Reason  { get; set; }
	}

    public class CreditsForCase
	{
		public int CaseId { get; set; }
		public decimal Credits  { get; set; }
	}

	public class TemplateAggregateListContainer
	{
        public IReadOnlyList<Tract> CTAScheduleFor { get; set; } = new List<Tract>();
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public IReadOnlyList<Case> CasesForCauseList { get; } = new List<Case>();
        public IReadOnlyList<Defendant> CitationsByPostingFor { get; set; } = new List<Defendant>();
        public IReadOnlyList<Defendant> CitationsByPublicationFor { get; set; } = new List<Defendant>();
        public IReadOnlyList<Defendant> CitationsFor { get; set; } = new List<Defendant>();
        public IReadOnlyList<Tract> LisPendensFor { get; set; } = new List<Tract>();
        public IReadOnlyList<Defendant> NoticesFor { get; set; } = new List<Defendant>();
        public IReadOnlyList<Defendant> Rule106Defendants { get; set; } = new List<Defendant>();
        public IReadOnlyList<CaseAttorney> SelectedCaseAttorneys { get; set; } = new List<CaseAttorney>();
        public IReadOnlyList<BankruptcyTract> SelectedClaimantTracts { get; set; } = new List<BankruptcyTract>();
        public IReadOnlyList<Claimant> SelectedClaimants { get; set; } = new List<Claimant>();
        public IReadOnlyList<Defendant> SelectedDefendants { get; set; } = new List<Defendant>();
        public IReadOnlyList<Defendant> WaiverOfServiceDefendants { get; set; } = new List<Defendant>();
        public IReadOnlyList<Defendant> DefendantsWithoutAttorneys { get; set; } = new List<Defendant>();
        public IReadOnlyList<Tract> SelectedTracts { get; set; } = new List<Tract>();
        public IReadOnlyList<Defendant> MilitaryServiceAffidavitDefendants { get; set; } = new List<Defendant>();
        public IReadOnlyList<RetainReasonForCase> RetainReasons { get; set; } = new List<RetainReasonForCase>();
        public IReadOnlyList<CreditsForCase> CreditsForCases { get; set; } = new List<CreditsForCase>();
    }
}