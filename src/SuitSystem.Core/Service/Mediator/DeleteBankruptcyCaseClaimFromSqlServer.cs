using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyCaseClaimFromSqlServer : RequestHandler<DeleteBankruptcyCaseClaimFromSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyCaseClaimFromSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var bankruptcyPropertyAccount = request.BankruptcyClaim.BankruptcyPropertyAccount;
#pragma warning disable IDE0031
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            // ReSharper disable once UseNullPropagation
            if (!(bankruptcyPropertyAccount is null))
#pragma warning restore IDE0031
            {
                var tract = bankruptcyPropertyAccount.BankruptcyTract;
                // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                if (!(tract is null))
                {
                    tract.SavedToRavenDb = false;
                }
            }

            var alert = _saveService
                .Delete<BankruptcyClaim>(request.BankruptcyClaim.Id);

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(BankruptcyClaim bankruptcyClaim)
            {
                BankruptcyClaim = bankruptcyClaim;
            }

            public BankruptcyClaim BankruptcyClaim { get; }
        }
    }
}