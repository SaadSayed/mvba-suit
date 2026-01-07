using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using DateTimeExtensions = SuitSystem.Core.Extensions.DateTimeExtensions;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyPropertyAccountTaxRecordsReact : RequestHandler<UpdateBankruptcyPropertyAccountTaxRecordsReact.Request, ReactResponseModel<BankruptcyPropertyAccountReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyPropertyAccountTaxRecordsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyPropertyAccountReactModel> Update(IList<RequestUpdateTaxRecordModel> taxRecords)
        {
            taxRecords = taxRecords.Where(x => x.BaseTax != "0").ToList();
            if (!taxRecords.Any())
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = Alert.Failure("Base Taxes are all zero. No taxes updated.")
                };
            }
            var bankruptcyTaxRecordsById = taxRecords
                .Select(x => _mediator.GetBankruptcyTaxRecord(x.Id))
                .ToDictionary(x => x.Id.ToString());

            var bankruptcyPropertyAccounts = bankruptcyTaxRecordsById.Values.Select(x => x.BankruptcyPropertyAccount).Distinct().ToList();
            if (bankruptcyPropertyAccounts.Any(x => x.BankruptcyTract.HasBeenDismissed))
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = Alert.Failure("Cannot change a Bankruptcy Property Account that has been deactivated.")
                };
            }

            if (bankruptcyPropertyAccounts.Count > 1)
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = Alert.Failure("Do not update taxes for multiple Property Accounts in one request.")
                };
            }

            var updateTaxesResult = UpdateTaxes(taxRecords, bankruptcyTaxRecordsById);
            if (!updateTaxesResult.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = updateTaxesResult
                };
            }

            var calculationDate = _mediator.CurrentTaxCalculationDate();
            var bankruptcyPropertyAccount = bankruptcyPropertyAccounts.Single();
            var model = _mediator.Send(new ConvertToBankruptcyPropertyAccountReactModel.Request(calculationDate, bankruptcyPropertyAccount)).Result;
            return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(model, updateTaxesResult);
        }

        private Alert UpdateTaxes(IList<RequestUpdateTaxRecordModel> taxRecords, IReadOnlyDictionary<string, BankruptcyTaxRecord> bankruptcyTaxRecordsById)
        {
            var errorSubjurisdictions = new List<string>();
            foreach (var record in taxRecords)
            {
                var bankruptcyTaxRecord = bankruptcyTaxRecordsById[record.Id]; // checked
                var propertyAccount = bankruptcyTaxRecord.BankruptcyPropertyAccount;

                var baseTaxType = propertyAccount.Jurisdiction.BaseTaxType.OrDefault();
                bankruptcyTaxRecord.DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(bankruptcyTaxRecord.TaxYear, record.DelinquencyDate.TryGetDate()); // checked
                var requestBaseTax = record.BaseTax.GetDollarAmount(); // checked

                if (baseTaxType == BaseTaxType.Mois && bankruptcyTaxRecord.BaseTax != requestBaseTax)
                {
                    bankruptcyTaxRecord.MaintenanceOperationsTax = requestBaseTax;
                    bankruptcyTaxRecord.InterestSinkingTax = 0m;
                }

                bankruptcyTaxRecord.BaseTax = requestBaseTax;
                bankruptcyTaxRecord.IsEstimate = record.IsEstimate;

                var saveAlert = _mediator.SaveToSqlServer(bankruptcyTaxRecord);
                if (saveAlert.IsSuccess())
                {
                    propertyAccount.BankruptcyTaxRecords.Add(bankruptcyTaxRecord);
                }
                else
                {
                    errorSubjurisdictions.Add(bankruptcyTaxRecord.Subjurisdiction.ContractSortName);
                }
            }

            var alert = errorSubjurisdictions.Count > 0
                ? Alert.Failure($"Some Subjurisdictions failed to save: {errorSubjurisdictions.CombineAsEnglishSentence()}.")
                : Alert.Success("Property Account with tax records was successfully updated.");
            return alert;
        }
        protected override ReactResponseModel<BankruptcyPropertyAccountReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(null, alert);
            }

            foreach (var item in request.TaxRecords)
            {
                if (!item.IsValidRequestComponent(out var componentAlert))
                {
                    return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(null, componentAlert);
                }
            }

            return Update(request.TaxRecords);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyPropertyAccountReactModel>>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("Tax Record")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<RequestUpdateTaxRecordModel> TaxRecords { get; set; } = new List<RequestUpdateTaxRecordModel>();
        }
    }
}