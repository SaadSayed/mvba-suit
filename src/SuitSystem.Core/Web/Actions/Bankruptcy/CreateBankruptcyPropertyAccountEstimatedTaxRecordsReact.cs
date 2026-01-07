using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact : RequestHandler<CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request, ReactResponseModel<BankruptcyPropertyAccountReactModel>>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string ThereAreNoTaxesToUseForEstimation = "There are no {0} taxes to use for estimation.";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyPropertyAccountReactModel> SaveEstimatedTaxes(BankruptcyPropertyAccount bankruptcyPropertyAccount, int taxYear)
        {
            var previousYearTaxes = bankruptcyPropertyAccount.BankruptcyTaxRecords.Where(x => x.TaxYear == taxYear - 1).ToList();
            if (!previousYearTaxes.Any())
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = Alert.Failure(string.Format(ThereAreNoTaxesToUseForEstimation, taxYear - 1))
                };
            }

            var anyAdded = false;
            var currentYearTaxes = bankruptcyPropertyAccount.BankruptcyTaxRecords.Where(x => x.TaxYear == taxYear).Select(x => x.Subjurisdiction).ToHashSet();
            var subjurisdictionsWithMissingCurrentYearTaxes = previousYearTaxes.Where(x => !currentYearTaxes.Contains(x.Subjurisdiction)).ToList();
            if (!subjurisdictionsWithMissingCurrentYearTaxes.Any())
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = Alert.Failure($"Taxes already exist for all Subjurisdictions for the {taxYear} tax year.")
                };
            }

            foreach (var taxRecord in subjurisdictionsWithMissingCurrentYearTaxes)
            {
                var currentYearTaxRecord = taxRecord.MapTo<BankruptcyTaxRecord>(x => x.Id);
                if (currentYearTaxRecord.MaintenanceOperationsTax > 0 || currentYearTaxRecord.InterestSinkingTax > 0)
                {
                    currentYearTaxRecord.MaintenanceOperationsTax = (currentYearTaxRecord.MaintenanceOperationsTax * Constants.EstimatedTaxPercentage).RoundUpToNearestPenny();
                    currentYearTaxRecord.InterestSinkingTax = (currentYearTaxRecord.InterestSinkingTax * Constants.EstimatedTaxPercentage).RoundUpToNearestPenny();
                    currentYearTaxRecord.BaseTax = currentYearTaxRecord.MaintenanceOperationsTax + currentYearTaxRecord.InterestSinkingTax;
                }
                else
                {
                    if (currentYearTaxRecord.BaseTax == 0)
                    {
                        continue;
                    }

                    currentYearTaxRecord.BaseTax = (currentYearTaxRecord.BaseTax * Constants.EstimatedTaxPercentage).RoundUpToNearestPenny();
                }

                currentYearTaxRecord.IsEstimate = true;
                currentYearTaxRecord.TaxYear = taxYear;
                currentYearTaxRecord.DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(taxYear, null);

                anyAdded = true;
                _mediator.SaveToSqlServer(currentYearTaxRecord);
                bankruptcyPropertyAccount.BankruptcyTaxRecords.Add(currentYearTaxRecord);
            }

            if (!anyAdded)
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = Alert.Failure($"There are no non-zero {taxYear - 1} taxes to use for estimation.")
                };
            }

            var notification = _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
            var alert = notification.ToAlert($"Added estimated {taxYear} taxes based on {taxYear - 1} values.");

            var calculationDate = _mediator.CurrentTaxCalculationDate();
            var model = _mediator.Send(new ConvertToBankruptcyPropertyAccountReactModel.Request(calculationDate, bankruptcyPropertyAccount)).Result;
            return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(model, alert);

        }

        protected override ReactResponseModel<BankruptcyPropertyAccountReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(null, alert);
            }

            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(request.PropertyAccountId); // checked
            var taxYear = request.TaxYear.GetYear(); // checked

            return SaveEstimatedTaxes(bankruptcyPropertyAccount, taxYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyPropertyAccountReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string PropertyAccountId { get; set; } = "";

            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string TaxYear { get; set; } = "";
        }
    }
}