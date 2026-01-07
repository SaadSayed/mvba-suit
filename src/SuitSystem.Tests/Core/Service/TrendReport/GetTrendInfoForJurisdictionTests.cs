using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Tests.Core.Service.TrendReport
{
	[UsedImplicitly]
	public class GetTrendInfoForJurisdictionTests
	{
		[TestFixture]
		public class When_asked_to_get_date_ranges
		{
			[Test][Retry(2)]
			public void Given_current_date_before_June_30__Should_get_correct_ranges()
			{
				var currentDate = new DateTime(2021, 6, 29);
				var result = GetTrendInfoForJurisdiction.GetDateRanges(currentDate);
				var newest = result.Last();
				newest.Item1.ShouldBeEqualTo(new DateTime(2020, 7, 1));
				newest.Item2.ShouldBeEqualTo(new DateTime(2021, 5, 31)); // last day of previous month

				var latestMinus1 = result.Skip(2).First();
				latestMinus1.Item1.ShouldBeEqualTo(new DateTime(2019, 7, 1));
				latestMinus1.Item2.ShouldBeEqualTo(new DateTime(2020, 6, 30));

				var oldestPlus1 = result.Skip(1).First();
				oldestPlus1.Item1.ShouldBeEqualTo(new DateTime(2018, 7, 1));
				oldestPlus1.Item2.ShouldBeEqualTo(new DateTime(2019, 6, 30));

				var oldest = result.First();
				oldest.Item1.ShouldBeEqualTo(new DateTime(2017, 7, 1));
				oldest.Item2.ShouldBeEqualTo(new DateTime(2018, 6, 30));
			}
			[Test][Retry(2)]
			public void Given_current_date_on_June_30__Should_get_correct_ranges()
			{
				var currentDate = new DateTime(2021, 6, 30);
				var result = GetTrendInfoForJurisdiction.GetDateRanges(currentDate);
				var newest = result.Last();
				newest.Item1.ShouldBeEqualTo(new DateTime(2020, 7, 1));
				newest.Item2.ShouldBeEqualTo(new DateTime(2021, 5, 31)); // last day of previous month

				var latestMinus1 = result.Skip(2).First();
				latestMinus1.Item1.ShouldBeEqualTo(new DateTime(2019, 7, 1));
				latestMinus1.Item2.ShouldBeEqualTo(new DateTime(2020, 6, 30));

				var oldestPlus1 = result.Skip(1).First();
				oldestPlus1.Item1.ShouldBeEqualTo(new DateTime(2018, 7, 1));
				oldestPlus1.Item2.ShouldBeEqualTo(new DateTime(2019, 6, 30));

				var oldest = result.First();
				oldest.Item1.ShouldBeEqualTo(new DateTime(2017, 7, 1));
				oldest.Item2.ShouldBeEqualTo(new DateTime(2018, 6, 30));
			}
			[Test][Retry(2)]
			public void Given_current_date_on_July_1__Should_get_correct_ranges()
			{
				var currentDate = new DateTime(2021, 7, 1);
				var result = GetTrendInfoForJurisdiction.GetDateRanges(currentDate);
				var newest = result.Last();
				newest.Item1.ShouldBeEqualTo(new DateTime(2020, 7, 1));
				newest.Item2.ShouldBeEqualTo(new DateTime(2021, 6, 30)); // last day of previous month

				var latestMinus1 = result.Skip(2).First();
				latestMinus1.Item1.ShouldBeEqualTo(new DateTime(2019, 7, 1));
				latestMinus1.Item2.ShouldBeEqualTo(new DateTime(2020, 6, 30));

				var oldestPlus1 = result.Skip(1).First();
				oldestPlus1.Item1.ShouldBeEqualTo(new DateTime(2018, 7, 1));
				oldestPlus1.Item2.ShouldBeEqualTo(new DateTime(2019, 6, 30));

				var oldest = result.First();
				oldest.Item1.ShouldBeEqualTo(new DateTime(2017, 7, 1));
				oldest.Item2.ShouldBeEqualTo(new DateTime(2018, 6, 30));
			}
			[Test][Retry(2)]
			public void Given_current_date_after_July_1__Should_get_correct_ranges()
			{
				var currentDate = new DateTime(2021, 12, 31);
				var result = GetTrendInfoForJurisdiction.GetDateRanges(currentDate);
				var newest = result.Last();
				newest.Item1.ShouldBeEqualTo(new DateTime(2021, 7, 1));
				newest.Item2.ShouldBeEqualTo(new DateTime(2021, 11, 30)); // last day of previous month

				var latestMinus1 = result.Skip(2).First();
				latestMinus1.Item1.ShouldBeEqualTo(new DateTime(2020, 7, 1));
				latestMinus1.Item2.ShouldBeEqualTo(new DateTime(2021, 6, 30));

				var oldestPlus1 = result.Skip(1).First();
				oldestPlus1.Item1.ShouldBeEqualTo(new DateTime(2019, 7, 1));
				oldestPlus1.Item2.ShouldBeEqualTo(new DateTime(2020, 6, 30));

				var oldest = result.First();
				oldest.Item1.ShouldBeEqualTo(new DateTime(2018, 7, 1));
				oldest.Item2.ShouldBeEqualTo(new DateTime(2019, 6, 30));
			}
		}
	}
}