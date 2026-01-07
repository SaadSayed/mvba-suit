using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetWorkOrder : RequestHandler<GetWorkOrder.Request, ReactResponseModel<WorkOrderModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetWorkOrder(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<WorkOrderModel> Get(RavenWorkOrder workOrder)
        {
            var workOrderModel = _mediator.Send(new ConvertToWorkOrderModel.Request(workOrder)).Result;
            return new ReactResponseModel<WorkOrderModel>(workOrderModel, Alert.Empty());
        }

        protected override ReactResponseModel<WorkOrderModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<WorkOrderModel>(null, alert);
            }
            var workOrder = _mediator.GetWorkOrderByWorkOrderNumber(request.WorkOrderNumber);
            return Get(workOrder);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<WorkOrderModel>>
        {
            public Request(string workOrderNumber)
            {
                WorkOrderNumber = workOrderNumber;
            }

            [TsNotNull, NotNull, ValidationType(FieldValidationType.WorkOrder)]
            public string WorkOrderNumber { get; }
        }
    }
}