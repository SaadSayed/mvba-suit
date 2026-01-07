using System;
using System.Linq.Expressions;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetBankruptcyAttorneyByName : IDomainQuery<BankruptcyAttorney>
	{
		private readonly string _name;

		public GetBankruptcyAttorneyByName([CanBeNull] string name)
		{
			_name = name;
		}

        public Expression<Func<BankruptcyAttorney, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            Expression<Func<BankruptcyAttorney, bool>> expression = x => x.Name != null; // *** do not replace != with is check here
            var anyConditions = false;
            if (!string.IsNullOrEmpty(_name))
            {
                var parts = _name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in parts)
                {
                    var namePart = part;
                    Expression<Func<BankruptcyAttorney, bool>> nameExpression = x => x.Name.Contains(namePart);
                    expression = anyConditions ? expression.AndWith(nameExpression, queryProcessorType) : nameExpression;
                    anyConditions = true;
                }
            }

            return expression;
        }
    }
}