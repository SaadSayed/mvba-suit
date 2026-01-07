using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class AmountType : NamedConstant<AmountType>
	{
		public static readonly AmountType BaseTax = new AmountType("basetax", "Base Tax");
        [DefaultKey]
		public static readonly AmountType TotalDue = new AmountType("totaldue", "Total Due");

		private AmountType(string key, string description)
		{
			Description = description;
			Add(key, this);
			Add(description, this);
		}
		public string Description { get; }
	}
}