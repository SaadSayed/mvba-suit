using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class AddPriorSaleToTractAngular : RequestHandler<AddPriorSaleToTractAngular.Request, PriorSaleAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public AddPriorSaleToTractAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private PriorSaleAngularModel Add(Tract tract, Request request)
        {
            if (tract.SaleTracts.Any(x => x.Status != TractSaleStatus.Withdrawn))
            {
                return new PriorSaleAngularModel
                {
                    Alert = Alert.Failure("There are active sales associated with this tract. Remove existing sales to add Prior sale")
                };
            }

            var alert = _mediator.Send(new GetCanAddTractToSale.Request(tract)).Result;
            if (!alert.IsSuccess())
            {
                return new PriorSaleAngularModel
                {
                    Alert = alert.BuildAlert<Tract>(Operation.Save)
                };
            }

            var saleCounty = tract.Case.FilingCounty;
            var addSaleDate = request.AddSaleDate.GetDate(); // checked
            var sale = _repository.TryGet(new GetSaleByCountyAndSaleDate(saleCounty, addSaleDate));
            if (sale is null)
            {
                var lawOfficer = _repository.GetAll(new GetLawOfficersByCountyQuery(saleCounty)).OrderBy(x => x.LawOfficerType.DisplayOrderNumber).FirstOrDefault();
                sale = new Sale
                {
                    // ReSharper disable once AssignNullToNotNullAttribute
                    County = saleCounty,
                    SaleDate = addSaleDate,
                    // ReSharper disable once AssignNullToNotNullAttribute
                    SaleOfficer = lawOfficer,
                    CreateDate = _mediator.CurrentDateTime(),
                    CreatedBy = _mediator.CurrentUser(),
                    SaleType = SaleType.CatalogOnly
                };
                alert = _mediator.SaveToSqlServer(sale);
            }

            if (!alert.IsSuccess())
            {
                return new PriorSaleAngularModel
                {
                    Alert = alert.BuildAlert<SaleTract>(Operation.Save)
                };
            }

            var saleTract = new SaleTract
            {
                Tract = tract,
                Status = TractSaleStatus.BidInTrust,
                Trustee = request.AddTrustee
            };
            sale.Tracts.Add(saleTract);
            sale.AddCase(tract.Case);
            alert = _mediator.SaveToSqlServer(saleTract);
            _mediator.SaveToSqlServer(sale);

            var priorSale = _mediator.Send(new ConvertToPriorSaleModel.Request(tract, saleTract)).Result;
            priorSale.Alert = alert.BuildAlert<SaleTract>(Operation.Save);
            return priorSale;
        }

        protected override PriorSaleAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new PriorSaleAngularModel
                {
                    Alert = alert
                };
            }

            var tract = _mediator.GetTract(request.TractId); // checked

            return Add(tract, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PriorSaleAngularModel>, IAmValidatable
        {
            [TsNotNull, NotNull, ValidationType(typeof(Tract))]
            public string TractId { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string AddSaleDate { get; set; } = "";
            [TsNull, CanBeNull]
            public string AddTrustee { get; set; }
        }
    }
}