using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyCaseTractPropertyAccountTaxRecordById : RequestHandler<TryGetBankruptcyCaseTractPropertyAccountTaxRecordById.Request, BankruptcyTaxRecord>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcyCaseTractPropertyAccountTaxRecordById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override BankruptcyTaxRecord Handle(Request request)
        {
            if (request.BankruptcyTaxRecordId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<BankruptcyTaxRecord>(request.BankruptcyTaxRecordId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyTaxRecord>
        {
            public Request(int bankruptcyTaxRecordId)
            {
                BankruptcyTaxRecordId = bankruptcyTaxRecordId;
            }

            public int BankruptcyTaxRecordId { get; }
        }
    }
}