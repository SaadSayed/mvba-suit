using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.Accumail;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupDashboardAngular : RequestHandler<SetupDashboardAngular.Request, DashboardModel>
    {
        private readonly IAccumailService _accumailService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupDashboardAngular(
            IAccumailService accumailService,
            IMediator mediator)
        {
            _accumailService = accumailService;
            _mediator = mediator;
        }

        private DashboardModel Get()
        {
            Alert alert = Alert.Empty();
            string accumailExpirationDate;
            try
            {
                accumailExpirationDate = _accumailService.GetExpirationDate()?.ToString("D");
            }
            catch (ApplicationException accumailException)
            {
                accumailExpirationDate = "(date unavailable at this time)";
                alert = Alert.Failure(accumailException.Message, 500);
            }

            return new DashboardModel
            {
                Alert = alert,
                AccumailExpirationDate = accumailExpirationDate,
                CanEFile = _mediator.Send(new GetSystemSettings.Request()).Result.EFilingIsEnabled
            };
        }

        protected override DashboardModel Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DashboardModel>
        {
        }
    }
}