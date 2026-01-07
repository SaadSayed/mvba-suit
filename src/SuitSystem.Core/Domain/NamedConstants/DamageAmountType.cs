using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class DamageAmountType : NamedConstant<DamageAmountType>
	{
		[DefaultKey]
        public static readonly DamageAmountType Low = new DamageAmountType("low", "Monetary relief of $250,000 or less and non-monetary relief", "of $250,000 or less, and non-monetary relief", 1, 0);
        public static readonly DamageAmountType Medium = new DamageAmountType("medium", "Monetary relief over $250,000 but not more than $1,000,000", "over $250,000 but not more than $1,000,000", 3, 250000);
        public static readonly DamageAmountType High = new DamageAmountType("high", "Monetary relief over $1,000,000 but not more than $5,000,000", "over $1,000,000", 4, 1000000);

		private DamageAmountType(string key, string description, string displayDescription, int displayOrderNumber, int minAmount)
		{
			Description = description;
		    DisplayDescription = displayDescription;
		    DisplayOrderNumber = displayOrderNumber;
			MinAmount = minAmount;
			Add(key, this);
		}

		public string Description { get; }
	    public string DisplayDescription { get; }
	    public int DisplayOrderNumber { get; }
		public int MinAmount { get; }
	}
}