using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyClaimantByIdReact : RequestHandler<DeleteBankruptcyClaimantByIdReact.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyClaimantByIdReact(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private Alert Delete(Claimant claimant)
        {
            if (claimant.BankruptcyClaims.Any())
            {
                return Alert.Failure("Cannot delete the Claimant as there are Claims are associated with this Claimant.");
            }

            var @case = claimant.BankruptcyCase;
            var notification = _saveService.Delete<Claimant>(claimant.Id);
            if (notification.IsSuccess())
            {
                @case.Claimants.Remove(claimant);
                _mediator.SaveToSqlServer(@case);
            }

            return notification.BuildAlert<Claimant>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var claimant = _mediator.GetClaimant(request.ClaimantId); // checked

            return Delete(claimant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string claimantId)
            {
                ClaimantId = claimantId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(Claimant))]
            public string ClaimantId { get; }
        }
    }
}