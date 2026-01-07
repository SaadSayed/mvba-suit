using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class StatisticType : NamedConstant<StatisticType>
	{
		public static readonly StatisticType CaseStatusChanged = new StatisticType("casestatuschanged", "Case Status Changed");
		public static readonly StatisticType DocumentGenerated = new StatisticType("documentgenerated", "Document Generated");

		private StatisticType(string key, string description)
		{
			Add(key, this);
			Description = description;
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
	}
}