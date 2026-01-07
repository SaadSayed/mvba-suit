using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using FluentNHibernate.Conventions;

using NHibernate.Criterion;

using SuitSystem.Core.Extensions;

using ApplicationException = System.ApplicationException;

namespace SuitSystem.Tests.Core.Fakes
{
	public static class ICriterionExtensions
	{
		private static Func<IEnumerable<T>, IEnumerable<T>> ConvertOrExpression<T>(OrExpression orExpression)
		{
			var lhsField = typeof(LogicalExpression).GetField("_lhs", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
// ReSharper disable once PossibleNullReferenceException
			var lhs = (ICriterion)lhsField.GetValue(orExpression);
			var lhsFunc = lhs.ConvertToFunc<T>();
			var rhsField = typeof(LogicalExpression).GetField("_rhs", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
// ReSharper disable once PossibleNullReferenceException
			var rhs = (ICriterion)rhsField.GetValue(orExpression);
			var rhsFunc = rhs.ConvertToFunc<T>();

            return NewFunction;

            IEnumerable<T> NewFunction(IEnumerable<T> list) => (from item in list
                let arg = new[] { item }
                where lhsFunc(arg).Any() || rhsFunc(arg).Any()
                select item).ToList();
        }

		private static Func<IEnumerable<T>, IEnumerable<T>> ConvertSimpleExpression<T>(SimpleExpression simpleExpression)
		{
			var propertyName = simpleExpression.PropertyName;
			var value = simpleExpression.Value;
			var opField = simpleExpression.GetType().GetField("op", BindingFlags.Instance | BindingFlags.NonPublic);
// ReSharper disable once PossibleNullReferenceException
			var op = (string)opField.GetValue(simpleExpression);
			switch (op)
			{
				case " = ":
				{
					return CreateEqualExpression<T>(propertyName, value);
				}
				case " < ":
				{
					return CreateLessThanEqualExpression<T>(propertyName, value);
				}
			}

			throw new NotImplementedException();
		}

		private static Func<IEnumerable<T>, IEnumerable<T>> ConvertNotExpression<T>(NotExpression notExpression)
		{
			var innerExpression = notExpression.GetType().GetField("_criterion", BindingFlags.Instance | BindingFlags.NonPublic);
			// ReSharper disable once PossibleNullReferenceException
			var criterion = innerExpression.GetValue(notExpression);
			if (criterion is EqPropertyExpression eqPropertyExpression)
			{
				var parts = eqPropertyExpression.ToString().Split(new []{" = "}, StringSplitOptions.None);
				var propertyName = parts[0];
				var value = parts[1].EmptyToNull();
				return CreateNotEqualExpression<T>(propertyName, value);
			}

			throw new NotImplementedException();
		}

		public static Func<IEnumerable<T>, IEnumerable<T>> ConvertToFunc<T>(this ICriterion abstractCriterion)
		{
			if (abstractCriterion is SimpleExpression simpleExpression)
			{
				return ConvertSimpleExpression<T>(simpleExpression);
			}

			if (abstractCriterion is OrExpression orExpression)
			{
				return ConvertOrExpression<T>(orExpression);
			}

			if (abstractCriterion is NotExpression notExpression)
			{
				return ConvertNotExpression<T>(notExpression);
			}

			if (abstractCriterion is InExpression inExpression)
			{
				return ConvertInExpression<T>(inExpression);
			}

			throw new NotImplementedException();
		}

		private static Func<IEnumerable<T>, IEnumerable<T>> ConvertInExpression<T>(InExpression inExpression)
		{
			var inExpressionAsString = inExpression.ToString();
			var index = inExpressionAsString.IndexOf(" in", StringComparison.CurrentCultureIgnoreCase);
			if (index == -1)
			{
				throw new ApplicationException("Invalid NHibernate InExpression: " + inExpressionAsString  );
			}
			var propertyName = inExpressionAsString.Substring(0, index);
			var values = inExpression.Values;

            return NewFunction;

            IEnumerable<T> NewFunction(IEnumerable<T> list)
            {
                var filteredResults = list.Where(x =>
                {
                    var property = x.GetType().GetProperty(propertyName);
                    // ReSharper disable once PossibleNullReferenceException
                    var result = property.GetValue(x, null).IsAny(values);
                    return result;
                });

                var results = filteredResults as T[] ?? filteredResults.ToArray();
                if (results.IsEmpty())
                {
                    return new List<T>();
                }

                return results;
            }
        }

		private static Func<IEnumerable<T>, IEnumerable<T>> CreateNotEqualExpression<T>(string propertyName, object value)
		{
            return NewFunction;

            IEnumerable<T> NewFunction(IEnumerable<T> list)
            {
                var firstOrDefault = list.FirstOrDefault(x =>
                {
                    var property = x.GetType().GetProperty(propertyName);
                    // ReSharper disable once PossibleNullReferenceException
                    var result = !property.GetValue(x, null).Equals(value);
                    return result;
                });
                if (firstOrDefault == null) // *** do not replace == with is here
                {
                    return new List<T>();
                }

                return new[] { firstOrDefault };
            }
        }
		private static Func<IEnumerable<T>, IEnumerable<T>> CreateEqualExpression<T>(string propertyName, object value)
		{
            return NewFunction;

            IEnumerable<T> NewFunction(IEnumerable<T> list)
            {
                var firstOrDefault = list.FirstOrDefault(x =>
                {
                    var property = x.GetType().GetProperty(propertyName);
                    // ReSharper disable once PossibleNullReferenceException
                    var result = property.GetValue(x, null).Equals(value);
                    return result;
                });
                if (firstOrDefault == null) // *** do not replace == with is here
                {
                    return new List<T>();
                }

                return new[] { firstOrDefault };
            }
        }

		private static Func<IEnumerable<T>, IEnumerable<T>> CreateLessThanEqualExpression<T>(string propertyName, object value)
		{
            return NewFunction;

            IEnumerable<T> NewFunction(IEnumerable<T> list)
            {
                var firstOrDefault = list.FirstOrDefault(x =>
                {
                    var property = x.GetType().GetProperty(propertyName);
                    // ReSharper disable once PossibleNullReferenceException
                    var result = (int)property.GetValue(x, null) < (int)value;
                    return result;
                });
                if (firstOrDefault != null) // *** do not replace != with is check here
                {
                    return new[] { firstOrDefault };
                }

                return Array.Empty<T>();
            }
        }
	}
}