using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.Mediator;
using SuitSystem.Core.Web.Service.NamedConstant;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSaleTracts : RequestHandler<GetSaleTracts.Request, SaleModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSaleTracts(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SaleModel Get(Sale sale, SaleTractAction action)
        {
            var caseModels = new List<SuitCaseModel>();
            if (action == SaleTractAction.AddAction)
            {
                caseModels = _mediator.Send(new ConvertToSuitCaseModels.Request(sale, false, TractSaleOperation.AddTractsToSale)).Result.KeepWhere(x => !x.IsChecked).ToList();
            }
            else if (action == SaleTractAction.RemoveAction)
            {
                caseModels = _mediator.Send(new ConvertToSuitCaseModels.Request(sale, false, TractSaleOperation.RemoveTractsFromSale)).Result
                    .KeepWhere(x => x.IsChecked && x.Status != TractSaleStatus.Withdrawn.Key).ToList();
            }
            else if (action == SaleTractAction.ReactivateAction)
            {
                caseModels = _mediator.Send(new GetCaseModelsWithSaleWithdrawn.Request(sale)).Result.ToList();
                caseModels.SelectMany(x => x.Tracts).ForEach(x => x.IsChecked = false);
            }

            var model = new SaleModel
            {
                Id = sale.Id,
                Name = sale.SearchName,
                SaleCases = caseModels
                    .Select(GetSaleCaseModel)
                    .ToList(),
                ReasonToRemoveTractFromSale = _mediator.Send(new GetReasonToRemoveTractFromSalesRadioButtonList.Request(ReasonToRemoveTractFromSale.Withdrawn)).Result
            };
            model.HasSaleTractsToAct = model.SaleCases.SelectMany(x => x.SaleTracts).Any(x => !x.DisableSelection);
            return model;
        }

        private static SaleCaseModel GetSaleCaseModel(SuitCaseModel x)
        {
            return new SaleCaseModel
            {
                Id = x.Id,
                Selected = true,
                CaseDescription = x.CaseDetails,
                SaleTracts = x.Tracts
            };
        }

        protected override SaleModel Handle(Request request)
        {
            return Get(request.Sale, request.Action);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleModel>
        {
            public Request(Sale sale, SaleTractAction action)
            {
                Sale = sale;
                Action = action;
            }

            public Sale Sale { get; }
            public SaleTractAction Action { get; }
        }
    }
}