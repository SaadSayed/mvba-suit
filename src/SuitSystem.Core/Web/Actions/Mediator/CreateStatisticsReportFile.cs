using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class CreateStatisticsReportFile : RequestHandler<CreateStatisticsReportFile.Request, Alert>
    {
        public const string SessionKey = nameof(CreateStatisticsReportFile);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateStatisticsReportFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(string tempFilePath, string downloadFileName)
        {
            var fileDownloadInfo = new FileDownloadInfo(tempFilePath, ReportOutputType.Csv.MimeType, downloadFileName);
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, "")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Generate(request.TempFilePath, request.DownloadFileName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string tempFilePath, string downloadFileName)
            {
                TempFilePath = tempFilePath;
                DownloadFileName = downloadFileName;
            }

            public string TempFilePath { get; }
            public string DownloadFileName { get; }
        }
    }
}