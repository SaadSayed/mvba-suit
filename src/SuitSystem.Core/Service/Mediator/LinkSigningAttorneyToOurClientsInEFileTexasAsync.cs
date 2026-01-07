using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.LastActions;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
	public sealed class LinkSigningAttorneyToOurClientsInEFileTexasAsync : RequestHandler<LinkSigningAttorneyToOurClientsInEFileTexasAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public LinkSigningAttorneyToOurClientsInEFileTexasAsync(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.LinkSigningAttorneyToOurClientsInEFileTexasAsync;
            public int CaseId { get; }

			public Request(int caseId)
			{
				CaseId = caseId;
			}
		}

		protected override Notification<ResultType> Handle(Request request)
		{
			var @case = _mediator.GetSuitCase(request.CaseId);
			var result = _mediator.Send(new SuitSystem.Core.Service.eFileTexas.LinkSigningAttorneyToOurClientsInEFileTexas.Request(@case)).Result;
			if (result.IsValid)
			{
				return new Notification<ResultType>
				{
					Item = ResultType.Processed
				};
			}
			return new Notification<ResultType>(result){Item = ResultType.DelayProcessing};
		}
	}
}