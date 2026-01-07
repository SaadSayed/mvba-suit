using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetBatchAngular : RequestHandler<GetBatchAngular.Request, BatchModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBatchAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BatchModel Edit(RavenBatch batch)
        {
            var batchModel = _mediator.Send(new ConvertToBatchModel.Request(batch)).Result;
            return batchModel;
        }

        protected override BatchModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BatchModel
                {
                    Alert = alert
                };
            }
            var batch = _mediator.Send(new TryGetBatchByKey.Request(request.BatchId)).Result;
            if (batch is null)
            {
                return new BatchModel
                {
                    Alert = Alert.Failure("Cannot find batch " + request.BatchId + " in RavenDB.")
                };
            }
            return Edit(batch);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchModel>
        {
            public Request(string batchId)
            {
                BatchId = batchId;
            }

            [TsNotNull, NotNull]
            public string BatchId { get; }
        }
    }
}