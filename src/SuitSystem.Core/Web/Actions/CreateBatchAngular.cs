using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class CreateBatchAngular : RequestHandler<CreateBatchAngular.Request, BatchListModel>
    {
        public const string Error_BatchNameCannotBeBlank = "Batch name cannot be blank. Please enter a batch name to create one";
        public const string Message_BatchWasSuccessfullyCreated = "Batch was successfully created.";

        private readonly IControlNumberService _controlNumberService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBatchAngular(
            IMediator mediator,
            IControlNumberService controlNumberService)
        {
            _mediator = mediator;
            _controlNumberService = controlNumberService;
        }

        private BatchListModel Create(IHavePopulateBatchFields request)
        {
            var user = _mediator.CurrentUser();
            var batch = new RavenBatch();

            var populateAlert = _mediator.Send(new PopulateBatch.Request(request, batch)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new BatchListModel
                {
                    Alert = populateAlert
                };
            }

            batch.ControlNumber = _controlNumberService.GetUniqueControlNumber<RavenBatch, BatchSearchIndex>();
            batch.CreatedByLoginName = user.LoginName;
            batch.OwnerLoginName = user.LoginName;
            batch.DateCreated = _mediator.CurrentDateTime().ConvertLocalToUTCDateTime();
            _mediator.Send(new SaveBatchInRavenDb.Request(batch)).Wait();
            if (request.IsDefault)
            {
                _mediator.Send(new FixDefaultBatch.Request(batch));
            }

            var batchModel = _mediator.Send(new ListBatchesForUserAngular.Request()).Result;
            // this is to support creation of batch from non-Angular pages
            batchModel.Id = batch.BatchId;
            batchModel.Alert = Alert.Success(Message_BatchWasSuccessfullyCreated);
            return batchModel;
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

            if (request.Name.IsNullOrEmpty(true))
            {
                return new BatchListModel
                {
                    Alert = Alert.Failure(Error_BatchNameCannotBeBlank)
                };
            }
            return Create(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchListModel>, IHavePopulateBatchFields
        {
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string Description { get; set; } = "";
            public bool IsDefault { get; set; }
        }
    }
}