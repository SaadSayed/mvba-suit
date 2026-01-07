using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using NHibernate;

using SuitSystem.Core.Persistence.NHibernate;

namespace SuitSystem.Core.Domain.Query
{
    [UsedImplicitly]
    public sealed class GetSuitCasesEagerly : RequestHandler<GetSuitCasesEagerly.Request, IEnumerable<Case>>
    {
        private const int MaxSqlParameters = 2000;
        private const int FuturesInQuery = 5;
        private readonly IUnitOfWork _unitOfWork;

        [DebuggerStepThrough]
        public GetSuitCasesEagerly(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private IEnumerable<Case> GetCasesEagerly(ICollection caseIds)
        {
            // https://github.com/bahusoid/nhibernate-core/blob/c62ba07cc140f60d5a232572e89f16ab2b1f0bcc/src/NHibernate.Test/Criteria/SelectModeTest/SelectModeTest.cs#L247-L270

            var session = _unitOfWork.CurrentSession;

            if (caseIds.Count > MaxSqlParameters / FuturesInQuery)
            {
                throw new QueryParameterException($"When sending a batch of queries to SQL Server, you can not send more than {MaxSqlParameters} parameters. This method has {FuturesInQuery} queries. If you send {caseIds.Count} caseIds, there will be {caseIds.Count * FuturesInQuery} parameters");
            }

            Case root = null;

            var caseFuture = session.QueryOver<Case>()
                .WhereRestrictionOn(c => c.Id).IsIn(caseIds)
                .Fetch(SelectMode.Fetch, c => c.FilingCounty)
                .Fetch(SelectMode.Fetch, c => c.FilingCourt)
                .Future<Case>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(c => c.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root)
                .Fetch(SelectMode.Fetch, () => root.Bankruptcies)
                .Future<Case>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(c => c.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root)
                .Fetch(SelectMode.Fetch, () => root.CaseHistory)
                .Future<Case>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(c => c.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root)
                .Fetch(SelectMode.Fetch, () => root.CaseFees)
                .Future<Case>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(c => c.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root)
                .Fetch(SelectMode.Fetch, () => root.SaleCases)
                .Future<Case>();

            var results = caseFuture.ToList().Memoize();

            return results;
        }

        protected override IEnumerable<Case> Handle(Request request)
        {
            // We can not send more than MaxSqlParameters to Sql Server.
            // All Futures created in GetTractsEagerly pass the same case ids into a query
            // So, the most parameters we can have is limited by the number of futures created.

            var caseSetSize = MaxSqlParameters / FuturesInQuery;
            var cases = new List<Case>();
            foreach (var caseIdSet in request.CaseIds.InSetsOf(caseSetSize)
                         .Select(x => x.ToList()))
            {
                cases.AddRange(GetCasesEagerly(caseIdSet));
            }

            return cases;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Case>>
        {
            public Request(IReadOnlyCollection<int> caseIds)
            {
                CaseIds = caseIds;
            }

            public IReadOnlyCollection<int> CaseIds { get; }
        }
    }
}