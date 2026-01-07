using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class AddTractsToSaleAngular : RequestHandler<AddTractsToSaleAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddTractsToSaleAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Add(Sale sale, List<Tract> tracts)
        {
            var notification = Notification.Empty;
            var saleCases = sale.Cases.Select(x => x.Case).ToHashSet();
            foreach (var tract in tracts)
            {
                if (!saleCases.Contains(tract.Case))
                {
                    notification.Add(Notification.ErrorFor("Cannot add {0} to Sale as it's case does not belong to this sale.", tract.AccountNumber));
                    continue;
                }

                if (!tract.Case.HasJudgment)
                {
                    notification.Add(Notification.ErrorFor("Add judgment date to case {0} that the tract is associated with before you can add the tract.", tract.Case.GetCaseNumber()));
                    continue;
                }

                var saleTract = new SaleTract
                {
                    Tract = tract,
                    Status = TractSaleStatus.SalePending
                };
                var existingSaleName = tract.SaleTracts
                    .Where(x => x.Status == TractSaleStatus.SalePending || x.Status == TractSaleStatus.Sold)
                    .Select(x => x.Sale.SearchName)
                    .FirstOrDefault();
                if (!string.IsNullOrEmpty(existingSaleName))
                {
                    notification.Add(Notification.ErrorFor("Cannot add {0} to Sale as it already in {1}.", tract.AccountNumber, existingSaleName));
                    continue;
                }

                sale.Tracts.Add(saleTract);
                _mediator.SaveToSqlServer(saleTract);
            }

            var displayOrderNumber = 1;

            var haveCases = sale.Cases.Any();
            foreach (var saleTract in sale.Tracts
                         .OrderBy(x =>
                         {
                             if (!haveCases)
                             {
                                 return 1;
                             }

                             var saleCase = x.Sale.Cases.FirstOrDefault(y => y.Case.Tracts.Contains(x.Tract));
                             return saleCase?.DisplayOrderNumber ?? 1;
                         })
                         .ThenBy(x => x.Tract.DisplayOrderNumber))
            {
                saleTract.DisplayOrderNumber = displayOrderNumber++;
                _mediator.SaveToSqlServer(saleTract);
            }

            var alert = _mediator.SaveToSqlServer(sale);
            notification.Add(alert.ToNotification());
            var message = tracts.ChooseSingularOrPlural("Tract was", "Tracts were") + " successfully added to the sale.";
            return notification.ToAlert(message);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var sale = _mediator.GetSale(request.Id); // checked

            var tracts = new List<Tract>();
            foreach (var tractId in request.ItemIds)
            {
                var tract = _mediator.GetTract(tractId); // checked
                tracts.Add(tract);
            }

            return Add(sale, tracts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveSaleTractAfterActionFields
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Tract)), ValidationFieldLabel("Tract")]
            public IList<string> ItemIds { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(Sale))]
            public string Id { get; set; } = "";
        }
    }
}