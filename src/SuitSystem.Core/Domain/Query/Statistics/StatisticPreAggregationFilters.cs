using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public interface IStatisticPreAggregationFilter
	{
		IEnumerable<StatisticDto> Filter(IEnumerable<StatisticDto> source, bool forSummaryStatistics);
	}

	[UsedImplicitly]
	public class DoNothingStatisticPreAggregationFilter : IStatisticPreAggregationFilter
	{
		public IEnumerable<StatisticDto> Filter(IEnumerable<StatisticDto> source, bool forSummaryStatistics)
		{
			return source;
		}
	}

	[UsedImplicitly]
	public class RollUpDefendantsAndPropertiesPerCasePerDate : IStatisticPreAggregationFilter
	{
		public IEnumerable<StatisticDto> Filter(IEnumerable<StatisticDto> source, bool forSummaryStatistics)
		{
			return source
				.OrderBy(x => x.JurisdictionCode)
				.ThenBy(x => x.SubjurisdictionCode)
				.ThenBy(x => x.StatisticType.Key)
				.ThenBy(x => x.BankruptcyCaseEventStatusChangeDescription ?? x.CaseEventType.GetCaseEventDescription(x.DocumentType, x.LetterType, x.SuitType, x.JudgmentType, forSummaryStatistics))
				.ThenBy(x => x.EventDate)
				.ThenBy(x => x.CreateDate)
				.ThenBy(x => x.CaseControlNumber)
				.ThenBy(x => x.CauseNumber)
				.ThenBy(x => x.SuitType == null ? 1 : x.SuitType.StatisticDisplayOrderNumber)  // *** do not replace == with is here
				.GroupBy(x => new
				  {
					  x.JurisdictionCode,
					  x.SubjurisdictionCode,
					  x.StatisticType.Key,
					  Description = x.BankruptcyCaseEventStatusChangeDescription ?? x.CaseEventType.GetCaseEventDescription(x.DocumentType, x.LetterType, x.SuitType, x.JudgmentType, forSummaryStatistics),
					  x.EventDate,
					  x.CreateDate,
					  x.CaseControlNumber,
					  x.CauseNumber,
					  x.SuitType
				  })
				.Select(x => CreateStatisticFrom(x.ToList()));
		}

		private static StatisticDto CreateStatisticFrom(IList<StatisticDto> items)
		{
			var first = items.First();
			var byAccount = items.GroupBy(x => x.AccountNumber).ToList();
			var statistic = new StatisticDto
				                {
					                JurisdictionCode = first.JurisdictionCode,
					                SubjurisdictionCode = first.SubjurisdictionCode,
					                BankruptcyCaseEventStatusChangeDescription = first.BankruptcyCaseEventStatusChangeDescription,
					                BankruptcyCurrentStatusDescription = first.BankruptcyCurrentStatusDescription,
					                CaseEventType = first.CaseEventType,
					                StatisticType = first.StatisticType,
					                DocumentType = first.DocumentType,
					                LetterType = first.LetterType,
					                EventDate = first.EventDate,
					                CreateDate = first.CreateDate,
					                CaseControlNumber = first.CaseControlNumber,
					                CauseNumber = first.CauseNumber,
					                SuitType = first.SuitType,
									SuitFilingCounty = first.SuitFilingCounty,
					                JudgmentType = first.JudgmentType,
					                NumberOfAccounts = byAccount.Count,
					                NumberOfDefendants = items.GroupBy(x => x.DefendantId).Count(),
					                NumberOfItems = 1
				                };

			foreach (var account in byAccount)
			{
				var distinctPropertiesPerDefendant = account.GroupBy(x => x.DefendantId).First();
				foreach (var item in distinctPropertiesPerDefendant)
				{
					statistic.BaseTax += item.BaseTax;
					statistic.TotalDue += item.TotalDue;
				}
			}

			return statistic;
		}
	}

	[UsedImplicitly]
	public class RollUpDefendantsAndPropertiesPerCase : IStatisticPreAggregationFilter
	{
		public IEnumerable<StatisticDto> Filter(IEnumerable<StatisticDto> source, bool forSummaryStatistics)
		{
			return source
				.OrderBy(x => x.JurisdictionCode)
				.ThenBy(x => x.SubjurisdictionCode)
				.ThenBy(x => x.StatisticType.Key)
				.ThenBy(x => x.BankruptcyCaseEventStatusChangeDescription ?? x.CaseEventType.GetCaseEventDescription(x.DocumentType, x.LetterType, x.SuitType, x.JudgmentType, forSummaryStatistics))
				.ThenBy(x => x.CaseControlNumber)
				.ThenBy(x => x.CauseNumber)
				.ThenBy(x => x.SuitType == null ? 1 : x.SuitType.StatisticDisplayOrderNumber)  // *** do not replace == with is here
				.GroupBy(x => new
				  {
					  x.JurisdictionCode,
					  x.SubjurisdictionCode,
					  x.StatisticType.Key,
					  Description = x.BankruptcyCaseEventStatusChangeDescription ?? x.CaseEventType.GetCaseEventDescription(x.DocumentType, x.LetterType, x.SuitType, x.JudgmentType, forSummaryStatistics),
					  x.CaseControlNumber,
					  x.CauseNumber,
					  x.SuitType
				  })
				.Select(group => CreateStatisticFrom(group.ToList()));
		}

		private static StatisticDto CreateStatisticFrom(IList<StatisticDto> items)
		{
			var mostRecent = items.OrderBy(x => x.EventDate).Last();
			var byAccount = items.GroupBy(x => x.AccountNumber).ToList();
			var statistic = new StatisticDto
				                {
					                JurisdictionCode = mostRecent.JurisdictionCode,
					                SubjurisdictionCode = mostRecent.SubjurisdictionCode,
					                BankruptcyCaseEventStatusChangeDescription = mostRecent.BankruptcyCaseEventStatusChangeDescription,
					                BankruptcyCurrentStatusDescription = mostRecent.BankruptcyCurrentStatusDescription,
					                CaseEventType = mostRecent.CaseEventType,
					                StatisticType = mostRecent.StatisticType,
					                DocumentType = mostRecent.DocumentType,
					                LetterType = mostRecent.LetterType,
					                EventDate = mostRecent.EventDate,
					                CreateDate = mostRecent.CreateDate,
					                CaseControlNumber = mostRecent.CaseControlNumber,
					                CauseNumber = mostRecent.CauseNumber,
					                SuitType = mostRecent.SuitType,
									SuitFilingCounty = mostRecent.SuitFilingCounty,
					                JudgmentType = mostRecent.JudgmentType,
					                NumberOfAccounts = byAccount.Count,
					                NumberOfDefendants = items.GroupBy(x => x.DefendantId).Count(),
					                NumberOfItems = 1
				                };

			foreach (var account in byAccount)
			{
				var item = account.OrderByDescending(x => x.EventDate).First();
				statistic.BaseTax += item.BaseTax;
				statistic.TotalDue += item.TotalDue;
			}

			return statistic;
		}
	}
}