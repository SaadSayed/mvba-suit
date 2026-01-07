using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyPropertyAccountAngular : RequestHandler<UpdateBankruptcyPropertyAccountAngular.Request, AngularResponseModel<BankruptcyPropertyAccountAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<BankruptcyPropertyAccountAngularModel> Update(BankruptcyPropertyAccount bankruptcyPropertyAccount, IHaveUpdateBankruptcyPropertyAccountFields request)
        {
            if (bankruptcyPropertyAccount.BankruptcyTract.HasBeenDismissed)
            {
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>
                {
                    Alert = Alert.Failure("Cannot change a bankruptcy property account that has been deactivated.")
                };
            }

            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseTractPropertyAccount.Request(request, bankruptcyPropertyAccount)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, populateAlert);
            }

            var alert = _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
            if (alert.IsSuccess() && (!(request.TaxRecords is null) && request.TaxRecords.Any() || !(request.AddTaxRecords is null) && request.AddTaxRecords.Any()))
            {
                var addTaxesResult = SaveTaxes(bankruptcyPropertyAccount, request.AddTaxRecords);
                var saveTaxesResult = SaveTaxes(bankruptcyPropertyAccount, request.TaxRecords);

                if (addTaxesResult.IsError() && saveTaxesResult.IsError())
                {
                    Alert.Failure($"{addTaxesResult.Text}\n{saveTaxesResult.Text}");
                }
                else if (addTaxesResult.IsError())
                {
                    return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, addTaxesResult);
                }
                else if (saveTaxesResult.IsError())
                {
                    return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, saveTaxesResult);
                }
            }

            alert = alert.BuildAlert<TractPropertyAccount>(Operation.Save);
            var calculationDate = _mediator.CurrentTaxCalculationDate();
            var model = _mediator.Send(new ConvertToPropertyAccountAngularModel.Request(calculationDate, bankruptcyPropertyAccount)).Result;
            return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(model, alert);
        }

        private Alert SaveTaxes(BankruptcyPropertyAccount propertyAccount, [CanBeNull] IList<TaxRecordAngularModel> taxRecords)
        {
            if (taxRecords is null || !taxRecords.Any())
            {
                return Alert.Empty();
            }

            if (taxRecords.Select(x => x.BaseTax).All(x => x == 0))
            {
                return Alert.Failure("Base Taxes are all zero. No taxes are added.");
            }

            var errorSubjurisdictions = new HashSet<string>();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var seen = new HashSet<string>();
            foreach (var record in taxRecords)
            {
                if (record.BaseTax == 0 || record.IsSubTotal || record.IsTotal)
                {
                    continue;
                }

                if (!seen.Add(record.SubjurisdictionId + "|" + record.TaxYear + "|" + record.IsEstimate))
                {
                    var subjurisdiction = subjurisdictionCache.Get(record.SubjurisdictionId);
                    errorSubjurisdictions.Add(subjurisdiction.ContractSortName+" "+record.TaxYear+(record.IsEstimate ? " estimate" : ""));
                    continue;
                }
                var taxRecord = _mediator.Send(new ConvertToBankruptcyCaseTractTaxRecord.Request(record, propertyAccount, subjurisdictionCache)).Result;
                var saveAlert = _mediator.SaveToSqlServer(taxRecord);
                if (saveAlert.IsSuccess())
                {
                    propertyAccount.BankruptcyTaxRecords.Add(taxRecord);
                }
                else
                {
                    errorSubjurisdictions.Add(taxRecord.Subjurisdiction.ContractSortName + " " + record.TaxYear + (record.IsEstimate ? " estimate" : ""));
                }
            }

            var alert = errorSubjurisdictions.Count > 0
                ? Alert.Failure($"Some taxes failed to save: {errorSubjurisdictions.ToList().CombineAsEnglishSentence()}.")
                : Alert.Success("Property Account with tax records was successfully updated.");
            return alert;
        }

        protected override AngularResponseModel<BankruptcyPropertyAccountAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, alert);
            }

            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(request.Id); // checked

            return Update(bankruptcyPropertyAccount, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<BankruptcyPropertyAccountAngularModel>>, IHaveUpdateBankruptcyPropertyAccountFields
        {
            [TsNull]
            public IList<TaxRecordAngularModel> TaxRecords { get; set; }
            [TsNull]
            public IList<TaxRecordAngularModel> AddTaxRecords { get; set; }
            [TsNotNull]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string TractId { get; set; } = "";
            [TsNotNull]
            public string JurisdictionKey { get; set; } = "";
            [TsNotNull]
            public string AccountNumber { get; set; } = "";
            [TsNull]
            public string GeoNumber { get; set; }
            [TsNull, ValidationType(typeof(PropertyAccountType))]
            public string PropertyTypeKey { get; set; }
        }
    }
}