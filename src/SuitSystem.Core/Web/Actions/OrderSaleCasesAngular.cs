using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class OrderSaleCasesAngular : RequestHandler<OrderSaleCasesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public OrderSaleCasesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Order(Sale sale, SortOrder sortOrder)
        {
            var displayOrderModel = new DisplayOrderModel
            {
                Id = sale.Id
            };
            if (sortOrder == SortOrder.DateFiled || sortOrder == SortOrder.CauseNumber)
            {
                var saleCasesWithAllResales = new List<SaleCase>();
                var saleCases = new List<SaleCase>();

                foreach (var saleCase in sale.Cases)
                {
                    if (saleCase.Sale.Tracts.Where(x => x.Tract.Case.Id == saleCase.Case.Id).All(x => x.IsReSale()))
                    {
                        saleCasesWithAllResales.Add(saleCase);
                    }
                    else
                    {
                        saleCases.Add(saleCase);
                    }
                }

                if (sortOrder == SortOrder.DateFiled)
                {
                    displayOrderModel.SortOrder = saleCases.OrderBy(x => x.Case.DateFiledWithFallBackDateCreated).ThenBy(x => x.Case.CauseNumberWithFallBackControlNumber).Select(x => x.Id).ToList();
                    if (saleCasesWithAllResales.Any())
                    {
                        displayOrderModel.SortOrder = displayOrderModel.SortOrder.Concat(saleCasesWithAllResales.OrderBy(x => x.Case.DateFiledWithFallBackDateCreated).ThenBy(x => x.Case.CauseNumberWithFallBackControlNumber).Select(x => x.Id).ToList()).ToList();
                    }
                }
                else if (sortOrder == SortOrder.CauseNumber)
                {
                    displayOrderModel.SortOrder = saleCases.OrderBy(x => x.Case.CauseNumberWithFallBackControlNumber).Select(x => x.Id).ToList();
                    if (saleCasesWithAllResales.Any())
                    {
                        displayOrderModel.SortOrder = displayOrderModel.SortOrder.Concat(saleCasesWithAllResales.OrderBy(x => x.Case.CauseNumberWithFallBackControlNumber).Select(x => x.Id).ToList()).ToList();
                    }
                }
            }

            sale.Cases.NormalizeDisplayOrderNumbers();
            for (var i = 0; i < displayOrderModel.SortOrder.Count; i++)
            {
                var saleCase = sale.Cases.FirstOrDefault(y => y.Id == displayOrderModel.SortOrder[i]);
                if (!(saleCase is null))
                {
                    saleCase.DisplayOrderNumber = i + 1;
                }
            }

            var alert = _mediator.SaveToSqlServer(sale);
            return alert.IsSuccess() ? Alert.Success("Cases were successfully ordered") : alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var sale = _mediator.GetSale(request.Id); // checked
            var sortOrder = SortOrder.GetFor(request.SortOrder); // checked

            return Order(sale, sortOrder);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Sale))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(SortOrder))]
            public string SortOrder { get; set; } = "";
        }
    }
}