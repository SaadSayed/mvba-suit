using System;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class TaxCalcRoundingType : NamedConstant<TaxCalcRoundingType>
	{
		[DefaultKey]
		public static readonly TaxCalcRoundingType AwayFromZero = new TaxCalcRoundingType("Away from Zero", MidpointRounding.AwayFromZero);
		public static readonly TaxCalcRoundingType ToEven = new TaxCalcRoundingType("To Even", MidpointRounding.ToEven);

		private TaxCalcRoundingType(string key, MidpointRounding roundingType)
		{
			RoundingType = roundingType;
			Add(key, this);
		}

		public MidpointRounding RoundingType { get; }
	}
}