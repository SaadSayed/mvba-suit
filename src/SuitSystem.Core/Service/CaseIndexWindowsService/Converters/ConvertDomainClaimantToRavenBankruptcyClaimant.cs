using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainClaimantToRavenBankruptcyClaimant : RequestHandler<ConvertDomainClaimantToRavenBankruptcyClaimant.Request, RavenBankruptcyClaimant>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainClaimantToRavenBankruptcyClaimant(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RavenBankruptcyClaimant Convert(Claimant source)
        {
            return new RavenBankruptcyClaimant
            {
                ClaimantId = source.Id,
                JurisdictionKey = source.Jurisdiction.Key,
                JurisdictionName = source.Jurisdiction.ContractSortName,
                IsFullClaimant = source.IsFullClaimant,
                Inactive = source.Inactive,
                DisplayOrderNumber = source.DisplayOrderNumber,
                ClientNoticeStatus = source.ClientNoticeStatus.Key,
                Claims = source.BankruptcyClaims
                    .OrderBy(x => x.TotalDue).ThenBy(x => x.Id)
                    .Select(x => _mediator.Send(new ConvertDomainBankruptcyClaimToRavenBankruptcyClaim.Request(x)).Result)
                    .ToArray()
            };
        }

        protected override RavenBankruptcyClaimant Handle(Request request)
        {
            return Convert(request.Claimant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyClaimant>
        {
            public Request(Claimant claimant)
            {
                Claimant = claimant;
            }

            public Claimant Claimant { get; }
        }
    }
}