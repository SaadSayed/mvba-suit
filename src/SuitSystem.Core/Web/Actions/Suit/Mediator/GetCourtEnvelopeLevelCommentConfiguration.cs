using System;
using System.Linq;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    public sealed class GetCourtEnvelopeLevelCommentConfiguration : RequestHandler<GetCourtEnvelopeLevelCommentConfiguration.Request, Tuple<OptionalRequiredNotAllowed, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCourtEnvelopeLevelCommentConfiguration(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Tuple<OptionalRequiredNotAllowed, Notification> Handle(Request request)
        {
            var courts = _mediator.GetEFileTexasCourtList();
            if (!courts.Item2.IsValid)
                return new Tuple<OptionalRequiredNotAllowed, Notification>(null, courts.Item2);
            var courtInfo = courts.Item1.Where(x => x.Code == request.CourtCode).ToArray();
            if (!courtInfo.Any())
                return new Tuple<OptionalRequiredNotAllowed, Notification>(null, Notification.ErrorFor("Unable to determine court level comment configuration in " + courtInfo));
            return new Tuple<OptionalRequiredNotAllowed, Notification>(courtInfo.Single().EnvelopeLevelCommentConfiguration, Notification.Empty);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<OptionalRequiredNotAllowed, Notification>>
        {
            public Request(string courtCode)
            {
                CourtCode = courtCode;
            }

            public string CourtCode { get; }
        }
    }
}