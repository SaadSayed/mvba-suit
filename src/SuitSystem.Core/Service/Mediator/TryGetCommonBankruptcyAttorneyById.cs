using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetCommonBankruptcyAttorneyById : RequestHandler<TryGetCommonBankruptcyAttorneyById.Request, CommonBankruptcyAttorney>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCommonBankruptcyAttorneyById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override CommonBankruptcyAttorney Handle(Request request)
        {
            if (request.CommonBankruptcyAttorneyId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<CommonBankruptcyAttorney>(request.CommonBankruptcyAttorneyId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonBankruptcyAttorney>
        {
            public Request(int commonBankruptcyAttorneyId)
            {
                CommonBankruptcyAttorneyId = commonBankruptcyAttorneyId;
            }

            public int CommonBankruptcyAttorneyId { get; }
        }
    }
}