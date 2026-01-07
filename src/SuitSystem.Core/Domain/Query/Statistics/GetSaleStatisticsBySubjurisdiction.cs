using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Domain.Query.Statistics
{
    [UsedImplicitly]
    public sealed class GetSaleStatisticsBySubjurisdiction : RequestHandler<GetSaleStatisticsBySubjurisdiction.Request, IEnumerable<SaleStatisticDto>>
    {
        private readonly IRepository _repository;

        [DebuggerStepThrough]
        public GetSaleStatisticsBySubjurisdiction(
            IRepository repository)
        {
            _repository = repository;
        }

        private IEnumerable<SaleStatisticDto> Get(StatisticRequest statisticRequest, bool isResale)
        {
            var requestedSubjurisdictionsLookup = (statisticRequest.Subjurisdictions.Any()
                    ? statisticRequest.Subjurisdictions
                    : statisticRequest.Jurisdiction.Subjurisdictions)
                .ToHashSet();
            var sales = _repository
                .GetAll(new GetSalesForCountyAndDateRange(statisticRequest.Jurisdiction.County, statisticRequest.EventDateFrom, statisticRequest.EventDateTo))
                .ToList();
            var results = new List<SaleStatisticDto>();
            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (var sale in sales)
            {
                var tractsInJurisdiction = sale.Tracts
                    .Where(x => x.IsReSale() == isResale)
                    .Where(x => TractPropertyAccountFilter.Active.GetFrom(x.Tract).Any(y => y.Jurisdiction == statisticRequest.Jurisdiction))
                    // ReSharper disable once AssignNullToNotNullAttribute
                    .Where(x => statisticRequest.SuitFilingCounties.Contains(x.Tract.Case.FilingCounty))
                    .ToList();
                if (!tractsInJurisdiction.Any())
                {
                    continue;
                }

                var judgmentTaxRecordsBySubjurisdiction = tractsInJurisdiction
                    .Select(x => x.Tract)
                    .SelectMany(x => TractPropertyAccountFilter.All.GetFrom(x))
                    .Where(x => x.Jurisdiction == statisticRequest.Jurisdiction)
                    .SelectMany(x => x.JudgmentTaxRecords)
                    .Where(x => requestedSubjurisdictionsLookup.Contains(x.Subjurisdiction))
                    .GroupBy(x => x.Subjurisdiction)
                    .ToList();

                // ReSharper disable once LoopCanBeConvertedToQuery
                foreach (var subjurisdictionGroup in judgmentTaxRecordsBySubjurisdiction)
                {
                    var baseTaxType = statisticRequest.Jurisdiction.BaseTaxType;

                    var saleStatisticDto = new SaleStatisticDto
                    {
                        JurisdictionCode = statisticRequest.Jurisdiction.JurisdictionCode,
                        SaleDescription = sale.SearchName,
                        BaseTax = subjurisdictionGroup.Sum(x => baseTaxType == BaseTaxType.Mois ? x.MaintenanceOperationsTax + x.InterestSinkingTax : x.BaseTax),
                        SubjurisdictionCode = subjurisdictionGroup.Key.SubjurisdictionCode,
                        TotalDue = subjurisdictionGroup.Sum(x => x.TotalDue),
                        DateOfSale = sale.SaleDate
                    };

                    var tractsInSubjurisdiction = subjurisdictionGroup
                        .Select(x => x.TractPropertyAccount)
                        .Select(x => x.Tract)
                        .Select(x => x.SaleTracts.First(y => y.Sale == sale))
                        .Distinct()
                        .ToList();
                    saleStatisticDto.NumberOfPropertiesPosted = tractsInSubjurisdiction.Count;

                    foreach (var tract in tractsInSubjurisdiction)
                    {
                        tract.Status.UpdateStatisticDto(saleStatisticDto);
                    }

                    var soldTracts = tractsInSubjurisdiction.Where(x => x.Status == TractSaleStatus.Sold).ToList();

                    saleStatisticDto.PurchasePrice = soldTracts.Sum(x => x.PurchasePrice);

                    results.Add(saleStatisticDto);
                }
            }

            return results;
        }

        protected override IEnumerable<SaleStatisticDto> Handle(Request request)
        {
            return Get(request.StatisticRequest, request.IsResale);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<SaleStatisticDto>>
        {
            public Request(StatisticRequest statisticRequest, bool isResale)
            {
                StatisticRequest = statisticRequest;
                IsResale = isResale;
            }

            public StatisticRequest StatisticRequest { get; }
            public bool IsResale { get; }
        }
    }
}