using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToPriorSaleModel : RequestHandler<ConvertToPriorSaleModel.Request, PriorSaleAngularModel>
    {
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToPriorSaleModel(
            IValidationService validationService)
        {
            _validationService = validationService;
        }

        private PriorSaleAngularModel GetPriorSale(Tract source, SaleTract saleTract = null)
        {
            var priorSale = new PriorSaleAngularModel
            {
                TractId = source.Id,
                SaleTracts = source.SaleTracts
                    .Where(x=> null != x?.Sale)
                    .OrderBy(x => x.Sale?.SaleDate)
                    .Select(GetSaleTractListItemModel)
                    .ToList()
            };
            if (!(saleTract is null))
            {
                priorSale.SaleTracts.Add(GetSaleTractListItemModel(saleTract));
            }

            priorSale.Validation = new ValidationModel(_validationService.For<PriorSaleAngularModel, PriorSaleAngularModel>().GetValidations(priorSale));
            return priorSale;
        }

        private static SaleTractListItemModel GetSaleTractListItemModel(SaleTract x)
        {
            return new SaleTractListItemModel
            {
                Id = x.Id,
                SaleId = x.Sale.Id,
                SaleSearchName = x.Sale.SearchName,
                Status = x.Status.Description
            };
        }

        protected override PriorSaleAngularModel Handle(Request request)
        {
            return GetPriorSale(request.Source, request.SaleTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PriorSaleAngularModel>
        {
            public Request(Tract source, SaleTract saleTract = null)
            {
                Source = source;
                SaleTract = saleTract;
            }

            public Tract Source { get; }
            public SaleTract SaleTract { get; }
        }
    }
}