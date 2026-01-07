using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetCourtAllowsFilingIntoNonIndexedCase : RequestHandler<GetCourtAllowsFilingIntoNonIndexedCase.Request, Tuple<bool, Notification>>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCourtAllowsFilingIntoNonIndexedCase(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Tuple<bool, Notification>>
		{
			public Request(string courtCode)
			{
				CourtCode = courtCode;
			}

			public string CourtCode { get; }
		}

		protected override Tuple<bool, Notification> Handle(Request request)
		{
			var courts = _mediator.GetEFileTexasCourtList();
			if (!courts.Item2.IsValid)
				return new Tuple<bool, Notification>(false, courts.Item2);
			var courtInfo = courts.Item1.Where(x => x.Code == request.CourtCode).ToArray();
			if (!courtInfo.Any())
				return new Tuple<bool, Notification>(false, Notification.ErrorFor("Unable to determine if we can file into non-indexed cases in " + courtInfo));
			return new Tuple<bool, Notification>(courtInfo.Single().AllowFilingIntoNonIndexedCase, Notification.Empty);
		}
	}
}