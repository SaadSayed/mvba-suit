using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using MvbaCore;

using NHibernate.Criterion;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain.Query
{
	public class GetMultipleDomainEntitiesById<T> : IDomainCriterion<T>
		where T : DomainEntity<T>
	{
		private readonly IList<int> _entityIds;

		public GetMultipleDomainEntitiesById(IList<int> entityIds)
		{
			_entityIds = entityIds ?? new List<int>();
		}

		public AbstractCriterion Expression
		{
			get
			{
				var restrictions = new Queue<AbstractCriterion>();
				if (_entityIds.Any())
				{
					foreach (var entityIdSet in _entityIds.InSetsOf(500))
					{
						var inExpression = Restrictions.In(Reflection.GetPropertyName((T c) => c.Id), entityIdSet);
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
					var eq = Restrictions.Lt(Reflection.GetPropertyName((T c) => c.Id), 0);
					restrictions.Enqueue(eq);
				}
				var expression = restrictions.Dequeue();
				return expression;

			}
		}
		public Expression<Func<T, bool>> UnitTestExpression => x => _entityIds.Contains(x.Id);
	}
}