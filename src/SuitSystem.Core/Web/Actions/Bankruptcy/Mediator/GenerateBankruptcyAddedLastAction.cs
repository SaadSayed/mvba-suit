using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Events;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateBankruptcyAddedLastAction : RequestHandler<GenerateBankruptcyAddedLastAction.Request, Notification>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateBankruptcyAddedLastAction(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Notification Generate(BankruptcyTract bankruptcyTract)
        {
            var user = _mediator.CurrentUser();
            var dateTime = _mediator.CurrentDateTime();
            var bankruptcyCaseEvent = IoCUtility.GetInstance<BankruptcyTractAddedEvent>().Execute(bankruptcyTract, user, dateTime);
            var lastActionUpdates = _mediator.Send(new ConvertBankruptcyTractEventToBankruptcyLastAction.Request(bankruptcyTract, bankruptcyCaseEvent)).Result;
            return _mediator.Send(new QueueBankruptcyLastActionUpdate.Request(user.LoginName, lastActionUpdates)).Result;
        }

        protected override Notification Handle(Request request)
        {
            return Generate(request.BankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(BankruptcyTract bankruptcyTract)
            {
                BankruptcyTract = bankruptcyTract;
            }

            public BankruptcyTract BankruptcyTract { get; }
        }
    }
}