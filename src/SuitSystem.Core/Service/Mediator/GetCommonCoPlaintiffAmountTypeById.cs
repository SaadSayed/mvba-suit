using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetCommonCoPlaintiffAmountTypeById : RequestHandler<GetCommonCoPlaintiffAmountTypeById.Request, CommonCoPlaintiffAmountType>
    {

        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCommonCoPlaintiffAmountTypeById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override CommonCoPlaintiffAmountType Handle(Request request)
        {
            if (request.CommonCoPlaintiffAmountTypeId <= 0)
            {
                return null;
            }
            return _repository
                .Get<CommonCoPlaintiffAmountType>(request.CommonCoPlaintiffAmountTypeId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonCoPlaintiffAmountType>
        {
            public Request(int commonCoPlaintiffAmountTypeId)
            {
                CommonCoPlaintiffAmountTypeId = commonCoPlaintiffAmountTypeId;
            }

            public int CommonCoPlaintiffAmountTypeId { get; }
        }
    }
}