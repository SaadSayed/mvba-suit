using System.Diagnostics.CodeAnalysis;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
    [UsedImplicitly]
    public sealed class DeleteSuitCaseDefendantFromRavenDb : RequestHandler<DeleteSuitCaseDefendantFromRavenDb.Request>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSuitCaseDefendantFromRavenDb(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        private void Delete(int defendantId, int caseId)
        {
            if (defendantId == 0 || caseId == 0)
            {
                return;
            }

            _ravenDbSaveService.Delete<RavenSuitCaseDefendant>(RavenSuitCaseDefendant.GetRavenId(defendantId));
        }

        protected override void Handle(Request request)
        {
            Delete(request.DefendantId, request.CaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
        public sealed class Request : IRequest
        {
            public Request(Defendant defendant, Case @case)
                : this(defendant.Id, @case.Id)
            {
                // because defendant.Case could already be null
            }

            public Request(int defendantId, int caseId)
            {
                DefendantId = defendantId;
                CaseId = caseId;
            }

            public int CaseId { get; }

            public int DefendantId { get; }
        }
    }
}