using System;
using System.Linq.Expressions;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetAnswerByAttorneyNameAndBarNumber : IDomainQuery<Answer>
	{
		private readonly string _barNumber;
		private readonly string _name;

		public GetAnswerByAttorneyNameAndBarNumber([CanBeNull] string name, [CanBeNull] string barNumber)
		{
			_name = name;
			_barNumber = barNumber;
		}

        public Expression<Func<Answer, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            Expression<Func<Answer, bool>> expression = x => x.Attorney.Name != null; // *** do not replace != with is check here
            if (!string.IsNullOrEmpty(_name))
            {
                var parts = _name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in parts)
                {
                    var namePart = part;
                    Expression<Func<Answer, bool>> nameExpression = x => x.Attorney.Name.Contains(namePart);
                    expression = expression.AndWith(nameExpression, queryProcessorType);

                }
            }

            if (!string.IsNullOrEmpty(_barNumber))
            {
                Expression<Func<Answer, bool>> barNumberExpression = x => null != x.Attorney.BarNumber && x.Attorney.BarNumber.Contains(_barNumber);
                expression = expression.AndWith(barNumberExpression, queryProcessorType);
            }

            return expression;
        }
    }
}