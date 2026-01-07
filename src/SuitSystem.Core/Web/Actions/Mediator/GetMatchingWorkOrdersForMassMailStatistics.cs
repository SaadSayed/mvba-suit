using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetMatchingWorkOrdersForMassMailStatistics : RequestHandler<GetMatchingWorkOrdersForMassMailStatistics.Request, IEnumerable<RavenWorkOrder>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetMatchingWorkOrdersForMassMailStatistics(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private IEnumerable<RavenWorkOrder> Get(MassMailingStatisticsRequestComponentModel massMailingStatisticsRequestModel)
        {
            IEnumerable<RavenWorkOrder> workOrders;
            var jurisdictionCodes = ConvertRequestJurisdictionIdsToJurisdictionCodes(massMailingStatisticsRequestModel.JurisdictionIds);
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var ravenQuery = session.Query<RavenWorkOrder, SummaryReportWorkOrderDetailsIndex>()
                    .Where(x => x.JurisdictionCode.In(jurisdictionCodes));
                workOrders = session.GetAllFrom(ravenQuery)
                    .ToList();
            }

            if (!(massMailingStatisticsRequestModel.LetterDateFrom is null))
            {
                var letterDateFrom = massMailingStatisticsRequestModel.LetterDateFrom.GetDate(); // checked
                workOrders = workOrders.Where(x => x.LetterDate >= letterDateFrom);
            }

            if (!(massMailingStatisticsRequestModel.LetterDateTo is null))
            {
                var letterDateTo = massMailingStatisticsRequestModel.LetterDateTo.GetDate(); // checked
                workOrders = workOrders.Where(x => x.LetterDate <= letterDateTo);
            }

            if (!(massMailingStatisticsRequestModel.TransactionDateFrom is null))
            {
                var transactionDateFrom = massMailingStatisticsRequestModel.TransactionDateFrom.GetDate(); // checked
                workOrders = workOrders
                    .Select(x =>
                    {
                        x.Events = x.Events?.Where(y => y.TransactionDate >= transactionDateFrom).ToList();
                        return x;
                    })
                    .Where(x => null != x.Events && x.Events.Any());
            }

            if (!(massMailingStatisticsRequestModel.TransactionDateTo is null))
            {
                var transactionDateTo = massMailingStatisticsRequestModel.TransactionDateTo.GetDate(); // checked
                workOrders = workOrders
                    .Select(x =>
                    {
                        x.Events = x.Events?.Where(y => y.TransactionDate <= transactionDateTo).ToList();
                        return x;
                    })
                    .Where(x => null != x.Events && x.Events.Any());
            }

            if (massMailingStatisticsRequestModel.ReportType != "jurisdiction")
            {
                var subjurisdictionCodes = ConvertRequestSubjurisdictionIdsToSubjurisdictionCodes(massMailingStatisticsRequestModel.SubjurisdictionIds);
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
                    .Where(x => null != x.Events && x.Events.Any());
            }

            if (!(massMailingStatisticsRequestModel.RequesterId is null))
            {
                if (int.TryParse(massMailingStatisticsRequestModel.RequesterId, out var intId))
                {
                    var requesterAliases = _mediator.Send(new GetUserAliases.Request(intId)).Result;
                    workOrders = workOrders.Where(x => requesterAliases.Contains(x.RequestingUserLoginName));
                }
            }

            if (!(massMailingStatisticsRequestModel.OperatorId is null))
            {
                if (int.TryParse(massMailingStatisticsRequestModel.OperatorId, out var intId))
                {
                    var operatorAliases = _mediator.Send(new GetUserAliases.Request(intId)).Result;
                    workOrders = workOrders.Select(x =>
                        {
                            x.Events = x.Events?.Where(y => operatorAliases.Contains(y.AlteringUserLoginName)).ToList();
                            return x;
                        })
                        .Where(x => null != x.Events && x.Events.Any());
                }
            }

            if (!(massMailingStatisticsRequestModel.LetterTemplate is null))
            {
                workOrders = workOrders.Where(x => x.LetterTemplate == massMailingStatisticsRequestModel.LetterTemplate);
            }

            return workOrders;
        }

        private IList<string> ConvertRequestJurisdictionIdsToJurisdictionCodes(IList<string> jurisdictionIds)
        {
            var jurisdictions = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().ToDictionary(x => x.Id.ToString());
            return jurisdictionIds.Select(x => jurisdictions[x].Key).ToList(); // checked
        }

        private IList<string> ConvertRequestSubjurisdictionIdsToSubjurisdictionCodes(IList<string> subjurisdictionIds)
        {
            var subjurisdictions = _mediator.GetAllSubjurisdictions(x => x.ContractSortName).ToDictionary(x => x.Id.ToString());
            return subjurisdictionIds.Select(x => subjurisdictions[x].Key).ToList(); // checked
        }

        protected override IEnumerable<RavenWorkOrder> Handle(Request request)
        {
            return Get(request.MassMailingStatisticsRequestModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<RavenWorkOrder>>
        {
            public Request(MassMailingStatisticsRequestComponentModel massMailingStatisticsRequestModel)
            {
                MassMailingStatisticsRequestModel = massMailingStatisticsRequestModel;
            }

            public MassMailingStatisticsRequestComponentModel MassMailingStatisticsRequestModel { get; }
        }
    }
}