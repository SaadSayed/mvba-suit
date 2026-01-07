using System;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenSuitTractTaxRecord
	{
		public decimal BaseTax { get; set; }
		public CancelIndicatorType CancelIndicator { get; set; }
		public DateTime? DelinquencyDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string EnterprisePropertyAccountId { get; set; }
		public decimal InterestSinkingTax { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool IsMobileHome { get; set; }
		public decimal MaintenanceOperationsTax { get; set; }
		public PaidIndicatorType PaidIndicator { get; set; }
		public RollbackIndicatorType RollbackIndicatorType { get; set; }
		public string SubjurisdictionKey { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int TaxRecordId { get; set; }
		public int TaxYear { get; set; }
	}
}