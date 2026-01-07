using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain.Converters
{
    [UsedImplicitly]
    public sealed class GetBidInTrustDeedTracts : RequestHandler<GetBidInTrustDeedTracts.Request, List<SaleTract>>
    {
        private static List<SaleTract> Get(Sale sale, IReadOnlyList<Tract> selectedTracts)
        {
            var tractToSaleTractLookup = sale.Tracts.Where(x => !x.IsReSale() && x.Status == TractSaleStatus.BidInTrust).ToDictionary(x => x.Tract.Id, x => x);
            return selectedTracts.Where(tract => tractToSaleTractLookup.ContainsKey(tract.Id)).Select(tract => tractToSaleTractLookup[tract.Id]).ToList();
        }

        protected override List<SaleTract> Handle(Request request)
        {
            return Get(request.Sale, request.SelectedTracts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<SaleTract>>
        {
            public Request([NotNull] Sale sale, [NotNull] IReadOnlyList<Tract> selectedTracts)
            {
                Sale = sale;
                SelectedTracts = selectedTracts;
            }

            [NotNull]
            public Sale Sale { get; }
            [NotNull]
            public IReadOnlyList<Tract> SelectedTracts { get; }
        }
    }
}