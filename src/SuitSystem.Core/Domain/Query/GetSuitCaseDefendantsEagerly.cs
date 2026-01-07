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
    public sealed class GetSuitCaseDefendantsEagerly : RequestHandler<GetSuitCaseDefendantsEagerly.Request, IEnumerable<Defendant>>
    {
        private const int MaxSqlParameters = 2000;
        private const int FuturesInQuery = 3;
        private readonly IUnitOfWork _unitOfWork;

        [DebuggerStepThrough]
        public GetSuitCaseDefendantsEagerly(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private IEnumerable<Defendant> GetDefendantsEagerly(ICollection caseIds)
        {
            // https://github.com/bahusoid/nhibernate-core/blob/c62ba07cc140f60d5a232572e89f16ab2b1f0bcc/src/NHibernate.Test/Criteria/SelectModeTest/SelectModeTest.cs#L247-L270

            var session = _unitOfWork.CurrentSession;

            Defendant root = null;

            var defendantFuture = session.QueryOver(() => root)
                .WhereRestrictionOn(d => d.Case.Id).IsIn(caseIds)
                .Future<Defendant>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(d => d.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root)
                .Fetch(SelectMode.Fetch, () => root.CitationHistory)
                .Future<Defendant>();

            var results = defendantFuture.ToList().Memoize();

            return results;
        }

        protected override IEnumerable<Defendant> Handle(Request request)
        {
            // We can not send more than MaxSqlParameters to Sql Server.
            // All Futures created in GetTractsEagerly pass the same case ids into a query
            // So, the most parameters we can have is limited by the number of futures created.

            var caseSetSize = MaxSqlParameters / FuturesInQuery;
            var cases = new List<Defendant>();
            foreach (var caseIdSet in request.CaseIds.InSetsOf(caseSetSize)
                         .Select(x => x.ToList()))
            {
                cases.AddRange(GetDefendantsEagerly(caseIdSet));
            }

            return cases;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Defendant>>
        {
            public Request(IReadOnlyCollection<int> caseIds)
            {
                CaseIds = caseIds;
            }

            public IReadOnlyCollection<int> CaseIds { get; }
        }
    }
}