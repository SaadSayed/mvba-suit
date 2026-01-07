using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveEnterprisePropertyAccountToRavenDb : RequestHandler<SaveEnterprisePropertyAccountToRavenDb.Request, Alert>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveEnterprisePropertyAccountToRavenDb(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        protected override Alert Handle(Request request)
        {
            var account = request.EnterprisePropertyAccount;
            _ravenDbSaveService.Save(account);
            return Alert.Empty();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(EnterprisePropertyAccount enterprisePropertyAccount)
            {
                EnterprisePropertyAccount = enterprisePropertyAccount;
            }

            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
        }
    }
}