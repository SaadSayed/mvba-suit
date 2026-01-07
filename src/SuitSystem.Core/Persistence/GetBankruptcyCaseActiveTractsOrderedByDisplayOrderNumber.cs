using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCaseActiveTractsOrderedByDisplayOrderNumber : RequestHandler<GetBankruptcyCaseActiveTractsOrderedByDisplayOrderNumber.Request, IList<RavenBankruptcyCaseTract>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCaseActiveTractsOrderedByDisplayOrderNumber(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IList<RavenBankruptcyCaseTract> Get(int caseId)
        {
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenBankruptcyCaseTract, BankruptcyCaseTractSearchIndex>(session)
                    .Where(x => x.BankruptcyCaseId == caseId);
                var result = session.GetAllFrom(query)
                    .Where(x => !x.Inactive)
                    .OrderBy(x => x.DisplayOrderNumber)
                    .ToList();
                return result;
            }
        }

        protected override IList<RavenBankruptcyCaseTract> Handle(Request request)
        {
            return Get(request.CaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
        public sealed class Request : IRequest<IList<RavenBankruptcyCaseTract>>
        {
            public Request(RavenBankruptcyCase @case)
                : this(@case.BankruptcyCaseId)
            {
            }

            public Request(BankruptcyCase @case)
                : this(@case.Id)
            {
            }

            public Request(int caseId)
            {
                CaseId = caseId;
            }

            public int CaseId { get; }
        }
    }
}