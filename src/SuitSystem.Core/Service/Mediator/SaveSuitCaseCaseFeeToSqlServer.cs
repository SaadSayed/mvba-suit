using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseCaseFeeToSqlServer : RequestHandler<SaveSuitCaseCaseFeeToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseCaseFeeToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var suitCase = request.CaseFee.Case;
            suitCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(request.CaseFee); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(CaseFee caseFee)
            {
                CaseFee = caseFee;
            }

            public CaseFee CaseFee { get; }
        }
    }
}