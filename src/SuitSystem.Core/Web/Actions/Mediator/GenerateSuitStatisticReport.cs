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
    public sealed class GenerateSuitStatisticReport : RequestHandler<GenerateSuitStatisticReport.Request, string>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;
        private readonly ISuitStatisticsHeadingRowInjector _suitStatisticsHeadingRowInjector;
        private readonly ISuitStatisticsSorter _suitStatisticsSorter;

        [DebuggerStepThrough]
        public GenerateSuitStatisticReport(
            ISuitStatisticsHeadingRowInjector suitStatisticsHeadingRowInjector,
            ISuitStatisticsSorter suitStatisticsSorter,
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _suitStatisticsHeadingRowInjector = suitStatisticsHeadingRowInjector;
            _fileSystemService = fileSystemService;
            _mediator = mediator;
            _suitStatisticsSorter = suitStatisticsSorter;
        }

        private string GenerateSuitReport(StatisticRequest statisticRequest, StatisticReportSystemGranularityType systemGranularityType, IReadOnlyCollection<Jurisdiction> selectedJurisdictions)
        {
            var tempFilePath = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, "impact_download_suit_statistic_report_" + Guid.NewGuid() + ".tmp");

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
                var sorted = _suitStatisticsSorter.Sort(_mediator.Send(new BuildSuitStatisticDtos.Request(statisticRequest, systemGranularityType, selectedJurisdictions)).Result, jurisdictionCache, subjurisdictionCache);
                var withHeadings = _suitStatisticsHeadingRowInjector.InjectHeadingRows(sorted);
                var statisticDtos = _mediator.Send(new FilterStatisticsByReportType.Request(withHeadings, statisticRequest.StatisticReportTypes, statisticRequest.StatisticReportSystemType)).Result;

                systemGranularityType.WriteStatistics(fileStream, statisticDtos, jurisdictionNameLookup, jurisdictionCountyNameLookup, subjurisdictionNameLookup, statisticRequest.StatisticReportTypes);

                if (systemGranularityType == StatisticReportSystemGranularityType.SuitSummary)
                {
                    if (statisticRequest.StatisticReportTypes.Contains(StatisticReportType.SuitSales) ||
                        statisticRequest.StatisticReportTypes.Contains(StatisticReportType.SuitResales))
                    {
                        var (saleStatisticResults, resaleStatisticResults) = _mediator.Send(new GetSaleStatistics.Request(statisticRequest, selectedJurisdictions)).Result;
                        if (statisticRequest.StatisticReportTypes.Contains(StatisticReportType.SuitSales))
                        {
                            StatisticReportSystemGranularityType.WriteSaleStatistics(fileStream, saleStatisticResults, jurisdictionNameLookup, jurisdictionCountyNameLookup, subjurisdictionNameLookup);
                        }

                        if (statisticRequest.StatisticReportTypes.Contains(StatisticReportType.SuitResales))
                        {
                            StatisticReportSystemGranularityType.WriteResaleStatistics(fileStream, resaleStatisticResults, jurisdictionNameLookup, jurisdictionCountyNameLookup, subjurisdictionNameLookup);
                        }
                    }
                }
            }

            return tempFilePath;
        }

        protected override string Handle(Request request)
        {
            return GenerateSuitReport(request.StatisticRequest, request.SystemGranularityType, request.SelectedJurisdictions);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request([NotNull] StatisticRequest statisticRequest, [NotNull] StatisticReportSystemGranularityType systemGranularityType, [NotNull] IReadOnlyCollection<Jurisdiction> selectedJurisdictions)
            {
                StatisticRequest = statisticRequest;
                SystemGranularityType = systemGranularityType;
                SelectedJurisdictions = selectedJurisdictions;
            }

            public StatisticRequest StatisticRequest { get; }
            public StatisticReportSystemGranularityType SystemGranularityType { get; }
            public IReadOnlyCollection<Jurisdiction> SelectedJurisdictions { get; }
        }
    }
}