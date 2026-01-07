using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.ActionFilters.LastActions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class RemoveSaleTractsAngular : RequestHandler<RemoveSaleTractsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveSaleTractsAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Alert Remove(Sale sale, List<int> tractIds, ReasonToRemoveTractFromSale reasonToRemoveTractFromSale)
        {
            var reason = "removed";
            var notRemoved = "";
            foreach (var tractId in tractIds)
            {
                var saleTract = sale.Tracts.FirstOrDefault(x => x.Tract.Id == tractId);
                if (saleTract is null)
                {
                    continue;
                }

                if (reasonToRemoveTractFromSale == ReasonToRemoveTractFromSale.Delete)
                {
                    if (saleTract.Status != TractSaleStatus.SalePending)
                    {
                        notRemoved += $"Tract {saleTract.Tract.AccountNumber} could not be removed due to outcome.";
                        continue;
                    }
                    sale.Tracts.Remove(saleTract);
                    _repository.Delete(saleTract);
                }
                else
                {
                    reason = "withdrawn";
                    saleTract.Status = TractSaleStatus.Withdrawn;
                    _mediator.SaveToSqlServer(saleTract);
                }
            }

            var notification = _mediator.SaveToSqlServer(sale);
            var successMessageText = tractIds.Count > 1 ? $"{tractIds.Count} Tracts were successfully {reason} from the sale" : $"1 Tract was successfully {reason} from the sale";
            if (notRemoved.Length > 0)
            {
                successMessageText += "; " + notRemoved;
            }
            return notification.ToAlert(successMessageText);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var sale = _mediator.GetSale(request.Id); // checked

            var tractIds = new List<int>();
            foreach (var tractId in request.ItemIds)
            {
                var tract = _mediator.GetTract(tractId); // checked
                tractIds.Add(tract.Id);
            }
            var reasonToRemoveTractFromSale = ReasonToRemoveTractFromSale.GetFor(request.Reason); // checked

            return Remove(sale, tractIds, reasonToRemoveTractFromSale);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveSaleTractAfterActionFieldsWithReason
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Tract)), ValidationFieldLabel("Tract")]
            public IList<string> ItemIds { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(Sale))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(ReasonToRemoveTractFromSale))]
            public string Reason { get; set; } = "";
        }
    }
}