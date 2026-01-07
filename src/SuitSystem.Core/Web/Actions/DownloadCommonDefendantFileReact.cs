using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DownloadCommonDefendantFileReact : RequestHandler<DownloadCommonDefendantFileReact.Request, RouteInfo>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadCommonDefendantFileReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download(CommonDefendantFile commonDefendantFile)
        {
            var filePath = _mediator.Send(new GetStorageDirectory.Request(Core.Constants.FilePaths.UploadCommonDefendantDocumentsDirectory, _mediator.Send(new GetDirectoryStructureForFile.Request(commonDefendantFile.Id.ToString())).Result)).Result;
            filePath = Path.Combine(filePath, commonDefendantFile.Id.ToString(), commonDefendantFile.FileName);
            var fileDownloadInfo = new FileDownloadInfo(filePath, nameof(CommonDefendantFile), commonDefendantFile.FileName);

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

            var commonDefendantFile = _mediator.GetCommonDefendantFile(request.CommonDefendantFileId); // checked
            return Download(commonDefendantFile);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            [TsNotNull, NotNull, ValidationType(typeof(CommonDefendantFile))]
            public string CommonDefendantFileId { get; set; } = "";
        }
    }
}