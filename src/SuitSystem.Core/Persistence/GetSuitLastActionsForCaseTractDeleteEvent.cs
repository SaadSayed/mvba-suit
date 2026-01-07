using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class GetSuitLastActionsForCaseTractDeleteEvent : RequestHandler<GetSuitLastActionsForCaseTractDeleteEvent.Request, List<SuitLastAction>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitLastActionsForCaseTractDeleteEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public List<SuitLastAction> Get(IEnumerable<Tract> tracts, User user, DateTime currentDate, string @event)
        {
            return tracts.Where(x => !x.Inactive)
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .Where(x => !(x.EnterprisePropertyAccountId is null))
                .Select(tractPropertyAccount => _mediator.Send(new GetSuitLastActionForCaseTractPropertyAccountDeleteEvent.Request(tractPropertyAccount, user, currentDate, @event)).Result)
                .ToList();
        }

        protected override List<SuitLastAction> Handle(Request request)
        {
            return Get(request.Tracts, request.User, request.CurrentDate, request.Event);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<SuitLastAction>>
        {
            public Request(IEnumerable<Tract> tracts, User user, DateTime currentDate, string @event)
            {
                Tracts = tracts;
                User = user;
                CurrentDate = currentDate;
                Event = @event;
            }

            public IEnumerable<Tract> Tracts { get; }
            public User User { get; }
            public DateTime CurrentDate { get; }
            public string Event { get; }
        }
    }
}