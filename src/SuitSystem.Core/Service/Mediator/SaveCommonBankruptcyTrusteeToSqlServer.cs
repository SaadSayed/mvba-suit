using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveCommonBankruptcyTrusteeToSqlServer : RequestHandler<SaveCommonBankruptcyTrusteeToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveCommonBankruptcyTrusteeToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            return _saveService
                .Save(request.CommonBankruptcyTrustee);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(CommonBankruptcyTrustee commonBankruptcyTrustee)
            {
                CommonBankruptcyTrustee = commonBankruptcyTrustee;
            }

            public CommonBankruptcyTrustee CommonBankruptcyTrustee { get; }
        }
    }
}