using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class SendBankruptcyLastActionsReact : RequestHandler<SendBankruptcyLastActionsReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SendBankruptcyLastActionsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Send(BankruptcyCase bankruptcyCase)
        {
            if (bankruptcyCase.Status == BankruptcyStatusType.Closed || bankruptcyCase.Status == BankruptcyStatusType.Discharged)
            {
                return Alert.Warning("Last actions cannot be sent for bankruptcies that are closed or discharged", 422);
            }

            var lastActions = _mediator.Send(new ConvertBankruptcyCaseEventToBankruptcyLastAction.Request(bankruptcyCase, null)).Result;
            var user = _mediator.CurrentUser();
            _mediator.Send(new QueueBankruptcyLastActionUpdate.Request(user.LoginName, lastActions)).Wait();
            return Alert.Success("Successfully sent last action");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked
            return Send(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; }
        }
    }
}