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
    public sealed class GetSumOfAllRecentClaimsForAngular : RequestHandler<GetSumOfAllRecentClaimsForAngular.Request, BankruptcyClaimDetailsForAngular>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSumOfAllRecentClaimsForAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyClaimDetailsForAngular Get(IList<BankruptcyClaim> bankruptcyClaims)
        {
            if (!bankruptcyClaims.Any())
            {
                return new BankruptcyClaimDetailsForAngular();
            }

            var proofOfClaims = new List<BankruptcyClaim>();
            var adminExpenseClaims = new List<BankruptcyClaim>();
            foreach (var bankruptcyClaim in bankruptcyClaims.Select(x => x.Claimant).Distinct())
            {
                proofOfClaims.AddRange(_mediator.Send(new GetRecentClaims.Request(bankruptcyClaim.BankruptcyClaims, DocumentType.ProofOfClaim)).Result);
                adminExpenseClaims.AddRange(_mediator.Send(new GetRecentClaims.Request(bankruptcyClaim.BankruptcyClaims, DocumentType.AdminExpenseClaim)).Result);
            }

            return new BankruptcyClaimDetailsForAngular
            {
                TotalAmountClaimed = proofOfClaims.Sum(x => x.TotalDue) + adminExpenseClaims.Sum(x => x.TotalDue),
                HasEstimatedTaxes = proofOfClaims.Any(x => !string.IsNullOrEmpty(x.EstimatedYears)) || adminExpenseClaims.Any(x => !string.IsNullOrEmpty(x.EstimatedYears))
            };
        }

        protected override BankruptcyClaimDetailsForAngular Handle(Request request)
        {
            return Get(request.BankruptcyClaims);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyClaimDetailsForAngular>
        {
            public Request(IList<BankruptcyClaim> bankruptcyClaims)
            {
                BankruptcyClaims = bankruptcyClaims;
            }

            public IList<BankruptcyClaim> BankruptcyClaims { get; }
        }
    }
}