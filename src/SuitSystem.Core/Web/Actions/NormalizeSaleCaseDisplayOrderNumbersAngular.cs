using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class NormalizeSaleCaseDisplayOrderNumbersAngular : RequestHandler<NormalizeSaleCaseDisplayOrderNumbersAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NormalizeSaleCaseDisplayOrderNumbersAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Normalize(Sale sale, IReadOnlyCollection<int> ids)
        {
            if (sale.GetOrderedCases().Count() != ids.Count)
            {
                return Alert.Failure("One or more cases have been added or removed from the working set. Please refresh the page before you change the order of cases.");
            }

            _mediator.Send(new UpdateWorkingSetDisplayOrderNumbers.Request(sale.WorkingSetType, sale, ids)).Wait();

            var alert = _mediator.SaveToSqlServer(sale);
            if (alert.IsSuccess())
            {
                var saleCases = sale.GetOrderedCases();

                var displayOrderNumber = 1;
                foreach (var saleCase in saleCases)
                {
                    saleCase.Tracts.SelectMany(x => x.SaleTracts).Where(y => y.Sale.Id == sale.Id).ForEach(x => x.DisplayOrderNumber = displayOrderNumber++);
                }

                alert = _mediator.SaveToSqlServer(sale);
            }

            return alert.ToAlert("Successfully ordered the cases in the sale.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var sale = _mediator.GetSale(request.Id); // checked

            var ids = new List<int>();
            foreach (var id in request.SortOrder)
            {
                var @case = _mediator.GetSuitCase(id); // checked
                ids.Add(@case.Id);
            }

            return Normalize(sale, ids);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Sale))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Case)), ValidationFieldLabel("Case")]
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}