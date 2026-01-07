using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.eFileTexas;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class IsEFilingEnabled : RequestHandler<IsEFilingEnabled.Request, Tuple<bool, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public IsEFilingEnabled(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<bool, Notification> Get(Case @case)
        {
            var county = @case.FilingCounty;
            if (county is null)
            {
                return new Tuple<bool, Notification>(false, Notification.Empty);
            }

            if (!county.EFilingLinkEnabled)
            {
                return new Tuple<bool, Notification>(false, Notification.Empty);
            }

            if (!county.EFilingEnabled)
            {
                return new Tuple<bool, Notification>(false, Notification.Empty);
            }

            if (@case.IsInitialFiling && !string.IsNullOrEmpty(county.EFileTexasCourt.Code))
            {
                var notification = _mediator.Send(new IsEfilingEnabledByCourt.Request(county.EFileTexasCourt.Code)).Result;
                return new Tuple<bool, Notification>(county.EFilingEnabled && notification.Item2.IsValid, notification.Item2);
            }

            var stateCourt = @case.FilingCourt;
            var courtCode = stateCourt?.EFileTexasCourt(county)?.Code;
            if (!string.IsNullOrEmpty(courtCode))
            {
                var notification = _mediator.Send(new IsEfilingEnabledByCourt.Request(courtCode)).Result;
                return new Tuple<bool, Notification>(county.EFilingEnabled && notification.Item2.IsValid, notification.Item2);
            }

            return new Tuple<bool, Notification>(county.EFilingEnabled, Notification.Empty);
        }

        protected override Tuple<bool, Notification> Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<bool, Notification>>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}