using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ReactivateSaleTractsAngular : RequestHandler<ReactivateSaleTractsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReactivateSaleTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reactivate(Sale sale, List<int> tractIds)
        {

            var notification = Notification.Empty;
            foreach (var tractId in tractIds)
            {
                var saleTract = sale.Tracts.FirstOrDefault(x => x.Tract.Id == tractId);
                if (saleTract is null)
                {
                    continue;
                }

                var result = _mediator.Send(new ValidateBeforeReactivatingTracts.Request(saleTract)).Result;
                if (!result.IsSuccess())
                {
                    notification.Add(result.ToNotification());
                    continue;
                }

                saleTract.Status = TractSaleStatus.SalePending;
                _mediator.SaveToSqlServer(saleTract);
            }

            var message = tractIds.Count > 1 ? "Tracts were successfully reactivated in the sale" : "Tract was successfully reactivated in the sale";
            return notification.ToAlert(message);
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

            return Reactivate(sale, tractIds);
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