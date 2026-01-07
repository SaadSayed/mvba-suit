using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveRavenBankruptcyCaseToRavenDb : RequestHandler<SaveRavenBankruptcyCaseToRavenDb.Request, Alert>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveRavenBankruptcyCaseToRavenDb(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        protected override Alert Handle(Request request)
        {
            var ravenBankruptcyCase = request.Case;
            _ravenDbSaveService.Save(ravenBankruptcyCase);
            return Alert.Empty();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(RavenBankruptcyCase @case)
            {
                Case = @case;
            }

            public RavenBankruptcyCase Case { get; }
        }
    }
}