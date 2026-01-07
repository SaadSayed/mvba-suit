using JetBrains.Annotations;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
	public class RavenBankruptcyClaim
	{
		public decimal BaseTax { get; set; }
		public decimal TotalDue { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string YearsDue { get; set; } = null;
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string EstimatedYears { get; set; } = null;
        [CanBeNull]
		public string BankruptcyPropertyAccount { get; set; }
		public int BankruptcyCaseEventId { get; set; }
	}
}