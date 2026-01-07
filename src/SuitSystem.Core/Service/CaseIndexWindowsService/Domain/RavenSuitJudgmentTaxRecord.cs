using System;

using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenSuitJudgmentTaxRecord
	{
		public decimal BaseTax { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int DisplayOrderNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public DateTime? DueDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public decimal FeeDue { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public FeeType FeeSource { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public decimal InterestDue { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public decimal InterestSinkingTax { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public decimal MaintenanceOperationsTax { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public decimal PenaltyDue { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int SubjurisdictionId { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int TaxRecordId { get; set; }
		public int TaxYear { get; set; }
		public decimal TotalDue { get; set; }
	}
}