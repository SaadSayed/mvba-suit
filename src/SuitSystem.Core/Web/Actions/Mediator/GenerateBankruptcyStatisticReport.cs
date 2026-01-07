using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateBankruptcyStatisticReport : RequestHandler<GenerateBankruptcyStatisticReport.Request, string>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GenerateBankruptcyStatisticReport(
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _fileSystemService = fileSystemService;
            _mediator = mediator;
        }

        private string GenerateBankruptcyReport(StatisticRequest statisticRequest, StatisticReportSystemGranularityType systemGranularityType, IEnumerable<Jurisdiction> selectedJurisdictions)
        {
            var tempFilePath = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, "impact_download_bankruptcy_statistic_report_" + Guid.NewGuid() + ".tmp");

            var jurisdictions = _mediator.GetAllJurisdictions().ToList();
            var jurisdictionNameLookup = jurisdictions
                .ToDictionary(x => x.JurisdictionCode, x => x.ContractSortName);
            var jurisdictionCountyNameLookup = jurisdictions
                .ToDictionary(x => x.JurisdictionCode, x => x.County.Name);
            var allSubjurisdictions = _mediator.GetAllSubjurisdictions();
            var subjurisdictionNameLookup = allSubjurisdictions
                .ToDictionary(x => x.Jurisdiction.JurisdictionCode + "|" + x.SubjurisdictionCode, x => x.ContractSortName);
            var jurisdictionCache = _mediator.GetJurisdictionCache();
            jurisdictionCache.AddRange(jurisdictions);
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(allSubjurisdictions);

            using (var fileStream = _fileSystemService.CreateTextFile(tempFilePath))
            {
                var sorted = _mediator.Send(new SortBankruptcyStatistics.Request(_mediator.Send(new BuildBankruptcyStatisticDtos.Request(statisticRequest, systemGranularityType, selectedJurisdictions)).Result, jurisdictionCache, subjurisdictionCache)).Result;
                var withHeadingRows = InjectHeadingRows(sorted);
                var statisticDtos = _mediator.Send(new FilterStatisticsByReportType.Request(withHeadingRows, statisticRequest.StatisticReportTypes, statisticRequest.StatisticReportSystemType)).Result;

                systemGranularityType.WriteStatistics(fileStream, statisticDtos, jurisdictionNameLookup, jurisdictionCountyNameLookup, subjurisdictionNameLookup, statisticRequest.StatisticReportTypes);
            }

            return tempFilePath;
        }

        private static IEnumerable<StatisticDto> InjectHeadingRows(IEnumerable<StatisticDto> items)
        {
            var previousSection = StatisticReportSection.None;
            foreach (var statisticDto in items)
            {
                var section = SortBankruptcyStatistics.GetSectionSortKey(statisticDto);
                if (section != previousSection)
                {
                    previousSection = section;
                    yield return new StatisticDto
                    {
                        IsHeading = true,
                        Section = section
                    };
                }

                yield return statisticDto;
            }
        }

        protected override string Handle(Request request)
        {
            return GenerateBankruptcyReport(request.StatisticRequest, request.SystemGranularityType, request.SelectedJurisdictions);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request([NotNull] StatisticRequest statisticRequest, [NotNull] StatisticReportSystemGranularityType systemGranularityType, [NotNull] IEnumerable<Jurisdiction> selectedJurisdictions)
            {
                StatisticRequest = statisticRequest;
                SystemGranularityType = systemGranularityType;
                SelectedJurisdictions = selectedJurisdictions;
            }

            public StatisticRequest StatisticRequest { get; }
            public StatisticReportSystemGranularityType SystemGranularityType { get; }
            public IEnumerable<Jurisdiction> SelectedJurisdictions { get; }
        }
    }
}