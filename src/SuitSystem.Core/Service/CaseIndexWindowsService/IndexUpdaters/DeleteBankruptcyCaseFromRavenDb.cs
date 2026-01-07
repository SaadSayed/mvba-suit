using System.Diagnostics.CodeAnalysis;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyCaseFromRavenDb : RequestHandler<DeleteBankruptcyCaseFromRavenDb.Request>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyCaseFromRavenDb(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        private void Delete(int bankruptcyCaseId)
        {
            if (bankruptcyCaseId == 0)
            {
                return;
            }

            _ravenDbSaveService.Delete<RavenBankruptcyCase>(bankruptcyCaseId.ToString());
        }

        protected override void Handle(Request request)
        {
            Delete(request.BankruptcyCaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
        public sealed class Request : IRequest
        {
            public Request(BankruptcyCase bankruptcyCaseId)
                : this(bankruptcyCaseId.Id)
            {
            }

            public Request(int bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }

            public int BankruptcyCaseId { get; }
        }
    }
}