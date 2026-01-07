using System;
using System.Linq.Expressions;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetPartyAttorneyByNameAndBarNumber : IDomainQuery<Party>
	{
		private readonly string _barNumber;
		private readonly string _name;

		public GetPartyAttorneyByNameAndBarNumber([CanBeNull] string name, [CanBeNull] string barNumber)
		{
			_name = name;
			_barNumber = barNumber;
		}

        public Expression<Func<Party, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            Expression<Func<Party, bool>> expression = x => x.ExternalAttorney.Name != null; // *** do not replace != with is check here
            if (!string.IsNullOrEmpty(_name))
            {
                var parts = _name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in parts)
                {
                    var namePart = part;
                    Expression<Func<Party, bool>> nameExpression = x => x.ExternalAttorney.Name.Contains(namePart);
                    expression = expression.AndWith(nameExpression, queryProcessorType);
                }
            }

            if (!string.IsNullOrEmpty(_barNumber))
            {
                Expression<Func<Party, bool>> barNumberExpression = x => null != x.ExternalAttorney.BarNumber && x.ExternalAttorney.BarNumber.Contains(_barNumber);
                expression = expression.AndWith(barNumberExpression, queryProcessorType);
            }

            return expression;
        }

    }
}