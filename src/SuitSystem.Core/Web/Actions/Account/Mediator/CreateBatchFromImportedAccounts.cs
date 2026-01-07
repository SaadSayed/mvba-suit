using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class CreateBatchFromImportedAccounts : RequestHandler<CreateBatchFromImportedAccounts.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBatchFromImportedAccounts(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert CreateBatch(ImportAccountsBatchModel model)
        {
            var batchModel = _mediator.Send(new CreateBatchAngular.Request
            {
                Name = model.BatchName
            }).Result;

            if (batchModel.Alert.IsError())
            {
                return batchModel.Alert;
            }

            var batchListModel = _mediator.Send(new AddToBatchAngular.Request
            {
                BatchKey = batchModel.Id,
                EnterprisePropertyAccountIds = model.EnterprisePropertyAccountIds.ToList()
            }).Result;
            return batchListModel.Alert;
        }

        protected override Alert Handle(Request request)
        {
            return CreateBatch(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(ImportAccountsBatchModel model)
            {
                Model = model;
            }

            public ImportAccountsBatchModel Model { get; }
        }
    }
}