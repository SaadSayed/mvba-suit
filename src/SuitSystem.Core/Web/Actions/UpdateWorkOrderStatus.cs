using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UpdateWorkOrderStatus : RequestHandler<UpdateWorkOrderStatus.Request, Alert>
    {
        private const string WorkOrderWasUpdated = "Work order was updated.";
        private readonly IRavenDbSaveService _ravendbSaveService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateWorkOrderStatus(
            IRavenDbSaveService ravendbSaveService,
            IMediator mediator)
        {
            _ravendbSaveService = ravendbSaveService;
            _mediator = mediator;
        }

        private Alert Update(RavenWorkOrder workOrder, string requestJobCompleteDate, string requestUpdateCompleteDate)
        {
            workOrder.JobCompleteDate = null;
            if (!string.IsNullOrEmpty(requestJobCompleteDate))
            {
                var date = requestJobCompleteDate.TryGetDate(); // checked
                workOrder.JobCompleteDate = date;
            }

            workOrder.UpdateCompleteDate = null;
            if (!string.IsNullOrEmpty(requestUpdateCompleteDate))
            {
                var date = requestUpdateCompleteDate.TryGetDate(); // checked
                workOrder.UpdateCompleteDate = date;
            }

            _ravendbSaveService.Save(workOrder);
            return Alert.Success(WorkOrderWasUpdated);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var workOrder = _mediator.GetWorkOrderByWorkOrderNumber(request.Id); // checked
            return Update(workOrder, request.JobCompleteDate, request.UpdateCompleteDate);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveWorkOrderStatusDateFields
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.WorkOrder)]
            public string Id { get; set; } = "";
            [TsNull]
            public string JobCompleteDate { get; set; }
            [TsNull]
            public string UpdateCompleteDate { get; set; }
        }
    }
}