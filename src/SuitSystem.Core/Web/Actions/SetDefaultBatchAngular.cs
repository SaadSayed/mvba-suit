using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetDefaultBatchAngular : RequestHandler<SetDefaultBatchAngular.Request, BatchListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetDefaultBatchAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BatchListModel SetDefault(RavenBatch batch)
        {
            _mediator.Send(new FixDefaultBatch.Request(batch));

            batch.IsDefault = true;
            _mediator.Send(new SaveBatchInRavenDb.Request(batch)).Wait();
            var batchListModel = _mediator.Send(new ListBatchesForUserAngular.Request()).Result;
            batchListModel.Alert = Alert.Success($"{batch.Name} is your new default batch");
            return batchListModel;

        }

        protected override BatchListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BatchListModel
                {
                    Alert = alert
                };
            }
            var batch = _mediator.Send(new TryGetBatchByKey.Request(request.DefaultBatchId)).Result;
            if (batch is null)
            {
                return new BatchListModel
                {
                    Alert = Alert.Failure("Cannot find the batch, was it deleted?")
                };
            }
            return SetDefault(batch);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchListModel>
        {
            [TsNotNull, NotNull, ValidationFieldLabel("Batch")]
            public string DefaultBatchId { get; set; } = "";
        }
    }
}