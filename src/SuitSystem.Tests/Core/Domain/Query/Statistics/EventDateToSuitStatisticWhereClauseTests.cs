using System;
using System.Linq.Expressions;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Tests.Core.Domain.Query.Statistics
{
	[UsedImplicitly]
	public class EventDateToSuitStatisticWhereClauseTests
	{
		[TestFixture]
		public class Apply
		{
			private EventDateToSuitStatisticWhereClause _clause;

			[SetUp]
			public void BeforeEachTest()
			{
				_clause = new EventDateToSuitStatisticWhereClause();
			}

			[Test][Retry(2)]
			public void Given_a_Suit_statistic_with_non_null_event_date_equal_to_EventDateTo__should_return_true()
			{
				Expression<Func<Statistic, bool>> whereClause = x => true;
				var statisticRequest = new StatisticRequest
					{
						EventDateTo = new DateTime(2012, 8, 1, 23, 59, 59)
					};

				var updatedExpression = _clause.Apply(whereClause, statisticRequest, QueryProcessorType.Linq);
				var compiled = updatedExpression.Compile();
				var suitStatistic = new Statistic
					{
						EventDate = new DateTime(2012, 8, 1, 23, 59, 59),
						CreateDate = new DateTime(2013, 1, 1)
					};
				var result = compiled.Invoke(suitStatistic);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_Suit_statistic_with_non_null_event_date_greater_than_EventDateTo__should_return_false()
			{
				Expression<Func<Statistic, bool>> whereClause = x => true;
				var statisticRequest = new StatisticRequest
					{
						EventDateTo = new DateTime(2012, 8, 1, 23, 59, 59)
					};

				var updatedExpression = _clause.Apply(whereClause, statisticRequest, QueryProcessorType.Linq);
				var compiled = updatedExpression.Compile();
				var suitStatistic = new Statistic
					{
						EventDate = new DateTime(2012, 8, 2),
						CreateDate = new DateTime(2013, 1, 1)
					};
				var result = compiled.Invoke(suitStatistic);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_Suit_statistic_with_non_null_event_date_less_than_EventDateTo__should_return_true()
			{
				Expression<Func<Statistic, bool>> whereClause = x => true;
				var statisticRequest = new StatisticRequest
					{
						EventDateTo = new DateTime(2012, 8, 1, 23, 59, 59)
					};

				var updatedExpression = _clause.Apply(whereClause, statisticRequest, QueryProcessorType.Linq);
				var compiled = updatedExpression.Compile();
				var suitStatistic = new Statistic
					{
						EventDate = new DateTime(2012, 8, 1, 0, 0, 0),
						CreateDate = new DateTime(2013, 1, 1)
					};
				var result = compiled.Invoke(suitStatistic);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_Suit_statistic_with_null_event_date_and_create_date_is_equal_to_EventDateTo__should_return_true()
			{
				Expression<Func<Statistic, bool>> whereClause = x => true;
				var statisticRequest = new StatisticRequest
					{
						EventDateTo = new DateTime(2012, 8, 1, 23, 59, 59)
					};

				var updatedExpression = _clause.Apply(whereClause, statisticRequest, QueryProcessorType.Linq);
				var compiled = updatedExpression.Compile();
				var suitStatistic = new Statistic
					{
						EventDate = null,
						CreateDate = new DateTime(2012, 8, 1, 23, 59, 59)
					};
				var result = compiled.Invoke(suitStatistic);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_Suit_statistic_with_null_event_date_and_create_date_is_greater_than_EventDateTo__should_return_false()
			{
				Expression<Func<Statistic, bool>> whereClause = x => true;
				var statisticRequest = new StatisticRequest
					{
						EventDateTo = new DateTime(2012, 8, 1, 23, 59, 59)
					};

				var updatedExpression = _clause.Apply(whereClause, statisticRequest, QueryProcessorType.Linq);
				var compiled = updatedExpression.Compile();
				var suitStatistic = new Statistic
					{
						EventDate = null,
						CreateDate = new DateTime(2012, 8, 2)
					};
				var result = compiled.Invoke(suitStatistic);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_Suit_statistic_with_null_event_date_and_create_date_is_less_than_EventDateTo__should_return_true()
			{
				Expression<Func<Statistic, bool>> whereClause = x => true;
				var statisticRequest = new StatisticRequest
					{
						EventDateTo = new DateTime(2012, 8, 1, 23, 59, 59)
					};

				var updatedExpression = _clause.Apply(whereClause, statisticRequest, QueryProcessorType.Linq);
				var compiled = updatedExpression.Compile();
				var suitStatistic = new Statistic
					{
						EventDate = null,
						CreateDate = new DateTime(2012, 8, 1, 0, 0, 1)
					};
				var result = compiled.Invoke(suitStatistic);
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Matches
		{
			private EventDateToSuitStatisticWhereClause _clause;

			[SetUp]
			public void BeforeEachTest()
			{
				_clause = new EventDateToSuitStatisticWhereClause();
			}

			[Test][Retry(2)]
			public void Given_non_null_EventDateTo__should_return_true()
			{
				var statisticRequest = new StatisticRequest
					{
						EventDateTo = new DateTime(2012, 8, 1)
					};
				var result = _clause.Matches(statisticRequest);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null_EventDateTo__should_return_false()
			{
				var statisticRequest = new StatisticRequest
					{
						EventDateTo = null
					};
				var result = _clause.Matches(statisticRequest);
				result.ShouldBeFalse();
			}
		}
	}
}