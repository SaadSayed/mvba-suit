using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.YearTotalsReport;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Service.SummaryReport
{
	[UsedImplicitly]
	public sealed class GenerateSummaryReport : RequestHandler<GenerateSummaryReport.Request>
	{
		private readonly IDocumentGenerationMessageHandler _documentGenerationMessageHandler;
		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly ISuitStatisticsHeadingRowInjector _suitStatisticsHeadingRowInjector;
		private readonly ISuitStatisticsSorter _suitStatisticsSorter;
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public GenerateSummaryReport(
			ISuitStatisticsHeadingRowInjector suitStatisticsHeadingRowInjector,
			ISuitStatisticsSorter suitStatisticsSorter,
			IRavenDbRepository ravenDbRepository,
			IDocumentGenerationMessageHandler documentGenerationMessageHandler,
			IMediator mediator)
		{
			_suitStatisticsHeadingRowInjector = suitStatisticsHeadingRowInjector;
			_suitStatisticsSorter = suitStatisticsSorter;
			_ravenDbRepository = ravenDbRepository;
			_documentGenerationMessageHandler = documentGenerationMessageHandler;
			_mediator = mediator;
		}

		private void Generate(StatisticRequest statisticReportRequest, IReadOnlyCollection<int> selectedJurisdictionIds, string outputFilePath)
		{
			var currentDateTime = _mediator.CurrentDateTime();

			var templateData = new SummaryReportTemplateData
			                   {
				                   StartDate = statisticReportRequest.EventDateFrom is null ? "all" : statisticReportRequest.EventDateFrom.DisplayAs_9_23_1976(),
				                   EndDate = statisticReportRequest.EventDateTo is null ? "no end date" : statisticReportRequest.EventDateTo.DisplayAs_9_23_1976(),
				                   ReportDate = currentDateTime.DisplayAs_9_23_1976(),
				                   JurisdictionSummaries = BuildJurisdictionSummaries(statisticReportRequest, selectedJurisdictionIds).ToArray(),
				                   OutputPath = outputFilePath,
				                   TemplateClassName = "SummaryReport",
				                   TemplateDllPath = "SummaryReport.dll"
			                   };
			templateData.JurisdictionSummaries.Last().AddPageBreak = false;

			var notification = _documentGenerationMessageHandler.GenerateDocument(templateData);
			if (!notification.Item2.IsValid)
			{
				throw new Exception(notification.ToString());
			}
		}


// ReSharper disable ParameterTypeCanBeEnumerable.Local
		private IEnumerable<JurisdictionSummaryModelForSummaryReport> BuildJurisdictionSummaries(StatisticRequest statisticReportRequest, IReadOnlyCollection<int> selectedJurisdictionIds)
// ReSharper restore ParameterTypeCanBeEnumerable.Local
		{
			var wantedJurisdictions = GetSelectedJurisdictions(selectedJurisdictionIds);
			foreach (var jurisdiction in wantedJurisdictions.OrderBy(x => x.DisplayOrderNumber))
			{
				statisticReportRequest.Jurisdiction = jurisdiction;
				statisticReportRequest.SuitFilingCounties = jurisdiction.FilingCounties.ToHashSet();

				var suitStatistics = GetSuitStatisticsForJurisdiction(statisticReportRequest, jurisdiction);
				var saleStatistics = GetSaleStatisticsForJurisdiction(statisticReportRequest);
				var resaleStatistics = GetResaleStatisticsForJurisdiction(statisticReportRequest);
				var mailoutResults = GetMailoutResultsForJurisdiction(statisticReportRequest, jurisdiction);
				var yearTotalsData = GetYearTotalsDataForJurisdiction(jurisdiction);

				yield return new JurisdictionSummaryModelForSummaryReport
				             {
					             JurisdictionName = jurisdiction.ContractSortName,
					             DataLoadDate = jurisdiction.DataLoadFileDate.DisplayAs_9_23_1976(),
					             SuitActivities = suitStatistics.Where(x => !x.IsHeading)
						             .Select(ConvertToSuitActivity)
						             .ToArray(),
					             SaleActivities = saleStatistics
						             .Select(ConvertToSaleActivity)
						             .ToArray(),
					             ResaleActivities = resaleStatistics
						             .Select(ConvertToSaleActivity)
						             .ToArray(),
					             MailoutActivities = mailoutResults
						             .GroupBy(x => x.LetterType)
						             .Select(ConvertToMailoutActivity)
									 .OrderBy(x => x.LetterDate)
						             .ToArray(),
					             YearTotalsData = yearTotalsData
				             };
			}
		}

		private static MailoutActivityModelForSummaryReport ConvertToMailoutActivity(IGrouping<string, WorkOrderDetailsRow> workOrderDetailsRows)
		{
			var rows = workOrderDetailsRows.OrderByDescending(x => x.LetterDate).ToArray();
			var first = rows.First();
			return new MailoutActivityModelForSummaryReport
			       {
				       Count = rows.Sum(x => x.PropertyCount),
				       LetterDate = first.LetterDate.DisplayAs_9_23_1976(),
				       LetterType = workOrderDetailsRows.Key,
				       TotalBaseTax = rows.Sum(x => x.TotalBaseTax),
				       TotalCalcTax = rows.Sum(x => x.TotalCalculatedTax)
			       };
		}

		private static SaleActivityModelForSummaryReport ConvertToSaleActivity(SaleStatisticDto saleStatisticDto)
		{
			return new SaleActivityModelForSummaryReport
			       {
				       BaseTax = saleStatisticDto.BaseTax,
				       TotalDue = saleStatisticDto.TotalDue,
				       BidInTrustCount = saleStatisticDto.NumberOfPropertiesBidInTrust,
				       PostedCount = saleStatisticDto.NumberOfPropertiesPosted,
				       SoldCount = saleStatisticDto.NumberOfPropertiesSold,
				       WithdrawnCount = saleStatisticDto.NumberOfPropertiesWithdrawn,
				       SaleDate = saleStatisticDto.DateOfSale.DisplayAs_9_23_1976()
			       };
		}

		private static SuitActivityModelForSummaryReport ConvertToSuitActivity(StatisticDto statisticDto)
		{
			return new SuitActivityModelForSummaryReport
			       {
				       BaseTax = statisticDto.BaseTax,
				       TotalDue = statisticDto.TotalDue,
				       ItemCount = statisticDto.NumberOfItems,
				       PropertyCount = statisticDto.NumberOfAccounts,
				       Status = statisticDto.CaseEventType.GetCaseEventDescription(statisticDto.DocumentType, statisticDto.LetterType, statisticDto.SuitType, statisticDto.JudgmentType)
			       };
		}

// ReSharper disable once SuggestBaseTypeForParameter
		private IEnumerable<WorkOrderDetailsRow> GetMailoutResultsForJurisdiction(StatisticRequest statisticReportRequest, Jurisdiction jurisdiction)
		{
			List<WorkOrderDetailsRow> mailoutResults;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session.Query<WorkOrderDetailsRow, SummaryReportWorkOrderDetailsIndex>()
 					.Where(x => x.JurisdictionCode == jurisdiction.JurisdictionCode);
				if (!(statisticReportRequest.EventDateFrom is null))
				{
					query = query.Where(x => x.LetterDate >= statisticReportRequest.EventDateFrom);
				}
				if (!(statisticReportRequest.EventDateTo is null))
				{
					query = query.Where(x => x.LetterDate <= statisticReportRequest.EventDateTo);
				}
				mailoutResults = session.GetAllFrom(query.ProjectInto<WorkOrderDetailsRow>())
					.OrderBy(x => x.LetterType).ToList();
			}
			return mailoutResults;
		}

		private IEnumerable<SaleStatisticDto> GetResaleStatisticsForJurisdiction(StatisticRequest statisticReportRequest)
		{
			var resaleStatisticResults = statisticReportRequest.StatisticReportGranularityType.GetSaleStatistics(statisticReportRequest, true, _mediator);
			return resaleStatisticResults;
		}

		private IEnumerable<SaleStatisticDto> GetSaleStatisticsForJurisdiction(StatisticRequest statisticReportRequest)
		{
			var saleStatisticResults = statisticReportRequest.StatisticReportGranularityType.GetSaleStatistics(statisticReportRequest, false, _mediator);
			return saleStatisticResults;
		}

		private IEnumerable<Jurisdiction> GetSelectedJurisdictions(IReadOnlyCollection<int> jurisdictionIds)
		{
			return _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName()
				.Where(x => jurisdictionIds.Contains(x.Id));
		}

		private IEnumerable<StatisticDto> GetSuitStatisticsForJurisdiction(StatisticRequest statisticReportRequest, Jurisdiction jurisdiction)
		{
			statisticReportRequest.Jurisdiction = jurisdiction;
			var jurisdictionCache = _mediator.GetJurisdictionCache();
			jurisdictionCache.Add(jurisdiction);
			var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
			subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);
			var statisticDtos = statisticReportRequest
				.StatisticReportGranularityType.GetSuitStatistics(statisticReportRequest, StatisticReportSystemGranularityType.SuitSummary, _mediator)
				.ToList(); // this .ToList() prevents an NHibernate exception re: > 2100 parameters, see bugz: 24986
			var sorted = _suitStatisticsSorter.Sort(statisticDtos, jurisdictionCache, subjurisdictionCache);
			var withHeadings = _suitStatisticsHeadingRowInjector.InjectHeadingRows(sorted);
			var filteredByReportType = _mediator.Send(new FilterStatisticsByReportType.Request(withHeadings, statisticReportRequest.StatisticReportTypes, statisticReportRequest.StatisticReportSystemType)).Result;
			return filteredByReportType;
		}

		private YearTotalsPageData GetYearTotalsDataForJurisdiction(Jurisdiction jurisdiction)
		{
			var yearTotalsReportRequest = new YearTotalsReportRequest
			                              {
				                              InsolvencyFilterType = Option_IncludeExcludeOnly.Exclude,
				                              Jurisdiction = jurisdiction,
				                              SelectedSubjurisdictions = jurisdiction.Subjurisdictions.Where(x => x.Active && x.IsClient).ToArray()
			                              };
			var yearTotalsReportData = _mediator.GetYearTotalsReportData(yearTotalsReportRequest);
			var summaryData = yearTotalsReportData.LastOrDefault() ?? new YearTotalClient();
			var converted = _mediator.Send(new ConvertToYearTotalsPageData.Request(summaryData)).Result;
			var minimalSummaryData = new YearTotalsPageData
			                         {
				                         Summary = converted.Summary,
				                         YearTotals = converted.YearTotals
			                         };
			return minimalSummaryData;
		}

		protected override void Handle(Request request)
		{
			Generate(request.StatisticReportRequest, request.SelectedJurisdictionIds, request.OutputFilePath);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public StatisticRequest StatisticReportRequest { get; }
            public IReadOnlyCollection<int> SelectedJurisdictionIds { get; }
            public string OutputFilePath { get; }

            public Request([NotNull] StatisticRequest statisticReportRequest, [NotNull] IReadOnlyCollection<int> selectedJurisdictionIds, [NotNull] string outputFilePath)
            {
                StatisticReportRequest = statisticReportRequest;
                SelectedJurisdictionIds = selectedJurisdictionIds;
                OutputFilePath = outputFilePath;
            }
        }
    }
}