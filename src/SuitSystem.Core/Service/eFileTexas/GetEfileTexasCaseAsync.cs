using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class GetEfileTexasCaseAsync : RequestHandler<GetEfileTexasCaseAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEfileTexasCaseAsync(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            var mostRecentCaseIdRequestedByThisUser = _mediator.Send(new TryGetEntryFromSession.Request(nameof(GetEfileTexasCaseAsync), request.UserLoginName)).Result;
            if ((_mediator.CurrentDateTime() - request.RequestTime).TotalMinutes > 5 ||
                !(mostRecentCaseIdRequestedByThisUser is null) && request.CaseId != Convert.ToInt32(mostRecentCaseIdRequestedByThisUser))
            {
                if (!EnvironmentExtensions.IsProgrammerBox())
                {
                    return new Notification<ResultType> { Item = ResultType.Processed };
                }
            }

            var @case = _mediator.GetSuitCase(request.CaseId);

            _mediator.GetCaseFromEFileTexas(@case);
            return new Notification<ResultType> { Item = ResultType.Processed };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.GetEFileTexasCaseAsync;
            public Request(int caseId, string causeNumber, DateTime requestTime, string userLoginName)
            {
                CaseId = caseId;
                CauseNumber = causeNumber;
                RequestTime = requestTime;
                UserLoginName = userLoginName;
            }

            public int CaseId { get; }
            /// <summary>
            /// This property exists so we can tell whether the case has a control number from the log files BUGZ 100877
            /// </summary>
            public string CauseNumber { get; }
            public DateTime RequestTime { get; }
            public string UserLoginName { get; }
        }
    }
}