using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public interface IBankruptcyStatisticsAggregator : IStatisticAggregator
	{
	}

	[UsedImplicitly]
	public class BankruptcyStatisticsAggregator : IBankruptcyStatisticsAggregator
	{
		public IEnumerable<StatisticDto> Aggregate(IEnumerable<StatisticDto> source, bool forSummaryStatistics)
		{
			return source
				.OrderBy(x => x.JurisdictionCode)
				.ThenBy(x => x.SubjurisdictionCode)
				.ThenBy(x => x.BankruptcyCaseEventStatusChangeDescription ?? x.CaseEventType.GetCaseEventDescription(x.DocumentType, x.LetterType, x.SuitType, x.JudgmentType, forSummaryStatistics))
				.GroupBy(x => new
				  {
					  x.JurisdictionCode,
					  x.SubjurisdictionCode,
					  Description = x.BankruptcyCaseEventStatusChangeDescription ?? x.CaseEventType.GetCaseEventDescription(x.DocumentType, x.LetterType, x.SuitType, x.JudgmentType, forSummaryStatistics)
				  })
				.Select(x => CreateStatisticFrom(x.ToList()));
		}

		private static StatisticDto CreateStatisticFrom(IList<StatisticDto> items)
		{
			// uncomment this block, then debug and look at the output variable to get an Excel friendly list
			// of where the values in the summary are coming from.

//			var orderedItems = items.OrderBy(x => x.CreateDate).ThenBy(x => x.EventDate).ThenBy(x => x.CaseControlNumber).ToList();
//			var sb = new StringBuilder();
//			foreach (var item in orderedItems)
//			{
//				sb.AppendFormat("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\n",
//				                "Bastrop County",
//				                "",
//				                item.BankruptcyCaseEventStatusChangeDescription ?? item.CaseEventType.GetCaseEventDescription(item.DocumentType, item.LetterType, item.SuitType, item.JudgmentType),
//				                item.NumberOfItems,
//				                item.NumberOfAccounts,
//				                item.BaseTax,
//				                item.TotalDue);
//			}
//			var output = sb.ToString();

			var first = items.First();
			var statistic = new StatisticDto
				                {
					                JurisdictionCode = first.JurisdictionCode,
					                SubjurisdictionCode = first.SubjurisdictionCode,
					                BankruptcyCaseEventStatusChangeDescription = first.BankruptcyCaseEventStatusChangeDescription,
					                BankruptcyCurrentStatusDescription = first.BankruptcyCurrentStatusDescription,
					                StatisticType = first.StatisticType,
					                CaseEventType = first.CaseEventType,
					                DocumentType = first.DocumentType,
					                LetterType = first.LetterType,
					                NumberOfAccounts = 0,
					                NumberOfDefendants = 0,
					                NumberOfItems = 0
				                };

			foreach (var group in items.GroupBy(x => x.CaseControlNumber))
			{
				statistic.NumberOfItems++;
				foreach (var item in group)
				{
					statistic.NumberOfAccounts += item.NumberOfAccounts;
					statistic.BaseTax += item.BaseTax;
					statistic.TotalDue += item.TotalDue;
				}
			}

			return statistic;
		}
	}
}