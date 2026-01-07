using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Domain.Query.Statistics
{
    [UsedImplicitly]
    public sealed class BuildSuitStatisticWhereClause : RequestHandler<BuildSuitStatisticWhereClause.Request, Expression<Func<Statistic, bool>>>
    {
        private readonly ISuitStatisticWhereClause[] _suitStatisticWhereClauses;

        [DebuggerStepThrough]
        public BuildSuitStatisticWhereClause(
            IEnumerable<ISuitStatisticWhereClause> suitStatisticWhereClauses)
        {
            _suitStatisticWhereClauses = suitStatisticWhereClauses.ToArray();
        }

        private Expression<Func<Statistic, bool>> BuildWhereClause(StatisticRequest statisticRequest, QueryProcessorType queryProcessorType)
        {
            var whereClause = _suitStatisticWhereClauses
                .OrderBy(x => x.QueryOrder)
                .Where(x => x.Matches(statisticRequest))
                .Aggregate<ISuitStatisticWhereClause, Expression<Func<Statistic, bool>>>(null, (current, clause) => clause.Apply(current, statisticRequest, queryProcessorType));

            return whereClause;
        }

        protected override Expression<Func<Statistic, bool>> Handle(Request request)
        {
            return BuildWhereClause(request.StatisticRequest, request.QueryProcessorType);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Expression<Func<Statistic, bool>>>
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