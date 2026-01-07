using System;
using System.Linq.Expressions;

using NHibernate.Criterion;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain.Query
{
	public interface IDomainCriterion<T>
		where T : BasicDomainEntity
	{
		AbstractCriterion Expression { get; }
		Expression<Func<T, bool>> UnitTestExpression { get; }
	}
}