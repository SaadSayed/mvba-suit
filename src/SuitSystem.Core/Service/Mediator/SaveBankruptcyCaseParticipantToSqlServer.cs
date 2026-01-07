using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveBankruptcyCaseParticipantToSqlServer : RequestHandler<SaveBankruptcyCaseParticipantToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveBankruptcyCaseParticipantToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var bankruptcyCase = request.Participant.BankruptcyCase;
            bankruptcyCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(request.Participant); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Participant participant)
            {
                Participant = participant;
            }

            public Participant Participant { get; }
        }
    }
}