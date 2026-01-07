using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DeleteWorkOrder : RequestHandler<DeleteWorkOrder.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteWorkOrder(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Delete(RavenWorkOrder workOrder)
        {
            _ravenDbSaveService.Delete(workOrder);
            return Alert.Success("The Work Order was deleted.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var workOrder = _mediator.TryGetWorkOrderByWorkOrderNumber(request.WorkOrderNumber); // checked
            return Delete(workOrder);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string workOrderNumber)
            {
                WorkOrderNumber = workOrderNumber;
            }

            [TsNotNull, NotNull, ValidationType(FieldValidationType.WorkOrder)]
            public string WorkOrderNumber { get; set; }
        }
    }
}