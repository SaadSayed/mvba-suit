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
    public sealed class GetSaleStatisticsByJurisdiction : RequestHandler<GetSaleStatisticsByJurisdiction.Request, IEnumerable<SaleStatisticDto>>
    {
        private readonly IRepository _repository;

        [DebuggerStepThrough]
        public GetSaleStatisticsByJurisdiction(
            IRepository repository)
        {
            _repository = repository;
        }

        private IEnumerable<SaleStatisticDto> Get(StatisticRequest statisticRequest, bool isResale)
        {
            var sales = _repository
                .GetAll(new GetSalesForCountyAndDateRange(statisticRequest.Jurisdiction.County, statisticRequest.EventDateFrom, statisticRequest.EventDateTo))
                .ToList();
            var results = new List<SaleStatisticDto>();
            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (var sale in sales)
            {
                var tractsInJurisdiction = sale.Tracts
                    .Where(x => x.IsReSale() == isResale)
                    .Where(x => TractPropertyAccountFilter.All.GetFrom(x.Tract).Any(y => y.Jurisdiction == statisticRequest.Jurisdiction))
                    // ReSharper disable once AssignNullToNotNullAttribute
                    .Where(x => statisticRequest.SuitFilingCounties.Contains(x.Tract.Case.FilingCounty))
                    .ToList();
                if (!tractsInJurisdiction.Any())
                {
                    continue;
                }

                var activeTracts = tractsInJurisdiction
                    .Where(x => x.Status != TractSaleStatus.Withdrawn)
                    .ToList();

                var soldTracts = activeTracts.Where(x => x.Status == TractSaleStatus.Sold).ToList();
                var jurisdictionJudgmentTaxRecords = tractsInJurisdiction
                    .Select(x => x.Tract)
                    .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                    .Where(x => x.Jurisdiction == statisticRequest.Jurisdiction)
                    .SelectMany(x => x.JudgmentTaxRecords)
                    .ToList();

                var baseTaxType = statisticRequest.Jurisdiction.BaseTaxType;

                var saleStatisticDto = new SaleStatisticDto
                {
                    JurisdictionCode = statisticRequest.Jurisdiction.JurisdictionCode,
                    SaleDescription = sale.SearchName,
                    NumberOfPropertiesBidInTrust = activeTracts.Count(x => x.Status == TractSaleStatus.BidInTrust),
                    NumberOfPropertiesWithdrawn = tractsInJurisdiction.Count(x => x.Status == TractSaleStatus.Withdrawn),
                    NumberOfPropertiesPosted = tractsInJurisdiction.Count,
                    NumberOfPropertiesSold = soldTracts.Count,
                    NumberOfPropertiesStillPending = activeTracts.Count(x => x.Status == TractSaleStatus.SalePending),
                    BaseTax = jurisdictionJudgmentTaxRecords.Sum(x => baseTaxType == BaseTaxType.Mois ? x.MaintenanceOperationsTax + x.InterestSinkingTax : x.BaseTax),
                    PurchasePrice = soldTracts.Sum(x => x.PurchasePrice),
                    SubjurisdictionCode = null,
                    TotalDue = jurisdictionJudgmentTaxRecords.Sum(x => x.TotalDue),
                    DateOfSale = sale.SaleDate
                };
                results.Add(saleStatisticDto);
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