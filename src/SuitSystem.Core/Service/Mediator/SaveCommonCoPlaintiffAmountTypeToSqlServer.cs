using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveCommonCoPlaintiffAmountTypeToSqlServer : RequestHandler<SaveCommonCoPlaintiffAmountTypeToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveCommonCoPlaintiffAmountTypeToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            return _saveService
                .Save(request.CommonCoPlaintiffAmountType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(CommonCoPlaintiffAmountType commonCoPlaintiffAmountType)
            {
                CommonCoPlaintiffAmountType = commonCoPlaintiffAmountType;
            }

            public CommonCoPlaintiffAmountType CommonCoPlaintiffAmountType { get; }
        }
    }
}