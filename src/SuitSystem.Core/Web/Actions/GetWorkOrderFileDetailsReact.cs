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
    public sealed class GetWorkOrderFileDetailsReact : RequestHandler<GetWorkOrderFileDetailsReact.Request, ReactResponseModel<WorkOrderFileListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetWorkOrderFileDetailsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<WorkOrderFileListItemModel> Get(RavenWorkOrder workOrder, string fileId)
        {
            var files = workOrder.Files;
            var file = files.FirstOrDefault(x => x.FileId == fileId);
            if (file is null)
            {
                return new ReactResponseModel<WorkOrderFileListItemModel>(null, Alert.Failure("Could not find the file with that file id and work order number."));
            }

            var userCache = _mediator.CreateUserCache();
            var result = _mediator.Send(new ConvertToWorkOrderFileListItemModel.Request(file, userCache, workOrder)).Result;
            return new ReactResponseModel<WorkOrderFileListItemModel>(result, Alert.Empty());
        }

        protected override ReactResponseModel<WorkOrderFileListItemModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<WorkOrderFileListItemModel>
                {
                    Alert = alert
                };
            }

            var workOrder = _mediator.GetWorkOrderByWorkOrderNumber(request.WorkOrderNumber); // checked
            return Get(workOrder, request.FileId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<WorkOrderFileListItemModel>>
        {
            [TsNotNull, ValidationRequireNonEmpty, NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string FileId { get; set; } = null;
            [TsNotNull, NotNull, ValidationType(FieldValidationType.WorkOrder)]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string WorkOrderNumber { get; set; } = null;
        }
    }
}