using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCasePropertyAccountById : RequestHandler<GetBankruptcyCasePropertyAccountById.Request, BankruptcyPropertyAccount>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCasePropertyAccountById(
            IRepository repository)
        {
            _repository = repository;
        }

        protected override BankruptcyPropertyAccount Handle(Request request)
        {
            return _repository
                .Get<BankruptcyPropertyAccount>(request.BankruptcyPropertyAccountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPropertyAccount>
        {
            public Request(int bankruptcyPropertyAccountId)
            {
                BankruptcyPropertyAccountId = bankruptcyPropertyAccountId;
            }

            public int BankruptcyPropertyAccountId { get; }
        }
    }
}