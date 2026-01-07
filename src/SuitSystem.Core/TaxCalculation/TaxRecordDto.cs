using System;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.TaxCalculation
{
	public class TaxCalcInputs
	{
		public decimal BaseTax { get; set; }
		public BaseTaxType BaseTaxType { get; set; }
		public decimal InterestRate { get; set; }
		public decimal InterestSinkingTax { get; set; }
		public decimal FeeRate { get; set; }
		public decimal MaintenanceOperationsTax { get; set; }
		public bool TaxCalcCombinePenaltyAndInterest { get; set; }
		public bool TaxCalcRoundMoisFeesSeparately { get; set; }
		public TaxCalcRoundingType TaxCalcRoundingType { get; set; }
		public DateTime CurrentDueDate { get; set; }
		public DateTime DelinquencyDate { get; set; }
		public DateTime DisplayDelinquencyDate { get; set; }
		public decimal PenaltyRate { get; set; }
		public DateTime? BankruptcyFileDate { get; set; }
	}

	public class TaxRecordDto : TaxCalcInputs
	{
		public CancelIndicatorType CancelIndicator { get; set; }
		public decimal FeeDue { get; set; }
		public FeeType FeeSource { get; set; }
		public decimal InterestDue { get; set; }
		public bool IsPaidOrCanceled => PaidIndicator == PaidIndicatorType.Yes ||
		                                CancelIndicator == CancelIndicatorType.Yes ||
		                                CancelIndicator == CancelIndicatorType.Insolvent;
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string JurisdictionCode { get; set; }
		public PaidIndicatorType PaidIndicator { get; set; }
		public RollbackIndicatorType RollbackIndicator { get; set; }
		public decimal PenaltyDue { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string SubjurisdictionCode { get; set; }
		public int TaxYear { get; set; }
		public decimal TotalDue
		{
			get
			{
				if (CancelIndicator == CancelIndicatorType.Insolvent)
				{
					return 0;
				}
				var baseTax = BaseTax;
				var penaltyDue = PenaltyDue;
				var interestDue = InterestDue;
				var feeDue = FeeDue;
				return baseTax + penaltyDue + interestDue + feeDue;
			}
		}
		public bool UnderSuit { get; set; }
		public bool UnderBankruptcy { get; set; }
		public DateTime? JudgmentDate { get; set; }
		public PropertyAccountType PropertyType { get; set; }
	}
}