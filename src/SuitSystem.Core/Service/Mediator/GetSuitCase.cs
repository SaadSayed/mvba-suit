using System;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitCase : RequestHandler<GetSuitCase.Request, Tuple<EFileTexasCase, Notification>>
    {
        private static readonly ILog eFileActivityLogger = LogManager.GetLogger(ChatEFileActivityAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCase(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Tuple<EFileTexasCase, Notification> Handle(Request request)
        {
            var @case = request.Case;
            var triedToChangeTrackingId = false;
            string caseListCourtCode;
            var trackingIdBefore = @case.CaseTrackingId;
            {
                var lookupResult = _mediator.LookupCaseInEFileTexas(@case); // updates case tracking id, participant guids
                if (string.IsNullOrEmpty(@case.CaseTrackingId) && !lookupResult.Item2.IsValid)
                {
                    return lookupResult;
                }

                if (string.IsNullOrEmpty(trackingIdBefore))
                {
                    triedToChangeTrackingId = true;
                }

                caseListCourtCode = lookupResult.Item1?.CourtCode;
            }
            if (!string.IsNullOrEmpty(@case.CaseTrackingId))
            {
                var result = _mediator.Send(new TryGetCaseFromEFileTexas.Request(@case, @case.CaseTrackingId)).Result;
                if (!triedToChangeTrackingId)
                {
                    @case.CaseTrackingId = null;
                    var lookupResult = _mediator.LookupCaseInEFileTexas(@case); // updates case tracking id, participant guids
                    if (!lookupResult.Item2.IsValid)
                    {
                        return lookupResult;
                    }

                    result = _mediator.Send(new TryGetCaseFromEFileTexas.Request(@case, @case.CaseTrackingId)).Result;
                    if (!(result.Item1 is null))
                    {
                        LookupCaseInEfileTexas.UpdateParticipantGuids(@case, result.Item1);
                    }
                }

                if (!(result.Item1 is null) && !string.IsNullOrEmpty(caseListCourtCode))
                {
                    var caseDetailCourtCode = result.Item1.CourtCode;
                    if (!string.IsNullOrEmpty(caseDetailCourtCode) && caseDetailCourtCode != caseListCourtCode)
                    {
                        eFileActivityLogger.Error("For case " + @case.ControlNumber + ", GetCaseList returned " + caseListCourtCode + " but GetCase returned " + caseDetailCourtCode +" will use "+caseListCourtCode);
                        result.Item1.CourtCode = caseListCourtCode;
                    }
                }

                return result;
            }

            if (@case.FilingCourt is null)
            {
                return new Tuple<EFileTexasCase, Notification>(null, Notification.WarningFor("Case not found in the eFiling system. If you are certain the cause number is correct, you may continue."));
            }

            var allowFilingIntoNonIndexedCase = _mediator.GetCourtAllowsFilingIntoNonIndexedCase(@case.FilingCourt.EFileTexasCourt(@case.FilingCounty)?.Code);
            if (!allowFilingIntoNonIndexedCase.Item2.IsValid)
            {
                return new Tuple<EFileTexasCase, Notification>(null, allowFilingIntoNonIndexedCase.Item2);
            }

            if (allowFilingIntoNonIndexedCase.Item1)
            {
                return new Tuple<EFileTexasCase, Notification>(null, Notification.WarningFor("Case not found in the eFiling system. If you are certain the cause number is correct, you may continue."));
            }

            return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor("Case not found in the eFiling system. Verify the cause number is entered correctly before contacting an administrator for assistance with this filing."));
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<EFileTexasCase, Notification>>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}