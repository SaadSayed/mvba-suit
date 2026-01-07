using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseCaseEventToSqlServer : RequestHandler<SaveSuitCaseCaseEventToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseCaseEventToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var suitCase = request.CaseEvent.Case;
            suitCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(request.CaseEvent); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(CaseEvent caseEvent)
            {
                CaseEvent = caseEvent;
            }

            public CaseEvent CaseEvent { get; }
        }
    }
}