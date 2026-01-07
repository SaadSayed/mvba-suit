using System;
using System.Linq;
using System.Linq.Expressions;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	[UsedImplicitly]
	public class GetBankruptcyStatusChangeCaseEvents : IDomainQuery<BankruptcyCaseEvent>
	{
		private readonly Jurisdiction _jurisdiction;
		private readonly DateTime? _createDateFrom;
		private readonly DateTime? _createDateTo;
		private readonly DateTime? _eventDateFrom;
		private readonly DateTime? _eventDateTo;

		public GetBankruptcyStatusChangeCaseEvents(StatisticRequest statisticRequest)
		{
			_jurisdiction = statisticRequest.Jurisdiction;
			_createDateFrom = statisticRequest.CreateDateFrom;
			_createDateTo = statisticRequest.CreateDateTo;
			_eventDateFrom = statisticRequest.EventDateFrom;
			_eventDateTo = statisticRequest.EventDateTo;
		}

        public Expression<Func<BankruptcyCaseEvent, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            Expression<Func<BankruptcyCaseEvent, bool>> expression = @event => @event.Event == BankruptcyCaseEventType.StatusChanged;
            if (!(_createDateFrom is null))
            {
                var temp = _createDateFrom.Value;
                Expression<Func<BankruptcyCaseEvent, bool>> filterExpression = @event => @event.CreateDate >= temp;
                expression = expression.AndWith(filterExpression, queryProcessorType);
            }

            if (!(_createDateTo is null))
            {
                var temp = _createDateTo.Value;
                Expression<Func<BankruptcyCaseEvent, bool>> filterExpression = @event => @event.CreateDate <= temp;
                expression = expression.AndWith(filterExpression, queryProcessorType);
            }

            if (!(_eventDateFrom is null))
            {
                var temp = _eventDateFrom.Value;
                Expression<Func<BankruptcyCaseEvent, bool>> filterExpression = @event => @event.EventDate == null || // *** do not replace == with is here
                                                                                         @event.EventDate >= temp;
                expression = expression.AndWith(filterExpression, queryProcessorType);
            }

            if (!(_eventDateTo is null))
            {
                var temp = _eventDateTo.Value;
                Expression<Func<BankruptcyCaseEvent, bool>> filterExpression = @event => @event.EventDate == null || // *** do not replace == with is here 
                                                                                         @event.EventDate <= temp;
                expression = expression.AndWith(filterExpression, queryProcessorType);
            }

            expression = expression.AndWith(@event => @event.BankruptcyCase.BankruptcyTracts.SelectMany(y => y.BankruptcyPropertyAccounts).Any(y => y.Jurisdiction == _jurisdiction), queryProcessorType);

            return expression;
        }
    }
}