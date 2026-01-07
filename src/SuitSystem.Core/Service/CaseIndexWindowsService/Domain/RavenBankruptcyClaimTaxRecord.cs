using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
	public class RavenBankruptcyClaimTaxRecord
	{
        private DateTime? _dueDate;
        public decimal BaseTax { get; set; }
		public decimal InterestSinkingTax { get; set; }
		public decimal MaintenanceOperationsTax { get; set; }
		public int TaxRecordId { get; set; }
		public int TaxYear { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string SubjurisdictionKey { get; set; } = null;
		public bool IsEstimate { get; set; }
        public DateTime? DueDate
        {
            get => _dueDate;
            set => _dueDate = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        public decimal TotalDue { get; set; }
		public decimal PenaltyDue { get; set; }
		public decimal InterestDue { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string ClaimType { get; set; } = null;
	}
}