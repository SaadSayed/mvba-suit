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
    public sealed class CreateBatchFromAngular : RequestHandler<CreateBatchFromAngular.Request, AngularResponseModel<BatchModel>>
    {
        // ReSharper disable once MemberCanBePrivate.Global

        private readonly IControlNumberService _controlNumberService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBatchFromAngular(
            IMediator mediator,
            IControlNumberService controlNumberService)
        {
            _mediator = mediator;
            _controlNumberService = controlNumberService;
        }

        private AngularResponseModel<BatchModel> Create(IHavePopulateBatchFields request)
        {
            var user = _mediator.CurrentUser();
            var batch = new RavenBatch();

            var populateAlert = _mediator.Send(new PopulateBatch.Request(request, batch)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<BatchModel>(null, populateAlert);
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

            // this is to support creation of batch from non-angular pages
            var model = _mediator.Send(new ConvertToBatchModel.Request(batch)).Result;
            return new AngularResponseModel<BatchModel>(model, Alert.Success("Batch was successfully created."));
        }

        protected override AngularResponseModel<BatchModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<BatchModel>(null, alert);
            }
            return Create(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<BatchModel>>, IHavePopulateBatchFields
        {
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string Description { get; set; }
            public bool IsDefault { get; set; }
        }
    }
}