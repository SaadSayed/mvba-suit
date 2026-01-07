using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseTractToSqlServer : RequestHandler<SaveSuitCaseTractToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseTractToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var tract = request.Tract;
            tract.SavedToRavenDb = false; // not stored on the Case in RavenDB

            var alert = _saveService
                .Save(tract); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Tract tract, bool saveToRavenDb)
            {
                Tract = tract;
                SaveToRavenDb = saveToRavenDb;
            }

            public Tract Tract { get; }
            public bool SaveToRavenDb { get; }
        }
    }
}