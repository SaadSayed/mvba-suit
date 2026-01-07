using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveBankruptcyCaseParticipantAlternateNameToSqlServer : RequestHandler<SaveBankruptcyCaseParticipantAlternateNameToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveBankruptcyCaseParticipantAlternateNameToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var bankruptcyCase = request.AlternateName.Participant.BankruptcyCase;
            bankruptcyCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(request.AlternateName); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(AlternateName alternateName)
            {
                AlternateName = alternateName;
            }

            public AlternateName AlternateName { get; }
        }
    }
}