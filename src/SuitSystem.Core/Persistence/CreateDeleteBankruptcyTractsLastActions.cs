using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class CreateDeleteBankruptcyTractsLastActions : RequestHandler<CreateDeleteBankruptcyTractsLastActions.Request, List<BankruptcyLastAction>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateDeleteBankruptcyTractsLastActions(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public List<BankruptcyLastAction> Delete(IEnumerable<BankruptcyTract> bankruptcyTracts, User user, DateTime currentDate, string @event)
        {
            return bankruptcyTracts.Where(x => !x.Inactive)
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Where(x => !(x.EnterprisePropertyAccountId is null))
                .Select(bankruptcyPropertyAccount => _mediator.Send(new CreateDeleteBankruptcyPropertyAccountLastAction.Request(bankruptcyPropertyAccount, user, currentDate, @event)).Result)
                .ToList();
        }

        protected override List<BankruptcyLastAction> Handle(Request request)
        {
            return Delete(request.BankruptcyTracts, request.User, request.CurrentDate, request.Event);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<BankruptcyLastAction>>
        {
            public Request(IEnumerable<BankruptcyTract> bankruptcyTracts, User user, DateTime currentDate, string @event)
            {
                BankruptcyTracts = bankruptcyTracts;
                User = user;
                CurrentDate = currentDate;
                Event = @event;
            }

            public IEnumerable<BankruptcyTract> BankruptcyTracts { get; }
            public User User { get; }
            public DateTime CurrentDate { get; }
            public string Event { get; }
        }
    }
}