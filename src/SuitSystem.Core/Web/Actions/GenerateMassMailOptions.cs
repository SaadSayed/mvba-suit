using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateMassMailOptions : RequestHandler<GenerateMassMailOptions.Request, RouteInfo>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMassMailOptions(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Generate(string requestWorkOrderEventId)
        {
            var dateTime = _mediator.CurrentDateTime();
            var user = _mediator.CurrentUser();
            var templateData = _mediator.Send(new ConvertToMassMailOptionsReportTemplateData.Request(requestWorkOrderEventId, dateTime, user.LoginName)).Result;
            var outputFileName = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, user.LoginName.Replace(": ", ".") + "." + dateTime.ToString("yyyyMMdd.HHmmss") + ".MassMailReportOptions.docx");
            var notification = _mediator.Send(new QueueTemplateGeneration.Request(templateData, "MassMailOptionsReport", "Mass mail report options", outputFileName, user, true)).Result;
            if (!notification.IsValid)
            {
                return new RouteInfo
                {
                    Alert = Alert.Failure("Error generating Mass Mailing Options Report.")
                };
            }

            var fileDownloadInfo = new FileDownloadInfo(outputFileName, ReportOutputType.Docx.MimeType, Path.GetFileName(outputFileName));
            _mediator.Send(new AddFileDownloadInfoToSession.Request(WriteMassMailReportOptionsFile.MassMailReportPath, fileDownloadInfo, "Mass Mailing Options Report")).Wait();
            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(WriteMassMailReportOptionsFile.MassMailReportPath, "Mass Mailing Options Report")).Result;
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
            if (!_mediator.TryParseWorkOrderEventId(request.WorkOrderEventId, out _, out _, out var parseAlert))
            {
                return new RouteInfo
                {
                    Alert = parseAlert
                };
            }
            return Generate(request.WorkOrderEventId);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string WorkOrderEventId { get; set; } = "";
        }
    }
}