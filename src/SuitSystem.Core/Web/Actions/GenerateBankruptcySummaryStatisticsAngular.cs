using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateBankruptcySummaryStatisticsAngular : RequestHandler<GenerateBankruptcySummaryStatisticsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateBankruptcySummaryStatisticsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(StatisticRequestComponentModel statisticRequestModel)
        {
            statisticRequestModel.IncludeDetails = false;
            return _mediator.Send(new GenerateBankruptcyStatistics.Request(statisticRequestModel, StatisticReportSystemGranularityType.BankruptcySummary)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            if (!request.Model.IsValidRequestComponent(out var componentAlert))
            {
                return componentAlert;
            }
            return Generate(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(StatisticRequestComponentModel statisticRequestModel)
            {
                Model = statisticRequestModel;
            }

            [TsNotNull, NotNull]
            public StatisticRequestComponentModel Model { get; }
        }
    }
}