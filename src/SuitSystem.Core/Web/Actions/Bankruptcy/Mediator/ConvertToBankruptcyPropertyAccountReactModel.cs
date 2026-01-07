using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyPropertyAccountReactModel : RequestHandler<ConvertToBankruptcyPropertyAccountReactModel.Request, BankruptcyPropertyAccountReactModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyPropertyAccountReactModel(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }
        
        private BankruptcyPropertyAccountReactModel Convert(CalculationDate calculationDate, BankruptcyPropertyAccount source)
        {
            var tract = source.BankruptcyTract;
            var model = new BankruptcyPropertyAccountReactModel
            {
                Id = source.Id.ToString(),
                TractId = tract.Id.ToString(),
                IsTractActive = !tract.HasBeenDismissed,
                AccountNumber = source.AccountNumber,
                GeoNumber = source.GeoNumber ?? "",
                EnterprisePropertyAccountId = !(source.EnterprisePropertyAccountId is null) && _ravenDbRepository.Exists<EnterprisePropertyAccount>(source.EnterprisePropertyAccountId) ? source.EnterprisePropertyAccountId : "",
                Jurisdiction = new KeyAndDescriptionReactModel(source.Jurisdiction),
                PropertyType = new KeyAndDescriptionReactModel(source.AccountType),
                ShowMOIS = source.Jurisdiction.BaseTaxType == BaseTaxType.Mois,
                SitusAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(source.SitusAddress)).Result,
                IsActive = !source.HasBeenDismissed,
                PropertyDescription = source.LegalDescription??""
            };
            var calculatedTaxRecordModels = source.BankruptcyTaxRecords
                .Select(x => _mediator.Send(new ConvertBankruptcyTaxRecordToCalculatedTaxRecordModel.Request(x, calculationDate)).Result)
                .ToList();
            model.TaxRecords = GetBankruptcyTaxRecords(calculationDate, calculatedTaxRecordModels).ToList();
            return model;
        }

        private static IEnumerable<BankruptcyTaxRecordReactModel> GetBankruptcyTaxRecords(CalculationDate calculationDate, IEnumerable<CalculatedTaxRecordModel> calculatedTaxRecordModels)
        {
            var calculatedTaxRecords = calculatedTaxRecordModels.OrderBy(x => x.TaxYear).ToList();
            var taxRecords = calculatedTaxRecords
                .Select(CalculateBankruptcyTaxRecordTotalDueForReact.GetBankruptcyTaxRecordReactModel)
                .ToList();

            var yearTotals = new List<BankruptcyTaxRecordReactModel>();
            yearTotals.AddRange(calculatedTaxRecords.GroupBy(x => x.TaxYear).Select(GetBankruptcyTaxRecordReactModelYearTotal));

            taxRecords.AddRange(yearTotals);
            taxRecords = taxRecords
                .OrderBy(x => x.TaxYear)
                .ThenBy(x => x.IsSubTotal)
                .ToList();

            if (taxRecords.Count > 0)
            {
                taxRecords.Add(new BankruptcyTaxRecordReactModel
                {
                    BaseTax = calculatedTaxRecords.Sum(y => y.BaseTax).ToString(),
                    MaintenanceOperationsTax = calculatedTaxRecords.Sum(y => y.MaintenanceOperationsTax).ToString(),
                    InterestSinkingTax = calculatedTaxRecords.Sum(y => y.InterestSinkingTax).ToString(),
                    PenaltyDue = calculatedTaxRecords.Sum(y => y.PenaltyDue).ToString(),
                    InterestDue = calculatedTaxRecords.Sum(y => y.InterestDue).ToString(),
                    FeeDue = calculatedTaxRecords.Sum(y => y.FeeDue).ToString(),
                    TotalDue = calculatedTaxRecords.Sum(y => y.TotalDue).ToString(),
                    IsTotal = true,
                    TotalDescription = "Total Due " + calculationDate.DisplayString
                });
            }

            return taxRecords;
        }

        private static BankruptcyTaxRecordReactModel GetBankruptcyTaxRecordReactModelYearTotal(IGrouping<int, CalculatedTaxRecordModel> x)
        {
            return new BankruptcyTaxRecordReactModel
            {
                BaseTax = x.Sum(y => y.BaseTax).ToString(),
                MaintenanceOperationsTax = x.Sum(y => y.MaintenanceOperationsTax).ToString(),
                InterestSinkingTax = x.Sum(y => y.InterestSinkingTax).ToString(),
                PenaltyDue = x.Sum(y => y.PenaltyDue).ToString(),
                InterestDue = x.Sum(y => y.InterestDue).ToString(),
                FeeDue = x.Sum(y => y.FeeDue).ToString(),
                TotalDue = x.Sum(y => y.TotalDue).ToString(),
                TaxYear = x.Key.ToString(), // year
                IsSubTotal = true
            };
        }

        protected override BankruptcyPropertyAccountReactModel Handle(Request request)
        {
            return Convert(request.CalculationDate, request.BankruptcyPropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPropertyAccountReactModel>
        {
            public Request([NotNull] CalculationDate calculationDate, [NotNull] BankruptcyPropertyAccount source)
            {
                CalculationDate = calculationDate;
                BankruptcyPropertyAccount = source;
            }

            [NotNull]
            public CalculationDate CalculationDate { get; }
            [NotNull]
            public BankruptcyPropertyAccount BankruptcyPropertyAccount { get; }
        }
    }
}