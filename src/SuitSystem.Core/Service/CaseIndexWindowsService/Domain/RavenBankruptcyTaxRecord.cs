using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenBankruptcyTaxRecord
	{
        private DateTime? _delinquencyDate;
        public decimal BaseTax { get; set; }
		public decimal InterestSinkingTax { get; set; }
		public decimal MaintenanceOperationsTax { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int TaxRecordId { get; set; }
		public int TaxYear { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string SubjurisdictionKey { get; set; } = null;
        [CanBeNull]
		public CancelIndicatorType CancelIndicator { get; set; }
        [CanBeNull]
		public PaidIndicatorType PaidIndicator { get; set; }
        public DateTime? DelinquencyDate
        {
            get => _delinquencyDate;
            set => _delinquencyDate = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public bool IsEstimate { get; set; }
	}
}