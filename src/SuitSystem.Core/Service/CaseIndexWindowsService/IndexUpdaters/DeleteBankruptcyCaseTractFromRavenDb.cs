using System.Diagnostics.CodeAnalysis;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyCaseTractFromRavenDb : RequestHandler<DeleteBankruptcyCaseTractFromRavenDb.Request>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyCaseTractFromRavenDb(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        private void Delete(int tractId, int bankruptcyCaseId)
        {
            if (tractId == 0 || bankruptcyCaseId == 0)
            {
                return;
            }

            _ravenDbSaveService.Delete<RavenBankruptcyCaseTract>(RavenBankruptcyCaseTract.GetRavenId(tractId));
        }

        protected override void Handle(Request request)
        {
            Delete(request.BankruptcyTractId, request.BankruptcyCaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
        public sealed class Request : IRequest
        {
            public Request(BankruptcyTract tract, BankruptcyCase bankruptcyCaseId)
                : this(tract.Id, bankruptcyCaseId.Id)
            {
                // because tract.Case could already be null
            }

            public Request(int bankruptcyTractId, int bankruptcyCaseId)
            {
                BankruptcyTractId = bankruptcyTractId;
                BankruptcyCaseId = bankruptcyCaseId;
            }

            public int BankruptcyCaseId { get; }

            public int BankruptcyTractId { get; }
        }
    }
}