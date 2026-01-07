using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseDefendantCitationToSqlServer : RequestHandler<SaveSuitCaseDefendantCitationToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseDefendantCitationToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var suitCase = request.Citation.Defendant.Case;
            suitCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(request.Citation); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Citation citation)
            {
                Citation = citation;
            }

            public Citation Citation { get; }
        }
    }
}