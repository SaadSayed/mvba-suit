using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSaleStatistics : RequestHandler<GetSaleStatistics.Request, Tuple<IEnumerable<SaleStatisticDto>, IEnumerable<SaleStatisticDto>>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetSaleStatistics(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<IEnumerable<SaleStatisticDto>, IEnumerable<SaleStatisticDto>> Get(StatisticRequest statisticRequest, IEnumerable<Jurisdiction> selectedJurisdictions)
        {
            IEnumerable<SaleStatisticDto> saleStatisticResults = new List<SaleStatisticDto>();
            IEnumerable<SaleStatisticDto> resaleStatisticResults = new List<SaleStatisticDto>();

            if (statisticRequest.StatisticReportSystemType != StatisticReportSystemType.Suit)
            {
                return new Tuple<IEnumerable<SaleStatisticDto>, IEnumerable<SaleStatisticDto>>(saleStatisticResults, resaleStatisticResults);
            }

            var requestedSales = statisticRequest.StatisticReportTypes.Contains(StatisticReportType.SuitSales);
            var requestedResales = statisticRequest.StatisticReportTypes.Contains(StatisticReportType.SuitResales);
            if (!requestedSales && !requestedResales)
            {
                return new Tuple<IEnumerable<SaleStatisticDto>, IEnumerable<SaleStatisticDto>>(saleStatisticResults, resaleStatisticResults);
            }

            foreach (var jurisdiction in selectedJurisdictions.OrderBy(x => x.DisplayOrderNumber))
            {
                statisticRequest.Jurisdiction = jurisdiction;
                if (requestedSales)
                {
                    saleStatisticResults = saleStatisticResults.Concat(statisticRequest.StatisticReportGranularityType.GetSaleStatistics(statisticRequest, false, _mediator).ToList());
                }

                if (requestedResales)
                {
                    resaleStatisticResults = resaleStatisticResults.Concat(statisticRequest.StatisticReportGranularityType.GetSaleStatistics(statisticRequest, true, _mediator).ToList());
                }
            }

            return new Tuple<IEnumerable<SaleStatisticDto>, IEnumerable<SaleStatisticDto>>(saleStatisticResults, resaleStatisticResults);
        }

        protected override Tuple<IEnumerable<SaleStatisticDto>, IEnumerable<SaleStatisticDto>> Handle(Request request)
        {
            return Get(request.StatisticRequest, request.SelectedJurisdictions);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IEnumerable<SaleStatisticDto>, IEnumerable<SaleStatisticDto>>>
        {
            public Request([NotNull] StatisticRequest statisticRequest, [NotNull] IEnumerable<Jurisdiction> selectedJurisdictions)
            {
                StatisticRequest = statisticRequest;
                SelectedJurisdictions = selectedJurisdictions;
            }

            public StatisticRequest StatisticRequest { get; }
            public IEnumerable<Jurisdiction> SelectedJurisdictions { get; }
        }
    }
}