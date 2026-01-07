using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateSaleTract : RequestHandler<PopulateSaleTract.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateSaleTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateSaleTractFields source, SaleTract saleTract)
        {
            if (!source.IsValid<SaleTract>(out var alert))
            {
                return alert;
            }

            saleTract.MinimumBid = source.MinimumBid.GetDollarAmount(); // checked
            saleTract.Status = TractSaleStatus.GetFor(source.Status?.SelectedValue?.Key);
            SetOutcomeDetailsToNull(saleTract);
            if (saleTract.Status == TractSaleStatus.BidInTrust)
            {
                saleTract.Trustee = source.Trustee?.Trim();
                saleTract.PurchaserAddress = _mediator.Send(new ConvertToAddress.Request(source.PurchaserAddress)).Result;
            }
            else if (saleTract.Status == TractSaleStatus.Sold)
            {
                saleTract.PurchasePrice = source.PurchasePrice.GetDollarAmount(); // checked
                saleTract.PurchaserName = source.PurchaserName?.Trim();
                saleTract.PurchaserAddress = _mediator.Send(new ConvertToAddress.Request(source.PurchaserAddress)).Result;
            }

            return Alert.Empty();
        }

        private static void SetOutcomeDetailsToNull(SaleTract saleTract)
        {
            saleTract.Trustee = null;
            saleTract.PurchaserName = null;
            saleTract.PurchasePrice = 0;
            saleTract.PurchaserAddress = new Address();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.SaleTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateSaleTractFields source, SaleTract saleTract)
            {
                Source = source;
                SaleTract = saleTract;
            }

            public IHavePopulateSaleTractFields Source { get; }
            public SaleTract SaleTract { get; }
        }
    }
}