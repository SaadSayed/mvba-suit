using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetSumOfAllRecentClaimsForReact : RequestHandler<GetSumOfAllRecentClaimsForReact.Request, TotalAmountClaimedReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSumOfAllRecentClaimsForReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TotalAmountClaimedReactModel Get(IList<BankruptcyClaim> bankruptcyClaims)
        {
            if (!bankruptcyClaims.Any())
            {
                return new TotalAmountClaimedReactModel();
            }

            var proofOfClaims = new List<BankruptcyClaim>();
            var adminExpenseClaims = new List<BankruptcyClaim>();
            foreach (var claimant in bankruptcyClaims.Select(x => x.Claimant).Distinct())
            {
                proofOfClaims.AddRange(_mediator.Send(new GetRecentClaims.Request(claimant.BankruptcyClaims, DocumentType.ProofOfClaim)).Result);
                adminExpenseClaims.AddRange(_mediator.Send(new GetRecentClaims.Request(claimant.BankruptcyClaims, DocumentType.AdminExpenseClaim)).Result);
            }

            return new TotalAmountClaimedReactModel
            {
                TotalAmountClaimed = (proofOfClaims.Sum(x => x.TotalDue) + adminExpenseClaims.Sum(x => x.TotalDue)).ToString(),
                HasEstimatedTaxes = proofOfClaims.Any(x => !string.IsNullOrEmpty(x.EstimatedYears)) || adminExpenseClaims.Any(x => !string.IsNullOrEmpty(x.EstimatedYears))
            };
        }

        protected override TotalAmountClaimedReactModel Handle(Request request)
        {
            return Get(request.BankruptcyClaims);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TotalAmountClaimedReactModel>
        {
            public Request(IList<BankruptcyClaim> bankruptcyClaims)
            {
                BankruptcyClaims = bankruptcyClaims;
            }

            public IList<BankruptcyClaim> BankruptcyClaims { get; }
        }
    }
}