using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSaleSummary : RequestHandler<GetSaleSummary.Request, string>
    {
        private static string Get(SaleTract saleTract)
        {
            if (saleTract is null)
            {
                return "";
            }

            if (saleTract.Status == TractSaleStatus.Sold)
            {
                return $"{saleTract.Status.Description}: {saleTract.PurchaserName}";
            }

            if (saleTract.Status == TractSaleStatus.BidInTrust)
            {
                return $"{saleTract.Status.Description}: {saleTract.Trustee}";
            }

            return saleTract.Status == TractSaleStatus.SalePending ? saleTract.Status.Description : "";
        }

        protected override string Handle(Request request)
        {
            return Get(request.SaleTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(SaleTract saleTract)
            {
                SaleTract = saleTract;
            }

            public SaleTract SaleTract { get; }
        }
    }
}