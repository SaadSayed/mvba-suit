using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetIsIntegratedCourt : RequestHandler<GetIsIntegratedCourt.Request, Tuple<bool, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetIsIntegratedCourt(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<bool, Notification> Get(Case @case)
        {
            var isInitialFiling = @case.IsInitialFiling;
            bool isIntegratedCourt;
            if (@case.FilingCounty?.EFilingEnabled == false)
            {
                return new Tuple<bool, Notification>(false, Notification.WarningFor("Efiling is not enabled for this County."));
            }

            if (isInitialFiling && !(@case.FilingCounty is null))
            {
                var allowFilingIntoNonIndexedCase = _mediator.GetCourtAllowsFilingIntoNonIndexedCase(@case.FilingCounty.EFileTexasCourt.Code);
                if (!allowFilingIntoNonIndexedCase.Item2.IsValid)
                {
                    return new Tuple<bool, Notification>(false, allowFilingIntoNonIndexedCase.Item2);
                }

                isIntegratedCourt = !allowFilingIntoNonIndexedCase.Item1;
            }
            else if (!isInitialFiling && !(@case.FilingCourt is null))
            {
                var allowFilingIntoNonIndexedCase = _mediator.GetCourtAllowsFilingIntoNonIndexedCase(@case.FilingCourt.EFileTexasCourt(@case.FilingCounty)?.Code);
                if (!allowFilingIntoNonIndexedCase.Item2.IsValid)
                {
                    return new Tuple<bool, Notification>(false, allowFilingIntoNonIndexedCase.Item2);
                }

                isIntegratedCourt = !allowFilingIntoNonIndexedCase.Item1;
            }
            else
            {
                return new Tuple<bool, Notification>(false, Notification.WarningFor("Please set the Filing County and/or Filing Court for this Case."));
            }

            return new Tuple<bool, Notification>(isIntegratedCourt, Notification.Empty);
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