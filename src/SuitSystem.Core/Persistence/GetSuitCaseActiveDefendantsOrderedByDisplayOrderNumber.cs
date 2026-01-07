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
    public sealed class GetSuitCaseActiveDefendantsOrderedByDisplayOrderNumber : RequestHandler<GetSuitCaseActiveDefendantsOrderedByDisplayOrderNumber.Request, IList<RavenSuitCaseDefendant>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseActiveDefendantsOrderedByDisplayOrderNumber(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IList<RavenSuitCaseDefendant> Get(int caseId)
        {
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenSuitCaseDefendant, SuitCaseDefendantSearchIndex>(session)
                    .Where(x => x.SuitCaseId == caseId);
                var result = session.GetAllFrom(query)
                    .Where(x => !x.Inactive)
                    .OrderBy(x => x.DisplayOrderNumber)
                    .ToList();
                return result;
            }
        }

        protected override IList<RavenSuitCaseDefendant> Handle(Request request)
        {
            return Get(request.CaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
        public sealed class Request : IRequest<IList<RavenSuitCaseDefendant>>
        {
            public Request(RavenSuitCase @case)
                : this(@case.CaseId)
            {
            }

            public Request(Case @case)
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