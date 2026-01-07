using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetStatisticsReportDownloadFileName : RequestHandler<GetStatisticsReportDownloadFileName.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetStatisticsReportDownloadFileName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Get(StatisticRequestComponentModel statisticRequestModel, StatisticReportSystemGranularityType systemGranularityType, StatisticRequest statisticRequest)
        {
            var downloadNamePrefix = statisticRequestModel.Jurisdiction.SelectedValues.Count == 1 ? statisticRequest.Jurisdiction.JurisdictionCode : "All Jurisdictions";
            var downloadName = downloadNamePrefix
                               + " "
                               + statisticRequest.StatisticReportGranularityType.Description
                               + " "
                               + systemGranularityType.Description
                               + (statisticRequestModel.IncludeHistory ? " with History" : "")
                               + " Statistics generated "
                               + $"{_mediator.CurrentDateTime():yyyyMMdd.HHmm}"
                               + ".csv";

            return downloadName;
        }

        protected override string Handle(Request request)
        {
            return Get(request.Model, request.GranularityType, request.StatisticRequest);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(StatisticRequestComponentModel model, StatisticReportSystemGranularityType granularityType, StatisticRequest statisticRequest)
            {
                Model = model;
                GranularityType = granularityType;
                StatisticRequest = statisticRequest;
            }

            public StatisticRequestComponentModel Model { get; }
            public StatisticReportSystemGranularityType GranularityType { get; }
            public StatisticRequest StatisticRequest { get; }
        }
    }
}