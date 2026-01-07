using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DownloadWorkOrderFileReact : RequestHandler<DownloadWorkOrderFileReact.Request, RouteInfo>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadWorkOrderFileReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download(RavenWorkOrder workOrder, string requestedFileKey)
        {
            var entityFileModels = workOrder.Files?.ToList() ?? new List<WorkOrderFile>();

            var match = entityFileModels.FirstOrDefault(x => x.FileId == requestedFileKey);
            if (match is null)
            {
                return new RouteInfo
                {
                    Alert = Alert.Failure("Found no file " + requestedFileKey + " for WorkOrder " + workOrder.Number)
                };
            }

            FileDownloadInfo fileDownloadInfo;
            var structure = _mediator.Send(new GetDirectoryStructureForFile.Request(workOrder.Number)).Result;
            using (new AppPoolUserImpersonator())
            {
                var fileDir = _mediator.Send(new GetStorageDirectory.Request(Core.Constants.FilePaths.UploadWorkOrderDocumentsDirectory, structure)).Result;

                var filePath = Path.Combine(fileDir, workOrder.Number, match.FileName);

                fileDownloadInfo = new FileDownloadInfo(filePath, ReportOutputType.Docx.MimeType, match.FileName);
            }

            return new RouteInfo
            {
                File = new QueuedFileResultData(fileDownloadInfo)
            };
        }

        protected override RouteInfo Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new RouteInfo
                {
                    Alert = alert
                };
            }
            var workOrder = _mediator.GetWorkOrderByWorkOrderNumber(request.WorkOrderNumber); // checked
            return Download(workOrder, request.FileId);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.WorkOrder)]
            public string WorkOrderNumber { get; set; } = "";
            [TsNotNull, ValidationRequireNonEmpty, NotNull]
            public string FileId { get; set; } = "";
        }
    }
}