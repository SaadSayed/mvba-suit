using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ChangeBankruptcyClaimantIsActive : RequestHandler<ChangeBankruptcyClaimantIsActive.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ChangeBankruptcyClaimantIsActive(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(Claimant claimant, bool requestIsActive)
        {
            claimant.Inactive = !requestIsActive;

            var result = _mediator.SaveToSqlServer(claimant);
            if (!result.IsSuccess())
            {
                return result;
            }

            return Alert.Success("Bankruptcy Claimant was "+(requestIsActive ? "reactivated" : "deactivated") +".");
        }
        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var claimant = _mediator.GetClaimant(request.Id); // checked
            if (request.IsActive && !claimant.Inactive)
            {
                return Alert.Failure("Bankruptcy Claimant is already active.");
            }

            if (!request.IsActive && claimant.Inactive)
            {
                return Alert.Failure("Bankruptcy Claimant is already inactive.");
            }

            var result = Update(claimant, request.IsActive);

            return result;
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Claimant))]
            public string Id { get; set; } = "";
            public bool IsActive { get; set; }
        }
    }
}