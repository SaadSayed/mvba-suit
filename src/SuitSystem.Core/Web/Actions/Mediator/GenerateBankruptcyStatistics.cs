using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateBankruptcyStatistics : RequestHandler<GenerateBankruptcyStatistics.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateBankruptcyStatistics(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(StatisticRequestComponentModel statisticRequestModel, StatisticReportSystemGranularityType statisticReportSystemGranularityType)
        {
            var statisticRequest = _mediator.Send(new ConvertToStatisticRequest.Request(statisticRequestModel)).Result;
            if (!(statisticRequest.EventDateFrom is null) && !(statisticRequest.EventDateTo is null) && statisticRequest.EventDateTo < statisticRequest.EventDateFrom)
            {
                return Alert.Failure("Event Date range is invalid.");
            }

            if (!(statisticRequest.CreateDateFrom is null) && !(statisticRequest.CreateDateTo is null) && statisticRequest.CreateDateTo < statisticRequest.CreateDateFrom)
            {
                return Alert.Failure("Create Date range is invalid.");
            }

            var downloadFileName = _mediator.Send(new GetStatisticsReportDownloadFileName.Request(statisticRequestModel, statisticReportSystemGranularityType, statisticRequest)).Result;
            var selectedJurisdictions = _mediator.Send(new GetSelectedJurisdictions.Request(statisticRequestModel.Jurisdiction.SelectedValues.Select(x => x.Key))).Result;

            var tempFilePath = _mediator.Send(new GenerateBankruptcyStatisticReport.Request(statisticRequest, statisticReportSystemGranularityType, selectedJurisdictions)).Result;
            return _mediator.Send(new CreateStatisticsReportFile.Request(tempFilePath, downloadFileName)).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Generate(request.Model, request.GranularityType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(StatisticRequestComponentModel model, StatisticReportSystemGranularityType granularityType)
            {
                Model = model;
                GranularityType = granularityType;
            }

            public StatisticRequestComponentModel Model { get; }
            public StatisticReportSystemGranularityType GranularityType { get; }
        }
    }
}