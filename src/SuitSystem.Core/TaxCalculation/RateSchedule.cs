using System.Collections.Generic;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.TaxCalculation
{
	public class RateSchedule
	{
		public RateSchedule(string subjurisdictionKey, decimal suitFeeRate, bool fee3311Enabled, decimal fee3311Rate, decimal bankruptcyCollectionFeeRate)
		{
			SubjurisdictionKey = subjurisdictionKey;
			SuitFeeRate = suitFeeRate;
			Fee3311Enabled = fee3311Enabled;
			Fee3311Rate = fee3311Rate;
			BankruptcyCollectionFeeRate = bankruptcyCollectionFeeRate;
			RatesPerYear = new Dictionary<int, RatePerYear>(100);
		}

		public IDictionary<int, RatePerYear> RatesPerYear { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string SubjurisdictionKey { get; }
		public decimal SuitFeeRate { get; }
		public bool Fee3311Enabled { get; }
		public decimal Fee3311Rate { get; }
		public decimal BankruptcyCollectionFeeRate { get; }

		public class RatePerYear
		{
			public bool CollectionFeeRateApplicable { get; set; }
			public decimal CollectionFeeRate { get; set; }
			public bool ExcludeFees { get; set; }
			public InterestCalcType InterestCalcType { get; set; }
			public decimal NewInterestMonthlyRate { get; set; }
			public decimal OldInterestMonthlyRate { get; set; }
			public decimal PenaltyMaxRate { get; set; }
			public decimal PenaltyMonthlyRate { get; set; }
			public decimal PenaltyRateOffset { get; set; }
			public decimal SuitFeeRate { get; set; }
			public bool Fee3311Enabled { get; set; }
			public decimal Fee3311Rate { get; set; }
			public decimal BankruptcyCollectionFeeRate { get; set; }
		}
	}
}