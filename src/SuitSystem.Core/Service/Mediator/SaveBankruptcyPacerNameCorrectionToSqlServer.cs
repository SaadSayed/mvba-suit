using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveBankruptcyPacerNameCorrectionToSqlServer : RequestHandler<SaveBankruptcyPacerNameCorrectionToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveBankruptcyPacerNameCorrectionToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            return _saveService
                .Save(request.BankruptcyPacerNameCorrection);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(BankruptcyPacerNameCorrection bankruptcyPacerNameCorrection)
            {
                BankruptcyPacerNameCorrection = bankruptcyPacerNameCorrection;
            }

            public BankruptcyPacerNameCorrection BankruptcyPacerNameCorrection { get; }
        }
    }
}