using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.LastActions;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class UpdateCaseFilingInfoAsync : RequestHandler<UpdateCaseFilingInfoAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public UpdateCaseFilingInfoAsync(IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification<ResultType> UpdateCase(int caseId, string causeNumber, DateTime? fileDate, string filingCountyKey, int stateCourtId, string courtTypeKey)
		{
			var @case = caseId == 0 ? null : _mediator.GetSuitCase(caseId);
			if (@case is null)
			{
				return new Notification<ResultType>
                {
					Item = ResultType.Processed
				};
			}

            @case.FilingCounty = _mediator.GetCounty(filingCountyKey);
			@case.CauseNumber = causeNumber is null || causeNumber.Trim().Length == 0 ? null : causeNumber.Trim();
			@case.FileDate = fileDate;
			@case.FilingCourt = stateCourtId > 0 ? _mediator.GetStateCourt(stateCourtId) : null;
			@case.FilingCourtType = CourtType.GetFor(courtTypeKey);
			var alert = _mediator.SaveToSqlServer(@case);
			return new Notification<ResultType>(alert.ToNotification())
			{
				Item = alert.IsError() ? ResultType.Error : ResultType.Processed
			};
		}

		protected override Notification<ResultType> Handle(Request request)
		{
			return UpdateCase(request.CaseId, request.CauseNumber, request.FileDate, request.FilingCountyKey, request.StateCourtId, request.CourtTypeKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.UpdateCauseListCaseAsync;
            public int CaseId { get; }
            public string CauseNumber { get; }
            public DateTime? FileDate { get; }
            public string FilingCountyKey { get; }
            public int StateCourtId { get; }
            public string CourtTypeKey { get; }

            public Request(int caseId, string causeNumber, DateTime? fileDate, string filingCountyKey, int stateCourtId, string courtTypeKey)
            {
                CaseId = caseId;
                CauseNumber = causeNumber;
                FileDate = fileDate;
                FilingCountyKey = filingCountyKey;
                StateCourtId = stateCourtId;
                CourtTypeKey = courtTypeKey;
            }
        }
    }
}