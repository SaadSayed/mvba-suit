using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class CanSubmitFiling : RequestHandler<CanSubmitFiling.Request, Tuple<bool, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CanSubmitFiling(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<bool, Notification> Check(Case @case)
        {
            var notification = _mediator.Send(new GetIsIntegratedCourt.Request(@case)).Result;
            if (!notification.Item2.IsValid)
            {
                return notification;
            }

            var isIntegratedCourt = notification.Item1;

            if (@case.CaseTrackingId is null)
            {
                // updates case tracking id
                _mediator.LookupCaseInEFileTexas(@case);
            }

            var isInitialFiling = @case.IsInitialFiling;

            var hasPendingFilings = @case.EFileTexasCaseFilingEnvelopes.Any(x => x.Status == EFileTexasEnvelopeStatus.Queued || (x.Status == EFileTexasEnvelopeStatus.Submitted && x.EFileTexasDocumentFilings.Any(y => y.DateCompleted is null && x.DateCancelled is null)));

            var result = Check(isInitialFiling, !(@case.CaseTrackingId is null), hasPendingFilings, isIntegratedCourt);
            return new Tuple<bool, Notification>(result, Notification.Empty);
        }

        public static bool Check(bool isInitialFiling, bool caseFoundInEFileTexas, bool hasPendingFilings, bool isIntegratedCourt)
        {
            if (isInitialFiling)
            {
                return !hasPendingFilings;
            }

            // is subsequent filing
            if (caseFoundInEFileTexas)
            {
                return true;
            }

            if (isIntegratedCourt)
            {
                return false;
            }

            return !hasPendingFilings;
        }

        protected override Tuple<bool, Notification> Handle(Request request)
        {
            return Check(request.Case);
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