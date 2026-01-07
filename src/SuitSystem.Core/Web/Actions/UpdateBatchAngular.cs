using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UpdateBatchAngular : RequestHandler<UpdateBatchAngular.Request, BatchUpdateModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBatchAngular(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        private BatchUpdateModel Update(RavenBatch batch, IHavePopulateBatchFields request)
        {
            var populateAlert = _mediator.Send(new PopulateBatch.Request(request, batch)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new BatchUpdateModel
                {
                    Alert = populateAlert
                };
            }

            if (string.IsNullOrEmpty(batch.ControlNumber))
            {
                batch.ControlNumber = GetNewControlNumber.CreateRandomControlNumber();
            }

            _ravenDbSaveService.Delete<RavenBatch>(batch.Id);
            _mediator.Send(new SaveBatchInRavenDb.Request(batch)).Wait();

            var result = new BatchUpdateModel
            {
                Id = string.IsNullOrEmpty(batch.BatchId) ? batch.BatchId : batch.BatchId.ToLower(),
                Description = request.Description,
                Name = request.Name,
                ControlNumber = batch.ControlNumber,
                BatchList = _mediator.Send(new ListBatchesForUserAngular.Request()).Result,
                Alert = Alert.Success("Batch was successfully updated.")
            };
            return result;
        }

        protected override BatchUpdateModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BatchUpdateModel
                {
                    Alert = alert
                };
            }
            var batch = _mediator.Send(new TryGetBatchByKey.Request(request.Id)).Result;
            if (batch is null)
            {
                return new BatchUpdateModel
                {
                    Alert = Alert.Failure("Cannot find the batch, was it deleted?")
                };
            }
            {
                var user = _mediator.CurrentUser();
                var batches = _mediator.Send(new ListBatchesForUserAngular.Request()).Result.Items.ToList();
                // ReSharper disable once AssignNullToNotNullAttribute
                var batchName = _mediator.Send(new GetBatchName.Request(request.Name)).Result;
                if (batches.Any(x => x.CreatedByLoginName == user.LoginName && x.Name.ToIdFormattedString() == batchName.ToIdFormattedString() && x.OwnerLoginName == user.LoginName))
                {
                    var duplicateBatch = batches.First(x => x.CreatedByLoginName == user.LoginName && x.Name.ToIdFormattedString() == batchName.ToIdFormattedString() && x.OwnerLoginName == user.LoginName);
                    if (!duplicateBatch.Id.Equals(batch.BatchId, StringComparison.OrdinalIgnoreCase))
                    {
                        return new BatchUpdateModel
                        {
                            Alert = Alert.Failure(string.Format(PopulateBatch.DuplicateBatchErrorMessage, duplicateBatch.Name))
                        };
                    }
                }
            }
            return Update(batch, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchUpdateModel>, IHavePopulateBatchFields
        {
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
            [TsNull]
            public string Description { get; set; }
            public bool IsDefault { get; set; }
        }
    }
}