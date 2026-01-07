using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DeleteWorkOrderEvent : RequestHandler<DeleteWorkOrderEvent.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteWorkOrderEvent(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Delete(RavenWorkOrder workOrder, string eventId)
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            workOrder.Events = workOrder.Events.Where(x => x.Id != eventId).ToList();

            _ravenDbSaveService.Save(workOrder);

            return Alert.Success("The event was deleted");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            if (!_mediator.TryParseWorkOrderEventId(request.WorkOrderEventId, out var workOrder, out var workOrderEvent, out var parseAlert))
            {
                return parseAlert;
            }

            return Delete(workOrder, workOrderEvent.Id);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string workOrderEventId)
            {
                WorkOrderEventId = workOrderEventId;
            }

            [TsNotNull, NotNull]
            public string WorkOrderEventId { get; set; }
        }
    }
}