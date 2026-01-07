using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class RemoveSaleTractAngular : RequestHandler<RemoveSaleTractAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveSaleTractAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Alert Remove(SaleTract saleTract, ReasonToRemoveTractFromSale reasonToRemoveTractFromSale)
        {
            var sale = saleTract.Sale;
            if (reasonToRemoveTractFromSale == ReasonToRemoveTractFromSale.Delete)
            {
                if (saleTract.Status != TractSaleStatus.SalePending)
                {
                    return Alert.Failure($"Can only remove a Tract from a sale if outcome is {TractSaleStatus.SalePending.Description}.");
                }
                sale.Tracts.Remove(saleTract);
                _repository.Delete(saleTract);
                var notification = _mediator.SaveToSqlServer(sale);
                return notification.ToAlert("Tract is removed from the sale");
            }
            else
            {
                saleTract.Status = TractSaleStatus.Withdrawn;
                var notification = _mediator.SaveToSqlServer(saleTract);
                return notification.ToAlert("Tract is withdrawn from the sale");
            }
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var saleTract = _mediator.GetSaleTract(request.Id); // checked
            var reasonToRemoveTractFromSale = ReasonToRemoveTractFromSale.GetFor(request.Reason); // checked

            return Remove(saleTract, reasonToRemoveTractFromSale);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(ReasonToRemoveTractFromSale))]
            public string Reason { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(SaleTract))]
            public string Id { get; set; } = "";
        }
    }
}