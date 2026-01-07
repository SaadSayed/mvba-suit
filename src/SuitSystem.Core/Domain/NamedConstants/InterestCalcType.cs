using System;

using MvbaCore;

using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class InterestCalcType : NamedConstant<InterestCalcType>
	{
		public static readonly  InterestCalcType Simple = new InterestCalcType("simple", "Simple", TaxCalculator.SetSimpleInterestRate);
		public static readonly  InterestCalcType Compound = new InterestCalcType("compound", "Compound", TaxCalculator.SetCompoundedInterestRate);

		private InterestCalcType(string key, string description, Action<TaxRecordDto, RateSchedule.RatePerYear> calculate)
		{
			Description = description;
			Calculate = calculate;
			Add(key, this);
		}

		public string Description { get; }
		public Action<TaxRecordDto, RateSchedule.RatePerYear> Calculate { get; }
	}
}