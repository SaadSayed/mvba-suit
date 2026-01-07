using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveCommonBankruptcyAttorneyToSqlServer : RequestHandler<SaveCommonBankruptcyAttorneyToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveCommonBankruptcyAttorneyToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            return _saveService
                .Save(request.CommonBankruptcyAttorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(CommonBankruptcyAttorney commonBankruptcyAttorney)
            {
                CommonBankruptcyAttorney = commonBankruptcyAttorney;
            }

            public CommonBankruptcyAttorney CommonBankruptcyAttorney { get; }
        }
    }
}