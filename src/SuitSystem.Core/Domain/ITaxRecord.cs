using System;

using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Domain
{
	public interface IHaveSubjurisdiction
	{
		Subjurisdiction Subjurisdiction { get; }
	}
	public interface ITaxRecord : IHaveSubjurisdiction
	{
		decimal BaseTax { get; }
		decimal CollectionFee { get; }
		decimal CurrentTotalDue { get; }
		DateTime? DueDate { get; }
		decimal InterestDue { get; }
		decimal InterestSinkingTax { get; }
		decimal MaintenanceOperationsTax { get; }
		decimal PenaltyDue { get; }
		decimal SuitFee { get; }
		int TaxYear { get; }
		TractPropertyAccount TractPropertyAccount { get; }
		CalculatedAmounts CalculatedAmounts { get; }
	}

	public interface IBankruptcyTaxRecord
	{
		BankruptcyPropertyAccount BankruptcyPropertyAccount { get; }
		decimal BaseTax { get; }
		decimal CollectionFee { get; }
		decimal CurrentTotalDue { get; }
		DateTime DueDate { get; }
		decimal InterestDue { get; }
		decimal InterestSinkingTax { get; }
		bool IsEstimate { get; set; }
		decimal MaintenanceOperationsTax { get; }
		decimal NextTotalDue { get; }
		decimal PenaltyDue { get; }
		Subjurisdiction Subjurisdiction { get; }
		decimal SuitFee { get; }
		int TaxYear { get; }
	}
}