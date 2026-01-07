using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveBankruptcyCaseClaimToSqlServer : RequestHandler<SaveBankruptcyCaseClaimToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveBankruptcyCaseClaimToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var bankruptcyCase = request.BankruptcyClaim.Claimant.BankruptcyCase;
            bankruptcyCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(request.BankruptcyClaim); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(BankruptcyClaim bankruptcyClaim)
            {
                BankruptcyClaim = bankruptcyClaim;
            }

            public BankruptcyClaim BankruptcyClaim { get; }
        }
    }
}