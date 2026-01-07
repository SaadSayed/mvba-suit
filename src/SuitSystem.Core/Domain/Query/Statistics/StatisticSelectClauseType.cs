using MvbaCore;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class StatisticSelectClauseType : NamedConstant<StatisticSelectClauseType>
	{
		public static readonly StatisticSelectClauseType SuitsByJurisdiction = new StatisticSelectClauseType("suitsbyjurisdiction");
		public static readonly StatisticSelectClauseType SuitsBySubjurisdiction = new StatisticSelectClauseType("suitsbysubjurisdiction");

		private StatisticSelectClauseType(string key)
		{
			Add(key, this);
		}
	}
}