using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetRecentClaims : RequestHandler<GetRecentClaims.Request, List<BankruptcyClaim>>
    {
        private static List<BankruptcyClaim> Get(IEnumerable<BankruptcyClaim> bankruptcyClaims,
// ReSharper disable once SuggestBaseTypeForParameter
            DocumentType documentType)
        {
            var claims = bankruptcyClaims
                .Where(x => x.BankruptcyCaseEvent.Document == documentType)
                .GroupBy(x => x.BankruptcyCaseEvent.EventDate)
                .OrderByDescending(x => x.Key)
                .FirstOrDefault();
            return claims?.ToList() ?? new List<BankruptcyClaim>();
        }

        protected override List<BankruptcyClaim> Handle(Request request)
        {
            return Get(request.BankruptcyClaims, request.DocumentType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<BankruptcyClaim>>
        {
            public Request(IEnumerable<BankruptcyClaim> bankruptcyClaims, DocumentType documentType)
            {
                BankruptcyClaims = bankruptcyClaims;
                DocumentType = documentType;
            }

            public IEnumerable<BankruptcyClaim> BankruptcyClaims { get; }
            public DocumentType DocumentType { get; }
        }
    }
}