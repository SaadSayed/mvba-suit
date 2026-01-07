using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetCanDismissCase : RequestHandler<GetCanDismissCase.Request, Alert>
    {
        public const string CaseCannotBeDismissedReleasedAsOneOrMoreOfItsTractsAreInTheFollowingSalesErrorMessage = "Case cannot be dismissed/released as one or more of its tracts are in the following sale(s): {0}";

        private static Alert Get(Case @case)
        {
            var pendingSales = @case.Tracts
                .SelectMany(x => x.SaleTracts)
                .Where(x => x.Status == TractSaleStatus.SalePending)
                .Select(x => x.Sale)
                .Distinct()
                .Select(x => x.SearchName)
                .ToArray();
            return pendingSales.Any() ? Alert.Failure(string.Format(CaseCannotBeDismissedReleasedAsOneOrMoreOfItsTractsAreInTheFollowingSalesErrorMessage, string.Join(", ", pendingSales))) : Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}