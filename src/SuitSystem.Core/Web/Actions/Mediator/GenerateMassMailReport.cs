using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Service.Statistics;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateMassMailReport : RequestHandler<GenerateMassMailReport.Request, string>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMassMailReport(
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _fileSystemService = fileSystemService;
            _mediator = mediator;
        }

        private string Generate(StatisticRequest statisticRequest, IReadOnlyCollection<Jurisdiction> selectedJurisdictions)
        {
            var tempFilePath = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, "impact_download_mass_mail_statistic_report_" + Guid.NewGuid() + ".tmp");

            StatisticResultsModel massMailResults;
            if (statisticRequest.IncludeDetails)
            {
                var massMailDetailResults = _mediator.Send(new GetMassMailDetailStatistics.Request(statisticRequest, StatisticReportSystemGranularityType.MassMailDetails, selectedJurisdictions)).Result;
                massMailResults = _mediator.Send(new GetMassMailDetailResults.Request(massMailDetailResults, statisticRequest.StatisticReportGranularityType)).Result;
            }
            else
            {
                var massMailSummaryResults = _mediator.Send(new GetMassMailSummaryStatistics.Request(statisticRequest, StatisticReportSystemGranularityType.MassMailSummary, selectedJurisdictions)).Result;
                massMailResults = _mediator.Send(new GetMassMailSummaryResults.Request(massMailSummaryResults, statisticRequest.StatisticReportGranularityType)).Result;
            }

            using (var fileStream = _fileSystemService.CreateTextFile(tempFilePath))
            {
                WriteStatistics(fileStream, massMailResults);
            }

            return tempFilePath;
        }

        private static void WriteStatistics(TextWriter textWriter, StatisticResultsModel results)
        {
            textWriter.WriteLine(results.Keys.Join(","));
            foreach (var value in results.Values)
            {
                var args = value.Select(x => (object)x).ToArray();
                textWriter.WriteLine(results.Format, args);
            }
        }

        protected override string Handle(Request request)
        {
            return Generate(request.StatisticRequest, request.SelectedJurisdictions);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(StatisticRequest statisticRequest, IReadOnlyCollection<Jurisdiction> selectedJurisdictions)
            {
                StatisticRequest = statisticRequest;
                SelectedJurisdictions = selectedJurisdictions;
            }

            public StatisticRequest StatisticRequest { get; }
            public IReadOnlyCollection<Jurisdiction> SelectedJurisdictions { get; }
        }
    }
}