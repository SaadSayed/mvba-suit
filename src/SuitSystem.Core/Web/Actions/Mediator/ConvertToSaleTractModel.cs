using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSaleTractModel : RequestHandler<ConvertToSaleTractModel.Request, SaleTractModel2>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSaleTractModel(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private SaleTractModel2 Convert(SaleTract source)
        {
            var tract = source.Tract;
            var sale = source.Sale;
            var judgmentAmount = TractPropertyAccountFilter.Active.GetFrom(tract).Sum(x => x.JudgmentTotalDue).FormatAsDollarValue();
            _mediator.Send(new SetCurrentTotalDue.Request(source.Tract, source.Tract.Case.FileDate.HasValue)).Wait();
            var totalDue = TractPropertyAccountFilter.Active.GetFrom(source.Tract).Sum(x => x.CurrentTotalDue).FormatAsDollarValue();

            var model = new SaleTractModel2
            {
                Id = source.Id,
                SaleId = sale.Id,
                TractId = tract.Id,
                CaseId = tract.Case.Id,
                AccountNumber = tract.AccountNumber,
                AssessedName = tract.AssessedName,
                LegalDescription = tract.LegalDescription,
                MarketValue = tract.MarketValue.FormatAsDollarValue(),
                HasIntervenorTaxes = tract.NonMvbaClients.Any(),
                IntervenorTaxes = tract.NonMvbaClients.Sum(x => x.TotalDue).FormatAsDollarValue(),
                JudgmentAmount = judgmentAmount,
                TotalTaxAmountDue = totalDue,
                MinimumBid = Math.Round(source.MinimumBid, 2),
                Status = _mediator.Send(new GetTractSaleStatusesDropDownList.Request(source.Status)).Result,
                PurchasePrice = Math.Round(source.PurchasePrice, 2),
                PurchaserName = source.PurchaserName,
                PurchaserAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source.PurchaserAddress)).Result,
                CaseDetails = tract.Case.GetCaseDetails(),
                IsReSale = _mediator.Send(new DisplayTractIsReSale.Request(source)).Result,
                CanRemoveTractFromSale = source.Status == TractSaleStatus.SalePending,
                ReasonToRemoveTractFromSale = _mediator.Send(new GetReasonToRemoveTractFromSalesRadioButtonList.Request(ReasonToRemoveTractFromSale.Withdrawn)).Result,
                Trustee = source.Trustee,
                IsWithdrawn = source.Status == TractSaleStatus.Withdrawn
            };

            var saleTracts = sale.Tracts.Where(x => x.IsWithdrawn() == source.IsWithdrawn()).OrderBy(x => x.DisplayOrderNumber).ToArray();
            var previous = saleTracts.Previous(source, source);
            var next = saleTracts.Next(source, source);
            model.Previous = new PreviousNext(previous.Id, previous.Tract.AccountNumber, previous.DisplayOrderNumber < source.DisplayOrderNumber);
            model.Next = new PreviousNext(next.Id, next.Tract.AccountNumber, next.DisplayOrderNumber > source.DisplayOrderNumber);

            var validations = _validationService.For<Sale, SaleModel>().GetValidations(model);
            validations.Where(x => x.Property == nameof(Sale.IssueYear) || x.Property == nameof(Sale.ReturnYear)).ForEach(x => x.Rules.NumbersOnly = true);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        protected override SaleTractModel2 Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleTractModel2>
        {
            public Request([NotNull] SaleTract source)
            {
                Source = source;
            }

            [NotNull]
            public SaleTract Source { get; }
        }
    }
}