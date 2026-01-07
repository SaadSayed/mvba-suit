using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class BankruptcyCaseHasClaimants : RequestHandler<BankruptcyCaseHasClaimants.Request, bool>
    {
        private static bool HasClaimants(ICollection<DocumentType> documentTypes, BankruptcyCase bankruptcyCase)
        {
            if (documentTypes.Contains(DocumentType.NoticeOfBankruptcyFiling) ||
                documentTypes.Contains(DocumentType.NoticeOfAppearance))
            {
                if (bankruptcyCase.Claimants.Any())
                {
                    return true;
                }
            }

            return bankruptcyCase.ActiveClaimants.Any();
        }

        protected override bool Handle(Request request)
        {
            return HasClaimants(request.DocumentTypes, request.BankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(List<DocumentType> documentTypes, BankruptcyCase bankruptcyCase)
            {
                DocumentTypes = documentTypes;
                BankruptcyCase = bankruptcyCase;
            }

            public List<DocumentType> DocumentTypes { get; }
            public BankruptcyCase BankruptcyCase { get; }
        }
    }
}