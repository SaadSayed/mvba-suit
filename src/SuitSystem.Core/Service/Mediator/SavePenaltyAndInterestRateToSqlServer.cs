using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SavePenaltyAndInterestRateToSqlServer : RequestHandler<SavePenaltyAndInterestRateToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SavePenaltyAndInterestRateToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            return _saveService
                .Save(request.PenaltyAndInterestRate);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(PenaltyAndInterestRate penaltyAndInterestRate)
            {
                PenaltyAndInterestRate = penaltyAndInterestRate;
            }

            public PenaltyAndInterestRate PenaltyAndInterestRate { get; }
        }
    }
}