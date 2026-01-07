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
    public sealed class GetSuitCaseTractsOrderedByDisplayOrderNumber : RequestHandler<GetSuitCaseTractsOrderedByDisplayOrderNumber.Request, IList<RavenSuitCaseTract>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseTractsOrderedByDisplayOrderNumber(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IList<RavenSuitCaseTract> Get(int caseId)
        {
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenSuitCaseTract, SuitCaseTractSearchIndex>(session)
                    .Where(x => x.SuitCaseId == caseId);
                var result = session.GetAllFrom(query)
                    .OrderBy(x => x.DisplayOrderNumber)
                    .ToList();
                return result;
            }
        }

        protected override IList<RavenSuitCaseTract> Handle(Request request)
        {
            return Get(request.CaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
        public sealed class Request : IRequest<IList<RavenSuitCaseTract>>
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