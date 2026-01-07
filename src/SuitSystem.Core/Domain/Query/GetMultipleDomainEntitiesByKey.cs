using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using MvbaCore;

using NHibernate.Criterion;

namespace SuitSystem.Core.Domain.Query
{
	public class GetMultipleDomainEntitiesByKey<T> : IDomainCriterion<T>
		where T : KeyEntity<T>
	{
		private readonly IList<string> _entityKeys;

		public GetMultipleDomainEntitiesByKey(IList<string> keys)
		{
			_entityKeys = keys ?? new List<string>();
		}

		public AbstractCriterion Expression
		{
			get
			{
				var restrictions = new Queue<AbstractCriterion>();
				if (_entityKeys.Any())
				{
					foreach (var enterpriseIdSet in _entityKeys.InSetsOf(500))
					{
						var inExpression = Restrictions.In(Reflection.GetPropertyName((T c) => c.Key), enterpriseIdSet);
						restrictions.Enqueue(inExpression);
					}

					while (restrictions.Count > 1)
					{
						var expr1 = restrictions.Dequeue();
						var expr2 = restrictions.Dequeue();
						var or = Restrictions.Or(expr1, expr2);
						restrictions.Enqueue(or);
					}
				}
				else
				{
					var eq = Restrictions.Lt(Reflection.GetPropertyName((T c) => c.Key), 0);
					restrictions.Enqueue(eq);
				}
				var expression = restrictions.Dequeue();
				return expression;
			}
		}

		public Expression<Func<T, bool>> UnitTestExpression
		{
			get
			{
				return x => _entityKeys.Contains(x.Key);
			}
		}
	}
}