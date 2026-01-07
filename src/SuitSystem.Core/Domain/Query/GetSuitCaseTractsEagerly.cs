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
    public sealed class GetSuitCaseTractsEagerly : RequestHandler<GetSuitCaseTractsEagerly.Request, IEnumerable<Tract>>
    {
        private const int MaxSqlParameters = 2000;
        private const int FuturesInQuery = 8;
        private readonly IUnitOfWork _unitOfWork;

        [DebuggerStepThrough]
        public GetSuitCaseTractsEagerly(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [Pure]
        private IEnumerable<Tract> GetTractsEagerly(ICollection caseIds)
        {
            // https://github.com/bahusoid/nhibernate-core/blob/c62ba07cc140f60d5a232572e89f16ab2b1f0bcc/src/NHibernate.Test/Criteria/SelectModeTest/SelectModeTest.cs#L247-L270

            var session = _unitOfWork.CurrentSession;

            if (caseIds.Count > MaxSqlParameters / FuturesInQuery)
            {
                throw new QueryParameterException($"When sending a batch of queries to SQL Server, you can not send more than {MaxSqlParameters} parameters. This method has {FuturesInQuery} queries. If you send {caseIds.Count} caseIds, there will be {caseIds.Count * FuturesInQuery} parameters");
            }

            Tract root = null;

            var tractFuture = session.QueryOver(() => root)
                .WhereRestrictionOn(c => c.Case.Id).IsIn(caseIds)
                .Future<Tract>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(tract => tract.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root)
                .Fetch(SelectMode.Fetch, () => root, () => root.Defendants)
                .Future<Tract>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(tract => tract.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root)
                .Fetch(SelectMode.Fetch, () => root, () => root.NonMvbaClients)
                .Future<Tract>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(tract => tract.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root)
                .Fetch(SelectMode.Fetch, () => root, () => root.TractCoPlaintiffs)
                .Future<Tract>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(tract => tract.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root.TractCoPlaintiffs)
                .Fetch(SelectMode.Fetch, () => root.TractCoPlaintiffs[0].TractCoPlaintiffAmounts)
                .Fetch(SelectMode.Fetch, () => root.TractCoPlaintiffs[0].TractCoPlaintiffAmounts[0].CommonCoPlaintiffAmountType)
                .Future<Tract>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(tract => tract.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root)
                .Fetch(SelectMode.Fetch, () => root, () => root.TractPropertyAccounts)
                .Future<Tract>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(tract => tract.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root, () => root.TractPropertyAccounts)
                .Fetch(SelectMode.Fetch, () => root.TractPropertyAccounts[0].TractTaxRecords)
                .Fetch(SelectMode.Fetch, () => root.TractPropertyAccounts[0].TractTaxRecords[0].Subjurisdiction)
                .Fetch(SelectMode.Fetch, () => root.TractPropertyAccounts[0].TractTaxRecords[0].Subjurisdiction.Jurisdiction)
                .Future<Tract>();

            session.QueryOver(() => root)
                .WhereRestrictionOn(tract => tract.Case.Id).IsIn(caseIds)
                .Fetch(SelectMode.ChildFetch, () => root, () => root.TractPropertyAccounts)
                .Fetch(SelectMode.Fetch, () => root.TractPropertyAccounts[0].JudgmentTaxRecords)
                .Fetch(SelectMode.Fetch, () => root.TractPropertyAccounts[0].JudgmentTaxRecords[0].Subjurisdiction)
                .Fetch(SelectMode.Fetch, () => root.TractPropertyAccounts[0].JudgmentTaxRecords[0].Subjurisdiction.Jurisdiction)
                .Future<Tract>();

            var results = tractFuture.ToList().Memoize();

            return results;
        }

        [Pure]
        protected override IEnumerable<Tract> Handle(Request request)
        {
            // We can not send more than MaxSqlParameters to Sql Server.
            // All Futures created in GetTractsEagerly pass the same case ids into a query
            // So, the most parameters we can have is limited by the number of futures created.

            var caseSetSize = MaxSqlParameters / FuturesInQuery;
            var tracts = new List<Tract>();
            foreach (var caseIdSet in request.CaseIds.InSetsOf(caseSetSize)
                         .Select(x => x.ToList()))
            {
                tracts.AddRange(GetTractsEagerly(caseIdSet));
            }

            return tracts;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Tract>>
        {
            public Request(IReadOnlyCollection<int> caseIds)
            {
                CaseIds = caseIds;
            }

            public IReadOnlyCollection<int> CaseIds { get; }
        }
    }
}