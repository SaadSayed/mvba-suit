using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DeleteMultipleBatchesAngular : RequestHandler<DeleteMultipleBatchesAngular.Request, BatchListModel>
    {
        private const string BatchesDeletedMessage = "Batches were successfully deleted.";

        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleBatchesAngular(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        private BatchListModel Delete(Request request)
        {
            foreach (var id in request.ItemIds)
            {
                _ravenDbSaveService.Delete<RavenBatch>(id);
            }

            // wait until deleted batches are not in the index
            var batchListModel = _mediator.Send(new ListBatchesForUserAngular.Request()).Result;
            while (batchListModel.Items.Any(x => request.ItemIds.Contains(x.Id)))
            {
                new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(50));
                batchListModel = _mediator.Send(new ListBatchesForUserAngular.Request()).Result;
            }

            batchListModel.Alert = Alert.Success(BatchesDeletedMessage);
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
            return Delete(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchListModel>
        {
            [TsNotNull, NotNull]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}