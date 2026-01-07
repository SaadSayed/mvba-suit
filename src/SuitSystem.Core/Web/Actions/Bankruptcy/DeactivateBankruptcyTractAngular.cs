using System.Linq;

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
    public sealed class DeactivateBankruptcyTractAngular : RequestHandler<DeactivateBankruptcyTractAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeactivateBankruptcyTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Deactivate(BankruptcyTract bankruptcyTract)
        {
            if (bankruptcyTract.Inactive)
            {
                return Alert.Failure("Bankruptcy Tract has already been deactivated");
            }

            bankruptcyTract.Inactive = true;
            var bankruptcyCase = bankruptcyTract.BankruptcyCase;
            var tractsForCase = bankruptcyCase.BankruptcyTracts.ToList();
            tractsForCase.NormalizeDisplayOrderNumbers();
            var notification = _mediator.SaveToSqlServer(bankruptcyTract);
            return notification.BuildAlert<BankruptcyTract>(Operation.Deactivate);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.Id); // checked

            return Deactivate(bankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public string Id { get; set; } = "";
        }
    }
}