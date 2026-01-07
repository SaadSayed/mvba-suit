using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DownloadSuitsMissingFilingCounty : RequestHandler<DownloadSuitsMissingFilingCounty.Request, RouteInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadSuitsMissingFilingCounty(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private RouteInfo Download()
        {
            var headings = new[] { "CaseLink", "CauseNumber", "ControlNumber", "Inactive", "DateCreated", "PlaintiffStyling", "DefendantStyling", "SuitType" };
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<RavenSuitCase, SuitCaseSearchIndex>()
                    .Where(x => x.FilingCountyId == 0);
                var cases = session.GetAllFrom(query, uint.MaxValue).ToList();
                _mediator.Send(new RemoveDeletedCasesFromRavenAndList.Request(cases)).Wait();
                var records = cases
                    .Where(x => !(x.CauseNumber is null))
                    .Select(x => new Record(new[]
                        {
                            "http://" + Core.Constants.ServerName + Core.Constants.Routes.CaseDetails(x.CaseId),
                            x.CauseNumber,
                            x.ControlNumber,
                            x.Inactive.ToString(),
                            x.CreateDate.ConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976(),
                            x.PlaintiffStyling,
                            x.DefendantStyling,
                            x.SuitType
                        },
                        headings))
                    .ToList();

                var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records)).Result;

                var fileInfo = new FileDownloadInfo(outputFilePath, ReportOutputType.Csv.MimeType, "SuitsMissingFilingCounty.csv");
                return new RouteInfo
                {
                    File = _mediator.Send(new DownloadAndDelete.Request(fileInfo)).Result
                };
            }
        }

        protected override RouteInfo Handle(Request request)
        {
            return Download();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
        }
    }
}