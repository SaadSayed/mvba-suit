using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class DisplayTractIsReSale : RequestHandler<DisplayTractIsReSale.Request, string>
    {
        public const string ToDisplayWhenTractIsNotResale = "";
        public const string ToDisplayWhenTractIsResale = "Resale";

        public static string Display(Tract tract, TractSaleStatus saleTractStatus)
        {
            return tract.IsReSale() && saleTractStatus != TractSaleStatus.BidInTrust ? ToDisplayWhenTractIsResale : ToDisplayWhenTractIsNotResale;
        }

        private static string Display(SaleTract saleTract)
        {
            return saleTract.IsReSale() ? ToDisplayWhenTractIsResale : ToDisplayWhenTractIsNotResale;
        }

        protected override string Handle(Request request)
        {
            return request.HaveTract
                ? Display(request.Tract, request.SaleTractStatus)
                : Display(request.SaleTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(Tract tract, TractSaleStatus saleTractStatus)
            {
                Tract = tract;
                SaleTractStatus = saleTractStatus;
                HaveTract = true;
            }

            public Request(SaleTract saleTract)
            {
                SaleTract = saleTract;
                HaveTract = false;
            }

            public bool HaveTract { get; }
            public Tract Tract { get; }
            public TractSaleStatus SaleTractStatus { get; }
            public SaleTract SaleTract { get; }
        }
    }
}