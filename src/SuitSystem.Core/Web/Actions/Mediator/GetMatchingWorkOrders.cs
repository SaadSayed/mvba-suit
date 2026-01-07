using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetMatchingWorkOrders : RequestHandler<GetMatchingWorkOrders.Request, IList<RavenWorkOrder>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetMatchingWorkOrders(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IEnumerable<RavenWorkOrder> Get(StatisticRequest request, IEnumerable<Jurisdiction> selectedJurisdictions)
        {
            IList<RavenWorkOrder> workOrders;
            var jurisdictionCodes = selectedJurisdictions.Select(x => x.JurisdictionCode).ToList();
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var ravenQuery = session.Query<RavenWorkOrder, WorkOrdersByJurisdictionIndex>()
                    .Where(x => x.JurisdictionCode.In(jurisdictionCodes));
                workOrders = session.GetAllFrom(ravenQuery)
                    .ToList();
            }

            if (!(request.EventDateFrom is null))
            {
                request.EventDateFrom = request.EventDateFrom.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                workOrders = workOrders.Where(x => x.LetterDate >= request.EventDateFrom).ToList();
            }

            if (!(request.EventDateTo is null))
            {
                request.EventDateTo = request.EventDateTo.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                workOrders = workOrders.Where(x => x.LetterDate <= request.EventDateTo).ToList();
            }

            if (!(request.CreateDateFrom is null))
            {
                request.CreateDateFrom = request.CreateDateFrom.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                workOrders = workOrders
                    .Select(x =>
                    {
                        x.Events = x.Events?.Where(y => y.TransactionDate >= request.CreateDateFrom.Value).ToList();
                        return x;
                    })
                    .Where(x => null != x.Events && x.Events.Any())
                    .ToList();
            }

            if (!(request.CreateDateTo is null))
            {
                request.CreateDateTo = request.CreateDateTo.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                workOrders = workOrders.Select(x =>
                    {
                        x.Events = x.Events?.Where(y => y.TransactionDate <= request.CreateDateTo.Value).ToList();
                        return x;
                    })
                    .Where(x => null != x.Events && x.Events.Any())
                    .ToList();
            }

            if (request.StatisticReportGranularityType == StatisticReportGranularityType.SubjurisdictionStatistics)
            {
                var subjurisdictionCodes = request.Subjurisdictions.Select(x => x.SubjurisdictionCode).ToList();
                workOrders = workOrders
                    .Select(x =>
                        {
                            x.Events = x.Events?.Select(y =>
                                {
                                    y.EventTotals = y.EventTotals.Where(z => subjurisdictionCodes.Contains(z.SubjurisdictionCode)).ToList();
                                    return y;
                                })
                                .Where(y => y.EventTotals.Any())
                                .ToList();
                            return x;
                        }
                    )
                    .Where(x => null != x.Events && x.Events.Any())
                    .ToList();
            }

            workOrders = workOrders.Where(x => !(x.LetterTemplate is null)).ToList();

            if (request.StatisticReportTypeGranularity == StatisticReportTypeGranularity.SpecificReportTypes && request.LetterTemplates?.Any() == true)
            {
                var letterTemplateControlNumbers = request.LetterTemplates.Select(y => y.ControlNumber);
                workOrders = workOrders.Where(x => x.LetterTemplate.In(letterTemplateControlNumbers)).ToList();
            }

            return workOrders;
        }

        protected override IList<RavenWorkOrder> Handle(Request request)
        {
            return Get(request.StatisticRequest, request.SelectedJurisdictions).ToList();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<RavenWorkOrder>>
        {
            public Request(StatisticRequest statisticRequest, IEnumerable<Jurisdiction> selectedJurisdictions)
            {
                StatisticRequest = statisticRequest;
                SelectedJurisdictions = selectedJurisdictions;
            }

            public StatisticRequest StatisticRequest { get; }
            public IEnumerable<Jurisdiction> SelectedJurisdictions { get; }
        }
    }
}