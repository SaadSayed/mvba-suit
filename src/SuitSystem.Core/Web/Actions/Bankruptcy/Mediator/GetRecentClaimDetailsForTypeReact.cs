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
    public sealed class GetRecentClaimDetailsForTypeReact : RequestHandler<GetRecentClaimDetailsForTypeReact.Request, BankruptcyClaimDetailsForReact>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetRecentClaimDetailsForTypeReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyClaimDetailsForReact Get(IReadOnlyList<BankruptcyClaim> bankruptcyClaims, DocumentType documentType)
        {
            if (bankruptcyClaims.All(x => x.BankruptcyCaseEvent.Document != documentType))
            {
                return new BankruptcyClaimDetailsForReact();
            }

            var recentClaims = _mediator.Send(new GetRecentClaims.Request(bankruptcyClaims, documentType)).Result;

            return new BankruptcyClaimDetailsForReact
            {
                BaseTax = recentClaims.Sum(x => x.BaseTax),
                TotalAmountClaimed = recentClaims.Sum(x => x.TotalDue),
                HasEstimatedTaxes = recentClaims.Any(x => !string.IsNullOrEmpty(x.EstimatedYears)),
                // ReSharper disable once PossibleInvalidOperationException
                EventDate = recentClaims.First().BankruptcyCaseEvent.EventDate.Value
            };
        }

        protected override BankruptcyClaimDetailsForReact Handle(Request request)
        {
            return Get(request.BankruptcyClaims, request.DocumentType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyClaimDetailsForReact>
        {
            public Request(IReadOnlyList<BankruptcyClaim> bankruptcyClaims, DocumentType documentType)
            {
                BankruptcyClaims = bankruptcyClaims;
                DocumentType = documentType;
            }

            public IReadOnlyList<BankruptcyClaim> BankruptcyClaims { get; }
            public DocumentType DocumentType { get; }
        }
    }
}