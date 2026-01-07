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
    public sealed class GetSuitCasePartiesEagerly : RequestHandler<GetSuitCasePartiesEagerly.Request, IEnumerable<Party>>
    {
        private const int MaxSqlParameters = 2000;
        private const int FuturesInQuery = 2;
        private readonly IUnitOfWork _unitOfWork;

        [DebuggerStepThrough]
        public GetSuitCasePartiesEagerly(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private IEnumerable<Party> GetDefendantsEagerly(ICollection caseIds)
        {
            // https://github.com/bahusoid/nhibernate-core/blob/c62ba07cc140f60d5a232572e89f16ab2b1f0bcc/src/NHibernate.Test/Criteria/SelectModeTest/SelectModeTest.cs#L247-L270

            var session = _unitOfWork.CurrentSession;

            Party root = null;

            var partyFuture = session.QueryOver(() => root)
                .WhereRestrictionOn(p => p.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.Fetch, p => p.ClientSubjurisdiction)
                .Fetch(SelectMode.Fetch, p => p.ClientSubjurisdiction.Jurisdiction)
                .Future<Party>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(p => p.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root)
                .Fetch(SelectMode.Fetch, p => p.Tracts)
                .Future<Party>();

            var results = partyFuture.ToList().Memoize();

            return results;
        }

        protected override IEnumerable<Party> Handle(Request request)
        {
            // We can not send more than MaxSqlParameters to Sql Server.
            // All Futures created in GetTractsEagerly pass the same case ids into a query
            // So, the most parameters we can have is limited by the number of futures created.

            var partySetSize = MaxSqlParameters / FuturesInQuery;
            var parties = new List<Party>();
            foreach (var caseIdSet in request.CaseIds.InSetsOf(partySetSize)
                         .Select(x => x.ToList()))
            {
                parties.AddRange(GetDefendantsEagerly(caseIdSet));
            }

            return parties;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Party>>
        {
            public Request(IReadOnlyCollection<int> caseIds)
            {
                CaseIds = caseIds;
            }

            public IReadOnlyCollection<int> CaseIds { get; }
        }
    }
}