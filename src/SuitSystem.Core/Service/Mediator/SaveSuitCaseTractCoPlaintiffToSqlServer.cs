using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseTractCoPlaintiffToSqlServer : RequestHandler<SaveSuitCaseTractCoPlaintiffToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseTractCoPlaintiffToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var tractCoPlaintiff = request.TractCoPlaintiff;
            tractCoPlaintiff.Tract.SavedToRavenDb = false; // stored on the Tract in ravendb

            var alert = _saveService
                .Save(tractCoPlaintiff); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(TractCoPlaintiff tractCoPlaintiff)
            {
                TractCoPlaintiff = tractCoPlaintiff;
            }

            public TractCoPlaintiff TractCoPlaintiff { get; }
        }
    }
}