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
	public class CreateDateToBankruptcyStatisticWhereClauseTests
	{
		[TestFixture]
		public class Apply
		{
			private CreateDateToBankruptcyStatisticWhereClause _clause;

			[SetUp]
			public void BeforeEachTest()
			{
				_clause = new CreateDateToBankruptcyStatisticWhereClause();
			}

			[Test][Retry(2)]
			public void Given_a_bankruptcy_statistic_create_date_equal_to_CreateDateTo__should_return_true()
			{
				Expression<Func<BankruptcyStatistic, bool>> whereClause = x => true;
				var statisticRequest = new StatisticRequest
					{
						CreateDateTo = new DateTime(2012, 8, 1, 23, 59, 59)
					};

				var updatedExpression = _clause.Apply(whereClause, statisticRequest, QueryProcessorType.Linq);
				var compiled = updatedExpression.Compile();
				var bankruptcyStatistic = new BankruptcyStatistic
					{
						CreateDate = new DateTime(2012, 8, 1, 23, 59, 59)
					};
				var result = compiled.Invoke(bankruptcyStatistic);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_bankruptcy_statistic_with_create_date_greater_than_CreateDateTo__should_return_false()
			{
				Expression<Func<BankruptcyStatistic, bool>> whereClause = x => true;
				var statisticRequest = new StatisticRequest
					{
						CreateDateTo = new DateTime(2012, 8, 1, 23, 59, 59)
					};

				var updatedExpression = _clause.Apply(whereClause, statisticRequest, QueryProcessorType.Linq);
				var compiled = updatedExpression.Compile();
				var bankruptcyStatistic = new BankruptcyStatistic
					{
						CreateDate = new DateTime(2012, 8, 2)
					};
				var result = compiled.Invoke(bankruptcyStatistic);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_bankruptcy_statistic_with_create_date_less_than_CreateDateTo__should_return_true()
			{
				Expression<Func<BankruptcyStatistic, bool>> whereClause = x => true;
				var statisticRequest = new StatisticRequest
					{
						CreateDateTo = new DateTime(2012, 8, 1, 23, 59, 59)
					};

				var updatedExpression = _clause.Apply(whereClause, statisticRequest, QueryProcessorType.Linq);
				var compiled = updatedExpression.Compile();
				var bankruptcyStatistic = new BankruptcyStatistic
					{
						CreateDate = new DateTime(2012, 8, 1, 0, 0, 0)
					};
				var result = compiled.Invoke(bankruptcyStatistic);
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Matches
		{
			private CreateDateToBankruptcyStatisticWhereClause _clause;

			[SetUp]
			public void BeforeEachTest()
			{
				_clause = new CreateDateToBankruptcyStatisticWhereClause();
			}

			[Test][Retry(2)]
			public void Given_non_null_CreateDateTo__should_return_true()
			{
				var statisticRequest = new StatisticRequest
					{
						CreateDateTo = new DateTime(2012, 8, 1)
					};
				var result = _clause.Matches(statisticRequest);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null_CreateDateTo__should_return_false()
			{
				var statisticRequest = new StatisticRequest
					{
						CreateDateTo = null
					};
				var result = _clause.Matches(statisticRequest);
				result.ShouldBeFalse();
			}
		}
	}
}