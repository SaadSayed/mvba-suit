using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Domain.Query.Statistics
{
    [UsedImplicitly]
    public sealed class BuildBankruptcyStatisticWhereClause : RequestHandler<BuildBankruptcyStatisticWhereClause.Request, Expression<Func<BankruptcyStatistic, bool>>>
    {
        private readonly IBankruptcyStatisticWhereClause[] _bankruptcyStatisticWhereClauses;

        [System.Diagnostics.DebuggerStepThrough]
        public BuildBankruptcyStatisticWhereClause(
            IEnumerable<IBankruptcyStatisticWhereClause> bankruptcyStatisticWhereClauses)
        {
            _bankruptcyStatisticWhereClauses = bankruptcyStatisticWhereClauses.ToArray();
        }

        private Expression<Func<BankruptcyStatistic, bool>> BuildWhereClause(StatisticRequest statisticRequest, QueryProcessorType queryProcessorType)
        {
            var whereClause = _bankruptcyStatisticWhereClauses
                .OrderBy(x => x.QueryOrder)
                .Where(x => x.Matches(statisticRequest))
                .Aggregate<IBankruptcyStatisticWhereClause, Expression<Func<BankruptcyStatistic, bool>>>(null, (current, clause) => clause.Apply(current, statisticRequest, queryProcessorType));

            return whereClause;
        }

        protected override Expression<Func<BankruptcyStatistic, bool>> Handle(Request request)
        {
            return BuildWhereClause(request.StatisticRequest, request.QueryProcessorType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Expression<Func<BankruptcyStatistic, bool>>>
        {
            public Request(StatisticRequest statisticRequest, QueryProcessorType queryProcessorType)
            {
                StatisticRequest = statisticRequest;
                QueryProcessorType = queryProcessorType;
            }

            public StatisticRequest StatisticRequest { get; }
            public QueryProcessorType QueryProcessorType { get; }
        }
    }
}