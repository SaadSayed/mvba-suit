using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Domain.Converters
{
    [UsedImplicitly]
    public sealed class GetAllDeedTracts : RequestHandler<GetAllDeedTracts.Request, List<SaleTract>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllDeedTracts(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<SaleTract> Get(Sale sale, IReadOnlyList<Tract> selectedTracts)
        {
            var tracts = _mediator.Send(new GetPurchaserDeedTracts.Request(sale, selectedTracts)).Result;
            tracts.AddRange(_mediator.Send(new GetBidInTrustDeedTracts.Request(sale, selectedTracts)).Result);
            tracts.AddRange(_mediator.Send(new GetReSaleDeedTracts.Request(sale, selectedTracts)).Result);
            return tracts;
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