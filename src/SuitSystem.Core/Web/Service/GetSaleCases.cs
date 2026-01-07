using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Service
{
    [UsedImplicitly]
    public sealed class GetSaleCases : RequestHandler<GetSaleCases.Request, IEnumerable<Case>>
    {
        private static IEnumerable<Case> Get(Sale sale, IEnumerable<Tract> selectedTracts)
        {
            var tractToSaleTractLookup = sale.Tracts.ToDictionary(x => x.Tract.Id, x => x);
            var saleTracts = selectedTracts.Where(tract => tractToSaleTractLookup.ContainsKey(tract.Id)).Select(tract => tractToSaleTractLookup[tract.Id]).ToList();
            return saleTracts.Select(x => x.Tract.Case).Distinct();
        }

        protected override IEnumerable<Case> Handle(Request request)
        {
            return Get(request.Sale, request.SelectedTracts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Case>>
        {
            public Request(Sale sale, IEnumerable<Tract> selectedTracts)
            {
                Sale = sale;
                SelectedTracts = selectedTracts;
            }

            public Sale Sale { get; }
            public IEnumerable<Tract> SelectedTracts { get; }
        }
    }
}