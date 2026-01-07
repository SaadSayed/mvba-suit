using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSaleHasAnyUnselectedTracts : RequestHandler<GetSaleHasAnyUnselectedTracts.Request, bool>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSaleHasAnyUnselectedTracts(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private bool SaleHasAnyUnselectedTracts(Sale sale)
        {
            var caseModels = _mediator.Send(new ConvertToSuitCaseModels.Request(sale, false, TractSaleOperation.AddTractsToSale)).Result;
            return caseModels.KeepWhere(x => !x.IsChecked && !x.DisableSelection && x.Status != TractSaleStatus.Withdrawn.Key).Any();
        }

        protected override bool Handle(Request request)
        {
            return SaleHasAnyUnselectedTracts(request.Sale);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(Sale sale)
            {
                Sale = sale;
            }

            public Sale Sale { get; }
        }
    }
}