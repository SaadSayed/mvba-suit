using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class AddSalesToMyWorkingSetsAngular : RequestHandler<AddSalesToMyWorkingSetsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddSalesToMyWorkingSetsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Add(ICollection<Sale> sales)
        {
            var results = Notification.Empty;
            foreach (var sale in sales)
            {
                var workingSet = _mediator.Send(new CreateWorkingSet.Request(sale, sale.SearchName)).Result;
                var alert = _mediator.SaveToSqlServer(workingSet);
                if (!alert.IsSuccess())
                {
                    results.Add(alert.ToNotification());
                }
            }

            var successMessage = sales.Count == 1 ? "Sale was successfully added to your working sets" : "Sales were successfully added to your working sets";
            return results.IsValid ? Alert.Success(successMessage) : Alert.Failure($"Failed to add some sales to your working set: {results}");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var sales = new List<Sale>();
            foreach (var saleId in request.ItemIds)
            {
                var sale = _mediator.GetSale(saleId); // checked
                sales.Add(sale);
            }

            return Add(sales);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Sale)), ValidationFieldLabel("Sale")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}