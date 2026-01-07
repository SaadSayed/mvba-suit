using System;

namespace SuitSystem.Core.Service.PostDocumentGenerationEvents
{
	public class SaveStatisticInfo
	{
		public string AccountNumber { get; set; }
		public decimal BaseTax { get; set; }
		public int CaseAttorneyId { get; set; }
		public string CaseEventType { get; set; }
		public int CaseId { get; set; }
		public string CauseNumber { get; set; }
		public int CaseLegalAssistantId { get; set; }
		public DateTime CreateDate { get; set; }
		public int? DefendantId { get; set; }
		public string DocumentType { get; set; }
		public DateTime? EventDate { get; set; }
		public string JurisdictionCode { get; set; }
		public string LetterType { get; set; }
		public int OperatorId { get; set; }
		public int? PropertyAccountId { get; set; }
		public string StatisticType { get; set; }
		public int SubjurisdictionId { get; set; }
		public decimal TotalDue { get; set; }
	}
}