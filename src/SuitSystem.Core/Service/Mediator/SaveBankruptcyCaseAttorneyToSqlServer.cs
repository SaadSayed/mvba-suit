using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveBankruptcyCaseAttorneyToSqlServer : RequestHandler<SaveBankruptcyCaseAttorneyToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveBankruptcyCaseAttorneyToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var bankruptcyCase = request.BankruptcyAttorney.BankruptcyCase;
            bankruptcyCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(request.BankruptcyAttorney); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(BankruptcyAttorney bankruptcyAttorney)
            {
                BankruptcyAttorney = bankruptcyAttorney;
            }

            public BankruptcyAttorney BankruptcyAttorney { get; }
        }
    }
}