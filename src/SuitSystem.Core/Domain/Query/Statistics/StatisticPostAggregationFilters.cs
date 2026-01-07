using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public interface IStatisticPostAggregationFilter
	{
		IEnumerable<StatisticDto> Filter(IEnumerable<StatisticDto> source);
	}

	[UsedImplicitly]
	public class DoNothingStatisticPostAggregationFilter : IStatisticPostAggregationFilter
	{
		public IEnumerable<StatisticDto> Filter(IEnumerable<StatisticDto> source)
		{
			return MarkStatisticsThatAreSupersededByANewerEntry.Filter(source);
		}
	}

	[UsedImplicitly]
	public class LatestDocumentPerCaseStatisticPostAggregationFilter : IStatisticPostAggregationFilter
	{
		public IEnumerable<StatisticDto> Filter(IEnumerable<StatisticDto> source)
		{
			// take the most recent row per case
			source = IgnoreOlderJudgments(source);
			return MarkStatisticsThatAreSupersededByANewerEntry.Filter(source).Where(x => !x.IsHistory);
		}

		private static IEnumerable<StatisticDto> IgnoreOlderJudgments(IEnumerable<StatisticDto> source)
		{
			foreach (var group in source
				.OrderBy(x => x.CaseControlNumber)
				.ThenBy(x => x.CaseEventType == SuitCaseEventType.JudgmentTaken ||
					x.CaseEventType == SuitCaseEventType.TakeNothingJudgmentTaken ||
					x.CaseEventType == SuitCaseEventType.CourtCostsJudgmentTaken
					? 1 : 2)
				.GroupBy(x => new
				  {
					  x.CaseControlNumber,
					  CaseEventType = !x.IsSummary &&
						  (x.CaseEventType == SuitCaseEventType.JudgmentTaken ||
							  x.CaseEventType == SuitCaseEventType.TakeNothingJudgmentTaken ||
							  x.CaseEventType == SuitCaseEventType.CourtCostsJudgmentTaken)
						  ? 1 : 2
				  })
				)
			{
				switch (group.Key.CaseEventType)
				{
					case 1:
						var mostRecent = group.OrderBy(x => x.CreateDate).ThenBy(x => x.EventDate).Last();
						yield return mostRecent;
						break;
					case 2:
						foreach (var statisticDto in group)
						{
							yield return statisticDto;
						}
						break;
				}
			}
		}
	}

	public static class MarkStatisticsThatAreSupersededByANewerEntry
	{
		public static IEnumerable<StatisticDto> Filter(IEnumerable<StatisticDto> source)
		{
			foreach (var row in source
				.OrderBy(x => x.JurisdictionCode)
				.ThenBy(x => x.SubjurisdictionCode)
				.ThenBy(x => x.StatisticType.Key)
				.ThenBy(x => x.CaseEventType.Key)
				.ThenBy(x => x.SuitType?.StatisticDisplayOrderNumber ?? 1)
				.GroupBy(x => new
				  {
					  x.JurisdictionCode,
					  x.SubjurisdictionCode,
					  x.StatisticType,
					  x.CaseEventType,
					  DocumentType = x.DocumentType is null ? "" : x.DocumentType.Key,
					  x.LetterType,
					  x.CaseControlNumber,
					  x.SuitType
				  }))
			{
				var items = row.OrderBy(x => x.CreateDate).ThenBy(x => x.EventDate).ToList();
				foreach (var superseded in items.Take(items.LastIndex()))
				{
					superseded.IsHistory = true;
					yield return superseded;
				}
				var mostRecent = row.OrderBy(x => x.CreateDate).ThenBy(x => x.EventDate).Last();
				yield return mostRecent;
			}
		}
	}
}