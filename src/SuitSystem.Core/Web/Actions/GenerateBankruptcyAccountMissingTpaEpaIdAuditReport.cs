using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateBankruptcyAccountMissingTpaEpaIdAuditReport : RequestHandler<GenerateBankruptcyAccountMissingTpaEpaIdAuditReport.Request, Alert>
    {
        internal const string SessionKey = nameof(GenerateBankruptcyAccountMissingTpaEpaIdAuditReport);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateBankruptcyAccountMissingTpaEpaIdAuditReport(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate()
        {
            var result = _mediator.Send(new AuditAccountBankruptcyMissingTpaEpaIdReferences.Request()).Result;
            var downloadInfo = new FileDownloadInfo(result.OutputFile, ReportOutputType.Csv.MimeType, Path.GetFileName(result.OutputFile));
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, downloadInfo, "Bankruptcy Account Missing Tpa EpaId Audit Result")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Generate();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}