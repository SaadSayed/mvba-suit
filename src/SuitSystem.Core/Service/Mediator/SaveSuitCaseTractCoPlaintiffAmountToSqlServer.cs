using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseTractCoPlaintiffAmountToSqlServer : RequestHandler<SaveSuitCaseTractCoPlaintiffAmountToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseTractCoPlaintiffAmountToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var tractCoPlaintiffAmount = request.TractCoPlaintiffAmount;
            tractCoPlaintiffAmount.TractCoPlaintiff.Tract.SavedToRavenDb = false; // stored on the Tract in ravendb

            var alert = _saveService
                .Save(tractCoPlaintiffAmount); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(TractCoPlaintiffAmount tractCoPlaintiffAmount)
            {
                TractCoPlaintiffAmount = tractCoPlaintiffAmount;
            }

            public TractCoPlaintiffAmount TractCoPlaintiffAmount { get; }
        }
    }
}