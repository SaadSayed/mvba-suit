using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DisplayStatisticsSummaryAngular : RequestHandler<DisplayStatisticsSummaryAngular.Request, StatisticResponseModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DisplayStatisticsSummaryAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private StatisticResponseModel Display(StatisticRequestComponentModel statisticRequestModel)
        {
            statisticRequestModel.IncludeDetails = false;
            return _mediator.Send(new GetStatisticsForDisplay.Request(statisticRequestModel)).Result;
        }

        protected override StatisticResponseModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new StatisticResponseModel
                {
                    Alert = alert
                };
            }

            if (!request.Model.IsValidRequestComponent(out var componentAlert))
            {
                return new StatisticResponseModel
                {
                    Alert = componentAlert
                };
            }
            return Display(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<StatisticResponseModel>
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