using System;
using System.Collections.Generic;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
    public class GetSuitTractPropertyAccountsWithMatchingAccountNumbersQuery : IDomainQuery<TractPropertyAccount>
    {
        public GetSuitTractPropertyAccountsWithMatchingAccountNumbersQuery(IList<string> accountNumbers)
        {
            AccountNumbers = accountNumbers;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public IList<string> AccountNumbers { get; }

        public Expression<Func<TractPropertyAccount, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => AccountNumbers.Contains(x.AccountNumber);
        }
    }
}