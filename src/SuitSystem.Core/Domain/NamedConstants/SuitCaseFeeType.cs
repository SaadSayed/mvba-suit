using MvbaCore;

using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SuitCaseFeeType : NamedConstant<SuitCaseFeeType>
	{
		public static readonly SuitCaseFeeType AdLitem = new SuitCaseFeeType("adlitem", "Ad Litem Fee", "Ad Litem Fee", "");
		public static readonly SuitCaseFeeType CourtCosts = new SuitCaseFeeType("costs", "Costs", "Court Costs", "District Clerk");
		public static readonly SuitCaseFeeType Liens = new SuitCaseFeeType("liens", "Liens", "Mowing Lien", "");
		[DefaultKey]
		public static readonly SuitCaseFeeType Other = new SuitCaseFeeType("other", "Other", "", "");
		public static readonly SuitCaseFeeType TitleResearchFee = new SuitCaseFeeType("titleresearchfee", "Title Research Fee", "Title Research Fee", SystemDefaults.CompanyName);

		private SuitCaseFeeType(string key, string description, string defaultDescription, string payee)
		{
			Description = description;
			DefaultDescription = defaultDescription;
			Payee = payee;
			Add(key, this);
		}

		public string DefaultDescription { get; }
		public string Description { get; }
		public string Payee { get; }
	}
}