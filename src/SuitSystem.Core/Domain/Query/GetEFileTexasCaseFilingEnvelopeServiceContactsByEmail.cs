using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
    public class GetEFileTexasCaseFilingEnvelopeServiceContactsByEmail : IDomainQuery<EFileTexasCaseFilingEnvelopeServiceContact>
    {
        public GetEFileTexasCaseFilingEnvelopeServiceContactsByEmail(string email)
        {
            Email = email;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public string Email { get; }

        public Expression<Func<EFileTexasCaseFilingEnvelopeServiceContact, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Email == Email;
        }
    }
}