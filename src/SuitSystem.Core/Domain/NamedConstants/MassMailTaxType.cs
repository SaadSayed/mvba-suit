using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class MassMailTaxType : NamedConstant<MassMailTaxType>
	{
        [DefaultKey]
		public static readonly MassMailTaxType TotalDue = new MassMailTaxType(AmountType.TotalDue.Key, "Total Due", 1);
		public static readonly MassMailTaxType TotalBaseTax = new MassMailTaxType(AmountType.BaseTax.Key, "Total Base Tax", 2);

		private MassMailTaxType(string key, string description, int displayOrderNumber)
		{
			Add(key, this);
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
		}

		public string Description { get; }
		public int DisplayOrderNumber { get; }
	}
}