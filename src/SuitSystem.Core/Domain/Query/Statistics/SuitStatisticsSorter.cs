using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public interface ISuitStatisticsSorter
	{
		StatisticReportSection GetSectionSortKey(StatisticDto statisticDto);
		IEnumerable<StatisticDto> Sort(IEnumerable<StatisticDto> statisticResults, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache);
	}

	[UsedImplicitly]
	public class SuitStatisticsSorter : ISuitStatisticsSorter
	{
		public IEnumerable<StatisticDto> Sort(IEnumerable<StatisticDto> statisticResults, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
		{
			return statisticResults
				.OrderBy(statisticDto => GetSectionSortKey(statisticDto).ReportSectionId)
				.ThenBy(x=>GetJurisdictionDisplayOrderNumber(x, jurisdictionCache))
				.ThenBy(x=>GetJurisdictionSortNameKey(x, jurisdictionCache))
				.ThenBy(x => GetSubjurisdictionSortKey(x, subjurisdictionCache))
				.ThenBy(GetStatisticSortKey)
				.ThenBy(x => x.SuitType == null ? 1 : x.SuitType.StatisticDisplayOrderNumber)  // *** do not replace == with is here
				.ThenBy(x => x.CreateDate)
				.ThenBy(x => x.EventDate?.Date ?? x.EventDate)
				.ThenBy(x => x.CauseNumber)
				.ThenBy(x => x.CaseControlNumber);
		}

		public StatisticReportSection GetSectionSortKey(StatisticDto statisticDto)
		{
			if (statisticDto.CaseEventType == SuitCaseEventType.DocumentCreated)
			{
				if (DefendantPerCaseEventTypeSuitStatisticWhereClause.LetterDocuments.Contains(statisticDto.DocumentType))
				{
					return StatisticReportSection.Letters;
				}
				return StatisticReportSection.Documents;
			}
			return StatisticReportSection.Status;
		}

		private static int GetJurisdictionDisplayOrderNumber(StatisticDto statisticDto, JurisdictionCache jurisdictionCache)
		{
			return jurisdictionCache.TryGet(statisticDto.JurisdictionCode)?.DisplayOrderNumber ?? 0;
		}

		private static string GetJurisdictionSortNameKey(StatisticDto statisticDto, JurisdictionCache jurisdictionCache)
		{
			return jurisdictionCache.TryGet(statisticDto.JurisdictionCode)?.ContractSortName;
		}

		private static int GetStatisticSortKey(StatisticDto statisticDto)
		{
			if (statisticDto.CaseEventType != SuitCaseEventType.DocumentCreated)
			{
				return statisticDto.CaseEventType.StatisticDisplayOrderNumber;
			}
			var statisticSortKey = statisticDto.DocumentType.StatisticDisplayOrderNumber * 10;
			if (statisticDto.DocumentType == DocumentType.PreSuitDemandLetter)
			{
				var capacity = Capacity.GetFor(statisticDto.LetterType);
				if (!(capacity is null))
				{
					statisticSortKey += capacity.StatisticsDisplayOrderNumber;
				}
			}
			return statisticSortKey;
		}

		public static int GetSubjurisdictionSortKey(StatisticDto statisticDto, SubjurisdictionCache subjurisdictionCache)
		{
			if (statisticDto.SubjurisdictionCode is null)
			{
				return 0;
			}
			return subjurisdictionCache.TryGet(Subjurisdiction.CreateKey(statisticDto.JurisdictionCode, statisticDto.SubjurisdictionCode))?.DisplayOrderNumber ?? 0;
		}
	}
}