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
    public sealed class GetSuitCaseAnswersEagerly : RequestHandler<GetSuitCaseAnswersEagerly.Request, IEnumerable<Answer>>
    {
        private const int MaxSqlParameters = 2000;
        private const int FuturesInQuery = 2;
        private readonly IUnitOfWork _unitOfWork;

        [DebuggerStepThrough]
        public GetSuitCaseAnswersEagerly(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private IEnumerable<Answer> GetAnswersEagerly(ICollection caseIds)
        {
            // https://github.com/bahusoid/nhibernate-core/blob/c62ba07cc140f60d5a232572e89f16ab2b1f0bcc/src/NHibernate.Test/Criteria/SelectModeTest/SelectModeTest.cs#L247-L270

            var session = _unitOfWork.CurrentSession;

            Answer root = null;

            var answerFuture = session.QueryOver(() => root)
                .WhereRestrictionOn(e => e.Case.Id).IsIn(caseIds)
                .Future<Answer>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(e => e.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root)
                .Fetch(SelectMode.Fetch, a => a.Defendants)
                .Future<EFileTexasCaseFilingEnvelope>();

            var results = answerFuture.ToList().Memoize();

            return results;
        }

        protected override IEnumerable<Answer> Handle(Request request)
        {
            // We can not send more than MaxSqlParameters to Sql Server.
            // All Futures created in GetTractsEagerly pass the same case ids into a query
            // So, the most parameters we can have is limited by the number of futures created.

            var AnswerSetSize = MaxSqlParameters / FuturesInQuery;
            var eFileEnvelopes = new List<Answer>();
            foreach (var caseIdSet in request.CaseIds.InSetsOf(AnswerSetSize)
                         .Select(x => x.ToList()))
            {
                eFileEnvelopes.AddRange(GetAnswersEagerly(caseIdSet));
            }

            return eFileEnvelopes;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Answer>>
        {
            public Request(IReadOnlyCollection<int> caseIds)
            {
                CaseIds = caseIds;
            }

            public IReadOnlyCollection<int> CaseIds { get; }
        }
    }
}