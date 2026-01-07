using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SuitCaseFeesCost : NamedConstant<SuitCaseFeesCost>
	{
		public static readonly SuitCaseFeesCost TitleResearchFee = new SuitCaseFeesCost("titleResearch", "Title Research Fee");

		private SuitCaseFeesCost(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		public string Description { get; }
	}
}