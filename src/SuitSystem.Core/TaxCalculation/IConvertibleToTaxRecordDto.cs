using System;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.TaxCalculation
{
	public interface IConvertibleToTaxRecordDto : IHaveSubjurisdiction
	{
		decimal BaseTax { get; }
		BaseTaxType BaseTaxType { get; }
		CancelIndicatorType CancelIndicator { get; }
		DateTime? DelinquencyDate { get; }
		decimal InterestSinkingTax { get; }
		string JurisdictionCode { get; }
		decimal MaintenanceOperationsTax { get; }
		PaidIndicatorType PaidIndicator { get; }
		RollbackIndicatorType RollbackIndicatorType { get; }
		string SubjurisdictionCode { get; }
		int TaxYear { get; }
		string Key { get; }
		int Id { get; }
		CalculatedAmounts CalculatedAmounts { get; }
		TractPropertyAccount TractPropertyAccount { get; }
	}

	public class CalculatedAmounts
	{
        public DateTime? DueDate { get; set; }
		public CalculatedAmount CurrentMonth { get; } = new CalculatedAmount();
        public CalculatedAmount NextMonth { get; } = new CalculatedAmount();
        public CalculatedAmount ThirdMonth { get; } = new CalculatedAmount();
        public CalculatedAmount FourthMonth { get; } = new CalculatedAmount();
    }
	public class CalculatedAmount
	{
		public decimal PenaltyDue { get; set; }
		public decimal InterestDue { get; set; }
		public decimal TotalDue { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public DateTime DueDate { get; set; }
		public decimal CollectionFee { get; set; }
		public decimal SuitFee { get; set; }
	}
}