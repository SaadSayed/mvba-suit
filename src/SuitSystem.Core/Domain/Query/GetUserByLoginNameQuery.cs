using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using NHibernate.Criterion;

namespace SuitSystem.Core.Domain.Query
{
	public class GetMultipleUsersByLoginNameQuery : IDomainCriterion<User>
	{
		private readonly string[] _loginNames;

		public GetMultipleUsersByLoginNameQuery(params string [] loginNames)
		{
			_loginNames = loginNames;
		}

		public AbstractCriterion Expression
		{
			get
			{
				var restrictions = new Queue<AbstractCriterion>();
				if (_loginNames.Any())
				{
					foreach (var loginNamesSet in _loginNames.InSetsOf(500))
					{
						var inExpression = Restrictions.In(nameof(User.LoginName), loginNamesSet);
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
					var eq = Restrictions.NotEqProperty(nameof(User.LoginName), (string)null);
					restrictions.Enqueue(eq);
				}
				var expression = restrictions.Dequeue();
				return expression;
			}
		}
		public Expression<Func<User, bool>> UnitTestExpression => x => _loginNames.Contains(x.LoginName);
	}
}