using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
    public class GetEFileTexasCaseFilingEnvelopeByFilingEnvelopeId : IDomainQuery<EFileTexasCaseFilingEnvelope>
    {
        private readonly string _filingEnvelopeId;

        public GetEFileTexasCaseFilingEnvelopeByFilingEnvelopeId(string filingEnvelopeId)
        {
            _filingEnvelopeId = filingEnvelopeId;
        }

        public Expression<Func<EFileTexasCaseFilingEnvelope, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.FilingEnvelopeId == _filingEnvelopeId;
        }
    }
}