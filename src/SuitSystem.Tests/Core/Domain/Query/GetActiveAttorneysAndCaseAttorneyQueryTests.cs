using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Tests.Core.Domain.Query
{
	[UsedImplicitly]
	public class GetActiveAttorneysAndCaseAttorneyQueryTests
	{
		[TestFixture]
		public class When_asked_to_build_an_expression
		{
			private List<Attorney> _collection;
			private Expression<Func<Attorney, bool>> _expression;
			private Attorney _input;
			private List<Attorney> _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_input = null;
				_collection = new List<Attorney>
					{
						new Attorney
							{
								Id = 6,
								Name = "Bob",
								BarNumber = "abc",
								Active = true
							},
						new Attorney
							{
								Id = 7,
								Name = "John",
								BarNumber = "bcd",
								Active = true
							},
						new Attorney
							{
								Id = 8,
								Name = "James",
								BarNumber = "cde",
								Active = false
							}
					};
			}

			[Test][Retry(2)]
			public void Given_a_non_null_attorney_that_has_a_bar_number()
			{
				Test.Verify(
					with_a_non_null_attorney_that_has_a_bar_number,
					when_asked_to_build_an_expression,
					should_not_return_null,
					when_the_expression_is_executed_against_a_collection,
					should_find_active_attorneys_in_the_collection,
					should_find_the_input
					);
			}

			[Test][Retry(2)]
			public void Given_a_null_attorney()
			{
				Test.Verify(
					with_a_null_attorney,
					when_asked_to_build_an_expression,
					should_not_return_null,
					when_the_expression_is_executed_against_a_collection,
					should_find_active_attorneys_in_the_collection
					);
			}

			private void should_find_active_attorneys_in_the_collection()
			{
				var expected = _collection.Where(x => x.Active).ToList();
				_result.Intersect(expected).Count().ShouldBeEqualTo(expected.Count);
			}

			private void should_find_the_input()
			{
				_collection.Intersect(new[] { _input }).Count().ShouldBeEqualTo(1);
			}

			private void should_not_return_null()
			{
				_expression.ShouldNotBeNull();
			}

			private void when_asked_to_build_an_expression()
			{
				_expression = new GetActiveAttorneysAndCaseAttorneyQuery(_input).GetExpression(QueryProcessorType.Linq);
			}

			private void when_the_expression_is_executed_against_a_collection()
			{
				var compiled = _expression.Compile();
				_result = _collection.Where(compiled).ToList();
			}

			private void with_a_non_null_attorney_that_has_a_bar_number()
			{
				_input = _collection.First(x => x.BarNumber.Length > 0);
			}

			private void with_a_null_attorney()
			{
				_input = null;
			}
		}
	}
}