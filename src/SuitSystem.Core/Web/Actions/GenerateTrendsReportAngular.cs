using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateTrendsReportAngular : RequestHandler<GenerateTrendsReportAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateTrendsReportAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(string jurisdictionKey)
        {
            var fileDownloadInfo = _mediator.Send(new GenerateTrendsWordReport.Request(jurisdictionKey)).Result;
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(GenerateTrendsWordReport.SessionKey, fileDownloadInfo, "Export")).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Generate(request.Jurisdiction.Key);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public SelectedValueWithKey Jurisdiction { get; set; } = new SelectedValueWithKey();
        }
    }
}