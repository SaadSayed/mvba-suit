using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteSelectedBankruptcyClaimantsReact : RequestHandler<DeleteSelectedBankruptcyClaimantsReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSelectedBankruptcyClaimantsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(IList<string> claimantIds)
        {
            foreach (var id in claimantIds)
            {
                var alert = _mediator.Send(new DeleteBankruptcyClaimantByIdReact.Request(id)).Result;
                if (!alert.IsSuccess())
                {
                    return alert;
                }
            }
            return Alert.Empty().BuildAlert<Claimant>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return Delete(request.ClaimantIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface]
        [TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Claimant))]
            public IList<string> ClaimantIds { get; } = new List<string>();
        }
    }
}