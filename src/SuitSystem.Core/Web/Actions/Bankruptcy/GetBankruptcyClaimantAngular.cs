using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyClaimantAngular : RequestHandler<GetBankruptcyClaimantAngular.Request, BankruptcyClaimantAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyClaimantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyClaimantAngularModel Edit(Claimant claimant)
        {
            return _mediator.Send(new ConvertToBankruptcyClaimantAngularModel.Request(claimant)).Result;
        }

        protected override BankruptcyClaimantAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyClaimantAngularModel
                {
                    Alert = alert
                };
            }

            var claimant = _mediator.GetClaimant(request.ClaimantId); // checked

            return Edit(claimant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyClaimantAngularModel>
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