using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyPacerNameCorrectionById : RequestHandler<TryGetBankruptcyPacerNameCorrectionById.Request, BankruptcyPacerNameCorrection>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcyPacerNameCorrectionById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override BankruptcyPacerNameCorrection Handle(Request request)
        {
            if (request.BankruptcyPacerNameCorrectionId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<BankruptcyPacerNameCorrection>(request.BankruptcyPacerNameCorrectionId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPacerNameCorrection>
        {
            public Request(int bankruptcyPacerNameCorrectionId)
            {
                BankruptcyPacerNameCorrectionId = bankruptcyPacerNameCorrectionId;
            }

            public int BankruptcyPacerNameCorrectionId { get; }
        }
    }
}