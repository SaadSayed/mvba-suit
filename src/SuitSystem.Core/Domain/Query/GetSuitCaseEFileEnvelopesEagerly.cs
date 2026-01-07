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
    public sealed class GetSuitCaseEFileEnvelopesEagerly : RequestHandler<GetSuitCaseEFileEnvelopesEagerly.Request, IEnumerable<EFileTexasCaseFilingEnvelope>>
    {
        private const int MaxSqlParameters = 2000;
        private const int FuturesInQuery = 3;
        private readonly IUnitOfWork _unitOfWork;

        [DebuggerStepThrough]
        public GetSuitCaseEFileEnvelopesEagerly(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private IEnumerable<EFileTexasCaseFilingEnvelope> GetEFileEnvelopesEagerly(ICollection caseIds)
        {
            // https://github.com/bahusoid/nhibernate-core/blob/c62ba07cc140f60d5a232572e89f16ab2b1f0bcc/src/NHibernate.Test/Criteria/SelectModeTest/SelectModeTest.cs#L247-L270

            var session = _unitOfWork.CurrentSession;

            EFileTexasCaseFilingEnvelope root = null;

            var eFileEnvelopeFuture = session.QueryOver<EFileTexasCaseFilingEnvelope>()
                .WhereRestrictionOn(e => e.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.Fetch, e => e.Submitter)
                .Future<EFileTexasCaseFilingEnvelope>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(e => e.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root)
                .Fetch(SelectMode.Fetch, e => e.EFileTexasDocumentFilings)
                .Future<EFileTexasCaseFilingEnvelope>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(tract => tract.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root, () => root.EFileTexasDocumentFilings)
                .Fetch(SelectMode.Fetch, () => root.EFileTexasDocumentFilings[0].EFileTexasDocuments)
                .Future<EFileTexasCaseFilingEnvelope>();

            var results = eFileEnvelopeFuture.ToList().Memoize();

            return results;
        }

        protected override IEnumerable<EFileTexasCaseFilingEnvelope> Handle(Request request)
        {
            // We can not send more than MaxSqlParameters to Sql Server.
            // All Futures created in GetTractsEagerly pass the same case ids into a query
            // So, the most parameters we can have is limited by the number of futures created.

            var eFileEnvelopeSetSize = MaxSqlParameters / FuturesInQuery;
            var eFileEnvelopes = new List<EFileTexasCaseFilingEnvelope>();
            foreach (var caseIdSet in request.CaseIds.InSetsOf(eFileEnvelopeSetSize)
                         .Select(x => x.ToList()))
            {
                eFileEnvelopes.AddRange(GetEFileEnvelopesEagerly(caseIdSet));
            }

            return eFileEnvelopes;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<EFileTexasCaseFilingEnvelope>>
        {
            public Request(IReadOnlyCollection<int> caseIds)
            {
                CaseIds = caseIds;
            }

            public IReadOnlyCollection<int> CaseIds { get; }
        }
    }
}