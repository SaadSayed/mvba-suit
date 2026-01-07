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
    public sealed class ReactivateBankruptcyClaimantAngular : RequestHandler<ReactivateBankruptcyClaimantAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReactivateBankruptcyClaimantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reactivate(Claimant claimant)
        {
            if (!claimant.Inactive)
            {
                return Alert.Failure("Claimant is already active");
            }

            claimant.Inactive = false;
            var notification = _mediator.SaveToSqlServer(claimant);
            var alert = notification.BuildAlert<Claimant>(Operation.Reactivate);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var claimant = _mediator.GetClaimant(request.Id); // checked

            return Reactivate(claimant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Claimant))]
            public string Id { get; set; } = "";
        }
    }
}