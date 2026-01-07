using System;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateTeaReportDocument : RequestHandler<GenerateTeaReportDocument.Request, Alert>
    {
        internal const string SessionKey = nameof(GenerateTeaReportDocument);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateTeaReportDocument(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(IXpertdocTemplateData teaTemplateData, TeaReportRequest teaReportRequest, string templateClassName, string description)
        {
            var outputFileName = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, "impact_tea_report_" + Guid.NewGuid() + ".tmp");
            var user = _mediator.CurrentUser();
            var notification = _mediator.Send(new QueueTemplateGeneration.Request(teaTemplateData, templateClassName, description, outputFileName, user, true)).Result;
            if (!notification.IsValid)
            {
                return notification.ToAlert();
            }

            var downloadNamePrefix = teaReportRequest.SchoolDistricts.Count == 1 ? teaReportRequest.SchoolDistricts.Single().Name : "Multiple School District";
            var downloadName = downloadNamePrefix + " " + description + $"{_mediator.CurrentDateTime():yyyyMMdd.HHmm}" + ".docx";

            var fileDownloadInfo = new FileDownloadInfo(outputFileName, ReportOutputType.Docx.MimeType, downloadName);
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, description + " report generated")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Generate(request.TeaTemplateData, request.TeaReportRequest, request.TemplateClassName, request.Description);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IXpertdocTemplateData teaTemplateData, TeaReportRequest teaReportRequest, string templateClassName, string description)
            {
                TeaTemplateData = teaTemplateData;
                TeaReportRequest = teaReportRequest;
                TemplateClassName = templateClassName;
                Description = description;
            }

            public IXpertdocTemplateData TeaTemplateData { get; }
            public TeaReportRequest TeaReportRequest { get; }
            public string TemplateClassName { get; }
            public string Description { get; }
        }
    }
}