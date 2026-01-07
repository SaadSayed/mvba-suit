using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseNonMvbaClientTractToSqlServer : RequestHandler<SaveSuitCaseNonMvbaClientTractToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseNonMvbaClientTractToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var suitCase = request.NonMvbaClientTract.Tract.Case;
            suitCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(request.NonMvbaClientTract); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(NonMvbaClientTract nonMvbaClientTract)
            {
                NonMvbaClientTract = nonMvbaClientTract;
            }

            public NonMvbaClientTract NonMvbaClientTract { get; }
        }
    }
}