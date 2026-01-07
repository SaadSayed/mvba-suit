using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseDefendantToSqlServer : RequestHandler<SaveSuitCaseDefendantToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseDefendantToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        private Alert Exec(Defendant defendant)
        {
            defendant.SavedToRavenDb = false; // not stored on the Case in ravendb

            var alert = _saveService
                .Save(defendant); // .SavedToRavenDb might change

            return alert;
        }

        protected override Alert Handle(Request request)
        {
            return Exec(request.Defendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Defendant defendant)
            {
                Defendant = defendant;
            }

            public Defendant Defendant { get; }
        }
    }
}