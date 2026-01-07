using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveBankruptcyCaseClaimantToSqlServer : RequestHandler<SaveBankruptcyCaseClaimantToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveBankruptcyCaseClaimantToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var bankruptcyCase = request.Claimant.BankruptcyCase;
            bankruptcyCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(request.Claimant); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Claimant claimant)
            {
                Claimant = claimant;
            }

            public Claimant Claimant { get; }
        }
    }
}