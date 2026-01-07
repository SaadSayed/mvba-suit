using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseModels : RequestHandler<ConvertToSuitCaseModels.Request, IEnumerable<SuitCaseModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseModels(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<SuitCaseModel> GetCaseModels(Sale sale, bool includeDismissedTracts, TractSaleOperation operation)
        {
            var selectedTracts = sale.Tracts.Select(x => x.Tract.Id).ToHashSet();
            var cases = sale.GetOrderedCases().Where(x => !x.Inactive || includeDismissedTracts).Distinct();
//// ReSharper disable LoopCanBeConvertedToQuery
            foreach (var @case in cases)
//// ReSharper restore LoopCanBeConvertedToQuery
            {
                var tractList = @case.Tracts
                    .Where(x => !x.Inactive || includeDismissedTracts)
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(tract => ConvertTract(sale, tract, selectedTracts, operation))
                    .ToList();
                var caseModel = new SuitCaseModel
                {
                    Id = @case.Id,
                    CaseDetails = @case.GetCaseDetails(),
                    Tracts = tractList
                };
                yield return caseModel;
            }
        }

        public TractModel ConvertTract(Sale sale, Tract tract, HashSet<int> selectedTractsIds, TractSaleOperation operation)
        {
            var saleTract = sale.Tracts.FirstOrDefault(x => x.Sale == sale && x.Tract == tract);
            var saleTractsInOtherSales = tract.SaleTracts.Where(x => !(x.Sale is null) && x.Sale != sale).ToList();
            var tractModel = new TractModel
            {
                Id = tract.Id,
                AccountNumberWithLegalDescription = $"{tract.AccountNumber}: {tract.LegalDescription}",
                IsResale = _mediator.Send(new DisplayTractIsReSale.Request(tract, (saleTract?.Status).OrDefault())).Result,
                SaleSummary = _mediator.Send(new GetSaleSummary.Request(tract.SaleTracts.FirstOrDefault(x => x.Sale == sale && x.Tract == tract))).Result,
                IsChecked = selectedTractsIds.Contains(tract.Id),
                SaleTractId = saleTract?.Id ?? 0,
                Status = (saleTract?.Status).OrDefault().Key,
                CaseInactive = tract.Case.Inactive
            };
            if (tractModel.CaseInactive)
            {
                var caseStatus = tract.Case.LastCaseEvent;
                tractModel.CaseStatusDescription = "";
                if (!(caseStatus is null))
                {
                    tractModel.CaseStatusDescription = " (" + caseStatus.Event.GetCaseEventDescription() + ")";
                }
            }

            if (operation == TractSaleOperation.AddTractsToSale || operation == TractSaleOperation.WithdrawnTractsInSale)
            {
                tractModel.DisableSelection = saleTractsInOtherSales.Any(x => x.Status == TractSaleStatus.SalePending || x.Status == TractSaleStatus.Sold) || tract.Inactive || tract.Case.Inactive;
            }
            else if (operation == TractSaleOperation.RemoveTractsFromSale)
            {
                tractModel.DisableSelection = saleTract?.Status != TractSaleStatus.SalePending;
            }

            var status = TractSaleStatus.GetFor(tractModel.Status);
            tractModel.DisableSelection |= status == TractSaleStatus.BidInTrust || status == TractSaleStatus.Sold;

            if (tractModel.DisableSelection && saleTractsInOtherSales.Any())
            {
                var existingSaleTract = saleTractsInOtherSales.OrderByDescending(x => x.Sale.SaleDate).First();
                tractModel.TractSaleStatus = existingSaleTract.Status.Description;
                tractModel.SaleName = existingSaleTract.Sale.SearchName;
                tractModel.SaleId = existingSaleTract.Sale.Id;
            }

            return tractModel;
        }

        protected override IEnumerable<SuitCaseModel> Handle(Request request)
        {
            return GetCaseModels(request.Sale, request.IncludeDismissedTracts, request.Operation);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<SuitCaseModel>>
        {
            public Request([NotNull] Sale sale, bool includeDismissedTracts, [NotNull] TractSaleOperation operation)
            {
                Sale = sale;
                IncludeDismissedTracts = includeDismissedTracts;
                Operation = operation;
            }

            [NotNull]
            public Sale Sale { get; }
            public bool IncludeDismissedTracts { get; }
            [NotNull]
            public TractSaleOperation Operation { get; }
        }
    }
}