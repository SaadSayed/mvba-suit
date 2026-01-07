using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeactivateBankruptcyPropertyAccountAngular : RequestHandler<DeactivateBankruptcyPropertyAccountAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeactivateBankruptcyPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Deactivate(BankruptcyPropertyAccount bankruptcyPropertyAccount)
        {
            if (bankruptcyPropertyAccount.Inactive)
            {
                return Alert.Failure("Bankruptcy Property Account has already been deactivated");
            }

            bankruptcyPropertyAccount.Inactive = true;
            var notification = _mediator.SaveToSqlServer(bankruptcyPropertyAccount);

            return notification.BuildAlert<BankruptcyPropertyAccount>(Operation.Deactivate);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(request.Id); // checked

            return Deactivate(bankruptcyPropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string Id { get; set; } = "";
        }
    }
}