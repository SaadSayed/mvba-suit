using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Tests.Core.Domain.Query.Statistics
{
	[UsedImplicitly]
	public class LatestDocumentPerCaseStatisticPostAggregationFilterTests
	{
		[UsedImplicitly]
		public class When_asked_to_filter
		{
			[UsedImplicitly]
			public class Given_non_summary_records
			{
				[TestFixture]
				public class Given_a_JudgmentTaken_and_a_CourtCostJudgmentTaken_record_for_a_case
				{
					[Test][Retry(2)]
					public void Should_keep_only_the_most_recent_record()
					{
						var records = new List<StatisticDto>
							              {
								              new StatisticDto
									              {
										              CaseControlNumber = "a",
										              EventDate = new DateTime(2012, 10, 27),
										              CreateDate = new DateTime(2012, 10, 27),
										              CaseEventType = SuitCaseEventType.JudgmentTaken,
										              StatisticType = StatisticType.CaseStatusChanged
									              },
								              new StatisticDto
									              {
										              CaseControlNumber = "a",
										              EventDate = new DateTime(2012, 10, 28),
										              CreateDate = new DateTime(2012, 10, 26),
										              CaseEventType = SuitCaseEventType.CourtCostsJudgmentTaken,
										              StatisticType = StatisticType.CaseStatusChanged
									              }
							              };
						var filter = new LatestDocumentPerCaseStatisticPostAggregationFilter();
						var result = filter.Filter(records).ToList();
						result.Count.ShouldBeEqualTo(1);
						var first = result.First();
						first.CaseEventType.ShouldBeEqualTo(SuitCaseEventType.JudgmentTaken);
						first.CreateDate.ShouldBeEqualTo(new DateTime(2012, 10, 27));
					}
				}

				[TestFixture]
				public class Given_a_JudgmentTaken_and_a_TakeNothingJudgmentTaken_record_for_a_case
				{
					[Test][Retry(2)]
					public void Should_keep_only_the_most_recent_record()
					{
						var records = new List<StatisticDto>
							              {
								              new StatisticDto
									              {
										              CaseControlNumber = "a",
										              EventDate = new DateTime(2012, 10, 27),
										              CreateDate = new DateTime(2012, 10, 27),
										              CaseEventType = SuitCaseEventType.TakeNothingJudgmentTaken,
										              StatisticType = StatisticType.CaseStatusChanged
									              },
								              new StatisticDto
									              {
										              CaseControlNumber = "a",
										              EventDate = new DateTime(2012, 10, 28),
										              CreateDate = new DateTime(2012, 10, 26),
										              CaseEventType = SuitCaseEventType.JudgmentTaken,
										              StatisticType = StatisticType.CaseStatusChanged
									              }
							              };
						var filter = new LatestDocumentPerCaseStatisticPostAggregationFilter();
						var result = filter.Filter(records).ToList();
						result.Count.ShouldBeEqualTo(1);
						var first = result.First();
						first.CaseEventType.ShouldBeEqualTo(SuitCaseEventType.TakeNothingJudgmentTaken);
						first.CreateDate.ShouldBeEqualTo(new DateTime(2012, 10, 27));
					}
				}

				[TestFixture]
				public class Given_two_JudgmentTaken_records
				{
					[Test][Retry(2)]
					public void Should_keep_only_the_most_recent_record()
					{
						var records = new List<StatisticDto>
							              {
								              new StatisticDto
									              {
										              CaseControlNumber = "a",
										              EventDate = new DateTime(2012, 10, 27),
										              CreateDate = new DateTime(2012, 10, 27),
										              CaseEventType = SuitCaseEventType.JudgmentTaken,
										              StatisticType = StatisticType.CaseStatusChanged
									              },
								              new StatisticDto
									              {
										              CaseControlNumber = "a",
										              EventDate = new DateTime(2012, 10, 28),
										              CreateDate = new DateTime(2012, 10, 26),
										              CaseEventType = SuitCaseEventType.JudgmentTaken,
										              StatisticType = StatisticType.CaseStatusChanged
									              }
							              };
						var filter = new LatestDocumentPerCaseStatisticPostAggregationFilter();
						var result = filter.Filter(records).ToList();
						result.Count.ShouldBeEqualTo(1);
						var first = result.First();
						first.CreateDate.ShouldBeEqualTo(new DateTime(2012, 10, 27));
					}
				}
			}

			[UsedImplicitly]
			public class Given_summary_records
			{
				[TestFixture]
				public class Given_a_JudgmentTaken_and_a_CourtCostJudgmentTaken_record_for_a_case
				{
					[Test][Retry(2)]
					public void Should_return_all_records()
					{
						var records = new List<StatisticDto>
							              {
								              new StatisticDto
									              {
										              CaseControlNumber = "a",
										              EventDate = new DateTime(2012, 10, 27),
										              CreateDate = new DateTime(2012, 10, 27),
										              CaseEventType = SuitCaseEventType.JudgmentTaken,
										              StatisticType = StatisticType.CaseStatusChanged,
													  IsSummary = true
									              },
								              new StatisticDto
									              {
										              CaseControlNumber = "a",
										              EventDate = new DateTime(2012, 10, 28),
										              CreateDate = new DateTime(2012, 10, 26),
										              CaseEventType = SuitCaseEventType.CourtCostsJudgmentTaken,
										              StatisticType = StatisticType.CaseStatusChanged,
													  IsSummary = true
									              }
							              };
						var filter = new LatestDocumentPerCaseStatisticPostAggregationFilter();
						var result = filter.Filter(records).ToList();
						result.Count.ShouldBeEqualTo(2);
					}
				}
			}
		}
	}
}