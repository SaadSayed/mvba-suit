using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveCoPlaintiffTypeToSqlServer : RequestHandler<SaveCoPlaintiffTypeToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveCoPlaintiffTypeToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            return _saveService
                .Save(request.CoPlaintiffType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(CoPlaintiffType coPlaintiffType)
            {
                CoPlaintiffType = coPlaintiffType;
            }

            public CoPlaintiffType CoPlaintiffType { get; }
        }
    }
}