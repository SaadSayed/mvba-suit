using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSubjurisdictionCollectionFeeToSqlServer : RequestHandler<SaveSubjurisdictionCollectionFeeToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSubjurisdictionCollectionFeeToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            return _saveService
                .Save(request.SubjurisdictionCollectionFee);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(SubjurisdictionCollectionFee subjurisdictionCollectionFee)
            {
                SubjurisdictionCollectionFee = subjurisdictionCollectionFee;
            }

            public SubjurisdictionCollectionFee SubjurisdictionCollectionFee { get; }
        }
    }
}