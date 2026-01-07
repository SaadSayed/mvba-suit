using JetBrains.Annotations;

namespace SuitSystem.Core.Service.Statistics
{
	[UsedImplicitly]
	public class StatisticDtoDisplayModel
	{
		public string AccountNumber { get; set; }
		public string BaseTax { get; set; }
		public string CaseControlNumber { get; set; }
		public string CauseNumber { get; set; }
		public string CreateDate { get; set; }
		public string CurrentStatus { get; set; }
		public string EventDate { get; set; }
		public string PrimaryCounty { get; set; }
		public string JurisdictionName { get; set; }
		public string NumberOfAccounts { get; set; }
		public string NumberOfDefendants { get; set; }
		public string NumberOfItems { get; set; }
		public string Statistic { get; set; }
		public string SubjurisdictionName { get; set; }
		public string TotalDue { get; set; }
		public string FilingCounty { get; set; }
		public string LetterType { get; set; }
		public string RunType { get; set; }
		public string LetterCount { get; set; }
	}
}