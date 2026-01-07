using System;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class StatisticDto
	{
        public string AccountNumber { get; set; }
		public string BankruptcyCaseEventStatusChangeDescription { get; set; }
		public string BankruptcyCurrentStatusDescription { get; set; }
		public decimal BaseTax { get; set; }
		public string CaseControlNumber { get; set; }
		public SuitCaseEventType CaseEventType { get; set; }
		public string CauseNumber { get; set; }
		public DateTime CreateDate { get; set; }
		public int DefendantId { get; set; }
		public string DefendantName { get; set; }
		public DocumentType DocumentType { get; set; }
		public DateTime? EventDate { get; set; }
		public bool IsHeading { get; set; }
		public bool IsHistory { get; set; }
		public bool IsSummary { get; set; }
		public JudgmentType JudgmentType { get; set; }
		public string JurisdictionCode { get; set; }
		public string LetterType { get; set; }
		public int NumberOfAccounts { get; set; } = 1;
        public int NumberOfDefendants { get; set; }
		public int NumberOfItems { get; set; } = 1;
        public StatisticReportSection Section { get; set; }
		public StatisticType StatisticType { get; set; }
		public string SubjurisdictionCode { get; set; }
		[CanBeNull]
        public SuitType SuitType { get; set; }
		public decimal TotalDue { get; set; }
		[CanBeNull]
        public County SuitFilingCounty { get; set; }
	}

	public class SaleStatisticDto
	{
		public decimal BaseTax { get; set; }
		public DateTime DateOfSale { get; set; }
		public string JurisdictionCode { get; set; }
		public int NumberOfPropertiesBidInTrust { get; set; }
		public int NumberOfPropertiesPosted { get; set; }
		public int NumberOfPropertiesSold { get; set; }
		public int NumberOfPropertiesStillPending { get; set; }
		public int NumberOfPropertiesWithdrawn { get; set; }
		public decimal? PurchasePrice { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string SaleDescription { get; set; }
		public string SubjurisdictionCode { get; set; }
		public decimal TotalDue { get; set; }
	}
}