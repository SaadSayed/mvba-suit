using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public interface ISuitStatisticsAggregator : IStatisticAggregator
	{
	}

	[UsedImplicitly]
	public class SuitStatisticsAggregator : ISuitStatisticsAggregator
	{
		public IEnumerable<StatisticDto> Aggregate(IEnumerable<StatisticDto> source, bool forSummaryStatistics)
		{
			return source
				.OrderBy(x => x.JurisdictionCode)
				.ThenBy(x => x.SubjurisdictionCode)
				.ThenBy(x => x.StatisticType.Key)
				.ThenBy(x => x.CaseEventType.GetCaseEventDescription(x.DocumentType, x.LetterType, x.SuitType, x.JudgmentType, forSummaryStatistics))
				.ThenBy(x => x.SuitType == null ? 1 : x.SuitType.StatisticDisplayOrderNumber)  // *** do not replace == with is here
				.GroupBy(x => new
				  {
					  x.JurisdictionCode,
					  x.SubjurisdictionCode,
					  x.StatisticType.Key,
					  Description = x.CaseEventType.GetCaseEventDescription(x.DocumentType, x.LetterType, x.SuitType, x.JudgmentType, forSummaryStatistics),
					  x.SuitType
				  })
				.Select(group => CreateStatisticFrom(group.ToList()));
		}

		private static StatisticDto CreateStatisticFrom(IList<StatisticDto> items)
		{
			// uncomment this block, then debug and look at the output variable to get an Excel friendly list
			// of where the values in the summary are coming from.

//			var orderedItems = items.OrderBy(x => x.CreateDate).ThenBy(x => x.EventDate).ThenBy(x => x.CaseControlNumber).ToList();
//			var sb = new System.Text.StringBuilder();
//			foreach(var item in orderedItems)
//			{
//				sb.AppendFormat("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}\t{9}\t{10}\t{11}\n",
//				                "Bastrop County",
//				                "",
//				                item.CaseEventType.GetCaseEventDescription(item.DocumentType, item.LetterType),
//								(item.EventDate is null ? item.CreateDate : item.EventDate.Value.Date).ToShortDateString(),
//									 item.CreateDate.ToShortDateString(),
//									 item.CaseControlNumber,
//									 item.CauseNumber,
//				                item.NumberOfItems,
//				                item.NumberOfDefendants,
//				                item.NumberOfAccounts,
//				                item.BaseTax.FormatAsDollarValue(),
//				                item.TotalDue.FormatAsDollarValue());
//			}
//			var output = sb.ToString();

			var first = items.First();
			var statistic = new StatisticDto
				                {
					                JurisdictionCode = first.JurisdictionCode,
					                SubjurisdictionCode = first.SubjurisdictionCode,
					                StatisticType = first.StatisticType,
					                CaseEventType = first.CaseEventType,
					                DocumentType = first.DocumentType,
					                LetterType = first.LetterType,
					                SuitType = first.SuitType,
					                JudgmentType = first.JudgmentType,
					                NumberOfAccounts = 0,
					                NumberOfDefendants = 0,
					                NumberOfItems = 0,
					                IsSummary = true
				                };

			foreach (var group in items.GroupBy(x => x.CaseControlNumber))
			{
				var item = group.OrderBy(x => x.CreateDate).ThenBy(x => x.EventDate).Last();
				statistic.NumberOfDefendants += item.NumberOfDefendants;
				statistic.NumberOfAccounts += item.NumberOfAccounts;
				statistic.NumberOfItems++;
				statistic.BaseTax += item.BaseTax;
				statistic.TotalDue += item.TotalDue;
			}

			return statistic;
		}
	}
}