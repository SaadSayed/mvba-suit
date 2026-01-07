using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public static class ExpressionExtensions
	{
		private class ExpressionParameterReplacer : ExpressionVisitor
		{
			public ExpressionParameterReplacer(IList<ParameterExpression> fromParameters, IList<ParameterExpression> toParameters)
			{
				ParameterReplacements = new Dictionary<ParameterExpression, ParameterExpression>();
				for (var i = 0; i != fromParameters.Count && i != toParameters.Count; i++)
					ParameterReplacements.Add(fromParameters[i], toParameters[i]);
			}
			private IDictionary<ParameterExpression, ParameterExpression> ParameterReplacements
			{
				get;
			}
			protected override Expression VisitParameter(ParameterExpression node)
			{
				if (ParameterReplacements.TryGetValue(node, out var replacement))
					node = replacement;
				return base.VisitParameter(node);
			}
		}

		public static Expression<Func<T, bool>> AndAll<T>(this IEnumerable<Expression<Func<T, bool>>> items, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			var expressions = new Queue<Expression<Func<T, bool>>>(items);
			while (expressions.Count > 1)
			{
				var a = expressions.Dequeue();
				var b = expressions.Dequeue();
				var combined = a.AndWith(b, queryProcessorType);
				expressions.Enqueue(combined);
			}
			var query = expressions.Dequeue();
			return query;
		}

		public static Expression<Func<T, bool>> AndWith<T>(this Expression<Func<T, bool>> expression1, Expression<Func<T, bool>> expression2, QueryProcessorType queryProcessorType)
		{
			switch (queryProcessorType)
			{
				case QueryProcessorType.NHibernate:
				{
					var binaryExpression = Expression.AndAlso(expression1.Body, expression2.Body);
					var func = Expression.Lambda<Func<T, bool>>(binaryExpression, expression1.Parameters.Single());
					return func;
				}
				case QueryProcessorType.Linq:
				{
					var visit = new ExpressionParameterReplacer(expression2.Parameters, expression1.Parameters).Visit(expression2.Body);
					var binaryExpression = Expression.AndAlso(expression1.Body, visit);
					var func = Expression.Lambda<Func<T, bool>>(binaryExpression, expression1.Parameters);
					return func;

//					// http://stackoverflow.com/questions/13967523/andalso-between-several-expressionfunct-bool-referenced-from-scope
//					var param = expression1.Parameters[0];
//					if (ReferenceEquals(param, expression2.Parameters[0]))
//					{
//						// simple version
//						return Expression.Lambda<Func<T, bool>>(
//							Expression.AndAlso(expression1.Body, expression2.Body), param);
//					}
//					// otherwise, keep expr1 "as is" and invoke expr2
//					return Expression.Lambda<Func<T, bool>>(
//						Expression.AndAlso(
//							expression1.Body,
//							Expression.Invoke(expression2, param)), param);
				}
				default:
					throw new NotImplementedException("don't know how to build AndWith query for QueryProcessorType " + queryProcessorType);
			}
		}

		public static Expression<Func<T, bool>> OrAll<T>(this IEnumerable<Expression<Func<T, bool>>> items, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			var expressions = new Queue<Expression<Func<T, bool>>>(items);
			while (expressions.Count > 1)
			{
				var a = expressions.Dequeue();
				var b = expressions.Dequeue();
				var combined = a.OrWith(b, queryProcessorType);
				expressions.Enqueue(combined);
			}
			var query = expressions.Dequeue();
			return query;
		}

		public static Expression<Func<T, bool>> OrWith<T>(this Expression<Func<T, bool>> expression1, Expression<Func<T, bool>> expression2, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			switch (queryProcessorType)
			{
				case QueryProcessorType.NHibernate:
				{
					var binaryExpression = Expression.OrElse(expression1.Body, expression2.Body);
					var func = Expression.Lambda<Func<T, bool>>(binaryExpression, expression1.Parameters.Single());
					return func;
				}
				case QueryProcessorType.Linq:
				{
					var visit = new ExpressionParameterReplacer(expression2.Parameters, expression1.Parameters).Visit(expression2.Body);
					var binaryExpression = Expression.OrElse(expression1.Body, visit);
					var func = Expression.Lambda<Func<T, bool>>(binaryExpression, expression1.Parameters);
					return func;
//					// http://stackoverflow.com/questions/13967523/andalso-between-several-expressionfunct-bool-referenced-from-scope
//					var param = expression1.Parameters[0];
//					if (ReferenceEquals(param, expression2.Parameters[0]))
//					{
//						// simple version
//						return Expression.Lambda<Func<T, bool>>(
//							Expression.OrElse(expression1.Body, expression2.Body), param);
//					}
//					// otherwise, keep expr1 "as is" and invoke expr2
//					return Expression.Lambda<Func<T, bool>>(
//						Expression.OrElse(
//							expression1.Body,
//							Expression.Invoke(expression2, param)), param);
				}
				default:
					throw new NotImplementedException("don't know how to build OrWith query for QueryProcessorType " + queryProcessorType);
			}
		}
	}
}