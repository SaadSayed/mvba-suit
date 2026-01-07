using System.Linq;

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
    public sealed class ListWorkOrderFilesReact : RequestHandler<ListWorkOrderFilesReact.Request, ReactResponseListModel<WorkOrderFileListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListWorkOrderFilesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<WorkOrderFileListItemModel> List(RavenWorkOrder workOrder)
        {
            var userCache = _mediator.CreateUserCache();

            var entityFileModels = workOrder.Files?
                .Select(x => _mediator.Send(new ConvertToWorkOrderFileListItemModel.Request(x, userCache, workOrder)).Result)
                .ToList();
            return new ReactResponseListModel<WorkOrderFileListItemModel>(entityFileModels, Alert.Empty());
        }

        protected override ReactResponseListModel<WorkOrderFileListItemModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<WorkOrderFileListItemModel>(null, alert);
            }
            var workOrder = _mediator.GetWorkOrderByWorkOrderNumber(request.WorkOrderNumber); // checked
            return List(workOrder);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<WorkOrderFileListItemModel>>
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