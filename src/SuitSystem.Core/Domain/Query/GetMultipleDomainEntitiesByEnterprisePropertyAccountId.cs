using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using MvbaCore;

using NHibernate.Criterion;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain.Query
{
	public class GetMultipleDomainEntitiesByEnterprisePropertyAccountId<T> : IDomainCriterion<T>
		where T : DomainEntity<T>, IHaveEnterprisePropertyAccountId
	{
		private readonly IList<string> _enterprisePropertyAccountIds;

		public GetMultipleDomainEntitiesByEnterprisePropertyAccountId(IList<string> enterprisePropertyAccountIds)
		{
			_enterprisePropertyAccountIds = enterprisePropertyAccountIds ?? new List<string>();
		}

		public GetMultipleDomainEntitiesByEnterprisePropertyAccountId(string enterprisePropertyAccountId)
		{
			_enterprisePropertyAccountIds = new List<string>{enterprisePropertyAccountId};
		}

		public AbstractCriterion Expression
		{
			get
			{
				var restrictions = new Queue<AbstractCriterion>();
				if (_enterprisePropertyAccountIds.Any())
				{

					foreach (var enterprisePropertyAccountIdSet in _enterprisePropertyAccountIds.InSetsOf(500))
					{
						var inExpression = Restrictions.In(Reflection.GetPropertyName((T c) => c.EnterprisePropertyAccountId), enterprisePropertyAccountIdSet);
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
					var eq = Restrictions.Lt(Reflection.GetPropertyName((T c) => c.EnterprisePropertyAccountId), 0);
					restrictions.Enqueue(eq);
				}
				var expression = restrictions.Dequeue();
				return expression;
			}
		}
		public Expression<Func<T, bool>> UnitTestExpression => x => _enterprisePropertyAccountIds.Contains(x.EnterprisePropertyAccountId);
	}
}