using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UpdateWorkOrderFileReact : RequestHandler<UpdateWorkOrderFileReact.Request, ReactResponseModel<WorkOrderFileListItemModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateWorkOrderFileReact(
            IRavenDbSaveService ravenDbSaveService,
            ISystemService systemService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _systemService = systemService;
            _mediator = mediator;
        }

        private ReactResponseModel<WorkOrderFileListItemModel> Update(RavenWorkOrder workOrder, Request request)
        {
            var workOrderFile = workOrder.Files.FirstOrDefault(x => x.FileId == request.FileId);
            if (workOrderFile is null)
            {
                return new ReactResponseModel<WorkOrderFileListItemModel>(null, Alert.Failure("Cannot find the updated work order file in the system, please refresh the page and try again."));
            }

            var currentDate = _systemService.CurrentDateTime;
            workOrderFile.Description = request.FileDescription;
            workOrderFile.IsPublic = request.IsPublic;
            workOrderFile.UpdateDate = currentDate;
            workOrderFile.UpdatedBy = _mediator.CurrentUser().LoginName;
            _ravenDbSaveService.Save(workOrder);

            var userCache = _mediator.CreateUserCache();
            var result = _mediator.Send(new ConvertToWorkOrderFileListItemModel.Request(workOrderFile, userCache, workOrder)).Result;

            return new ReactResponseModel<WorkOrderFileListItemModel>(result, Alert.Success($"{workOrderFile.FileName} was successfully updated"));
        }

        protected override ReactResponseModel<WorkOrderFileListItemModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<WorkOrderFileListItemModel>(null, alert);
            }
            var workOrder = _mediator.GetWorkOrderByWorkOrderNumber(request.WorkOrderNumber); // checked
            return Update(workOrder, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<WorkOrderFileListItemModel>>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string FileId { get; set; } = "";
            public bool IsPublic { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string FileDescription { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.WorkOrder)]
            public string WorkOrderNumber { get; set; } = "";
        }
    }
}