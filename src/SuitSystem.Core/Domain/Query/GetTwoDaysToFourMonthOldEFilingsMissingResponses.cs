using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetTwoDaysToFourMonthOldEFilingsMissingResponses : IDomainQuery<EFileTexasDocumentFiling>
	{
		private readonly DateTime _today;

		public GetTwoDaysToFourMonthOldEFilingsMissingResponses(DateTime today)
		{
			_today = today.Date;
		}

        public Expression<Func<EFileTexasDocumentFiling, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            var minAge = _today.AddDays(-2);
            if (_today.DayOfWeek == DayOfWeek.Monday || _today.DayOfWeek == DayOfWeek.Tuesday)
            {
                // we want 2 business days so ignore the weekend
                // Monday wants them older than Thursday
                // Tuesday wants them older than Friday
                minAge = minAge.AddDays(-2); 
            }
            var maxAge = _today.AddMonths(-4);

            return x => x.Status == EFileTexasFilingStatus.Submitting || 
                                            x.EFileTexasCaseFilingEnvelope.DateSent >= maxAge && x.EFileTexasCaseFilingEnvelope.DateSent <= minAge
                                                   && x.DateCompleted == null // *** do not replace == with is here
                                                   && x.EFileTexasCaseFilingEnvelope.DateCancelled == null // *** do not replace == with is here
                                                   && x.EFileTexasCaseFilingEnvelope.FilingEnvelopeId != null; // *** do not replace != with is check here
        }
    }
}