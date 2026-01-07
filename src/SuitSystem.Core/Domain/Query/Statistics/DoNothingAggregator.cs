using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	[UsedImplicitly]
	public class DoNothingAggregator : IStatisticAggregator
	{
		public IEnumerable<StatisticDto> Aggregate(IEnumerable<StatisticDto> source, bool forSummaryStatistics)
		{
			return source.OrderBy(GetComparisonKey);
		}

		private static string GetComparisonKey(StatisticDto statisticDto)
		{
			var key = $"{statisticDto.JurisdictionCode}|{statisticDto.SubjurisdictionCode}|{statisticDto.StatisticType.Key}|{statisticDto.CaseEventType.Key}|{statisticDto.DocumentType.Key}|{statisticDto.LetterType}|{statisticDto.CaseControlNumber}|";
			return key;
		}
	}
}