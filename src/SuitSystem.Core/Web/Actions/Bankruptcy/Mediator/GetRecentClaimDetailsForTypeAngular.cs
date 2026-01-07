using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetRecentClaimDetailsForTypeAngular : RequestHandler<GetRecentClaimDetailsForTypeAngular.Request, BankruptcyClaimDetailsForAngular>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetRecentClaimDetailsForTypeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyClaimDetailsForAngular Get(IReadOnlyCollection<BankruptcyClaim> bankruptcyClaims, DocumentType documentType)
        {
            if (bankruptcyClaims.All(x => x.BankruptcyCaseEvent.Document != documentType))
            {
                return new BankruptcyClaimDetailsForAngular();
            }

            var recentClaims = _mediator.Send(new GetRecentClaims.Request(bankruptcyClaims, documentType)).Result;

            return new BankruptcyClaimDetailsForAngular
            {
                BaseTax = recentClaims.Sum(x => x.BaseTax).FormatAsDollarValue(),
                TotalAmountClaimed = recentClaims.Sum(x => x.TotalDue),
                HasEstimatedTaxes = recentClaims.Any(x => !string.IsNullOrEmpty(x.EstimatedYears)),
                EventDate = recentClaims.First().BankruptcyCaseEvent.EventDate.DisplayAs_9_23_1976()
            };
        }

        protected override BankruptcyClaimDetailsForAngular Handle(Request request)
        {
            return Get(request.BankruptcyClaims, request.DocumentType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyClaimDetailsForAngular>
        {
            public Request(IReadOnlyCollection<BankruptcyClaim> bankruptcyClaims, DocumentType documentType)
            {
                BankruptcyClaims = bankruptcyClaims;
                DocumentType = documentType;
            }

            public IReadOnlyCollection<BankruptcyClaim> BankruptcyClaims { get; }
            public DocumentType DocumentType { get; }
        }
    }
}