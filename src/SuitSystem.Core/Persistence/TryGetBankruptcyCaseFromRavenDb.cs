using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyCaseFromRavenDb : RequestHandler<TryGetBankruptcyCaseFromRavenDb.Request, RavenBankruptcyCase>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcyCaseFromRavenDb(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private RavenBankruptcyCase Get(int bankruptcyCaseId)
        {
            var @case = _ravenDbRepository.Get<RavenBankruptcyCase>(bankruptcyCaseId);
            return @case;
        }

        protected override RavenBankruptcyCase Handle(Request request)
        {
            return Get(request.BankruptcyCaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyCase>
        {
            public Request(int bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }

            public int BankruptcyCaseId { get; }
        }
    }
}