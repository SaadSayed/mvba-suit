using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToTractTaxReactModel : RequestHandler<ConvertToTractTaxReactModel.Request, TractTaxReactModel>
    {
        private static TractTaxReactModel Convert(BankruptcyTract tract)
        {
            var model = new TractTaxReactModel();
            model.Id = tract.Id;
            model.AccountNumber = tract.AccountNumber;
            model.PropertyDescription = tract.LegalDescription ?? "";
            model.Description = string.IsNullOrEmpty(tract.LegalDescription) ? tract.AccountNumber : $"{tract.AccountNumber}: {tract.LegalDescription}";
            foreach (var tractPropertyAccount in tract.BankruptcyPropertyAccounts)
            {
                model.PropertyAccounts.Add(Convert(tractPropertyAccount));
            }

            return model;
        }

        private static PropertyAccountTaxReactModel Convert(BankruptcyPropertyAccount propertyAccount)
        {
            var model = propertyAccount.MapTo<PropertyAccountTaxReactModel>();
            model.Jurisdiction = new KeyAndDescriptionReactModel(propertyAccount.Jurisdiction.Key, $"{propertyAccount.Jurisdiction.ContractSortName} ({propertyAccount.Jurisdiction.JurisdictionCode})");
            model.EnterprisePropertyAccountId = propertyAccount.EnterprisePropertyAccountId ?? "";
            model.Id = propertyAccount.Id.ToString();

            foreach (var tractTaxRecord in propertyAccount.BankruptcyTaxRecords.OrderBy(x => x.TaxYear).ThenBy(x => x.Subjurisdiction.DisplayOrderNumber))
            {
                model.TaxRecords.Add(Convert(tractTaxRecord));
            }

            return model;
        }

        private static TaxRecordTaxReactModel Convert(BankruptcyTaxRecord taxRecord)
        {
            var model = taxRecord.MapTo<TaxRecordTaxReactModel>();
            model.Id = taxRecord.Id + "|";
            model.Subjurisdiction = new KeyAndDescriptionReactModel(taxRecord.Subjurisdiction);
            model.BaseTax = taxRecord.BankruptcyPropertyAccount.Jurisdiction.BaseTaxType == BaseTaxType.Total
                ? taxRecord.BaseTax.ToString()
                : (taxRecord.MaintenanceOperationsTax + taxRecord.InterestSinkingTax).ToString();
            model.RawBaseTax = taxRecord.BaseTax.ToString();
            model.DisplayOrderNumber = (1000 * taxRecord.TaxYear + taxRecord.Subjurisdiction.DisplayOrderNumber).ToString();
            model.EnterprisePropertyAccountId = taxRecord.BankruptcyPropertyAccount.EnterprisePropertyAccountId ??"";
            model.TaxYear = taxRecord.TaxYear.ToString();

            return model;
        }

        private static TractTaxReactModel Convert(Tract tract)
        {
            var model = new TractTaxReactModel();
            model.AccountNumber = tract.AccountNumber;
            model.PropertyDescription = tract.LegalDescription ?? "";
            model.Description = string.IsNullOrEmpty(tract.LegalDescription) ? tract.AccountNumber : $"{tract.AccountNumber}: {tract.LegalDescription}";
            foreach (var tractPropertyAccount in TractPropertyAccountFilter.Active.GetFrom(tract))
            {
                model.PropertyAccounts.Add(Convert(tractPropertyAccount));
            }

            return model;
        }

        private static PropertyAccountTaxReactModel Convert(TractPropertyAccount tractPropertyAccount)
        {
            var model = tractPropertyAccount.MapTo<PropertyAccountTaxReactModel>();
            model.Jurisdiction = new KeyAndDescriptionReactModel(tractPropertyAccount.Jurisdiction);
            model.EnterprisePropertyAccountId = tractPropertyAccount.EnterprisePropertyAccountId ?? "";

            var orderedTaxRecords = tractPropertyAccount.TractTaxRecords
                .OrderBy(x => x.TaxYear)
                .ThenBy(x => x.Subjurisdiction.DisplayOrderNumber);
            foreach (var tractTaxRecord in orderedTaxRecords)
            {
                model.TaxRecords.Add(Convert(tractTaxRecord));
            }

            return model;
        }

        private static TaxRecordTaxReactModel Convert(TractTaxRecord tractTaxRecord)
        {
            var model = tractTaxRecord.MapTo<TaxRecordTaxReactModel>();
            model.Id = tractTaxRecord.Id + "|";
            model.Subjurisdiction = new KeyAndDescriptionReactModel(tractTaxRecord.Subjurisdiction);
            model.RawBaseTax = tractTaxRecord.BaseTax.ToString();
            model.BaseTax = tractTaxRecord.TractPropertyAccount.Jurisdiction.BaseTaxType == BaseTaxType.Total
                ? tractTaxRecord.BaseTax.ToString()
                : (tractTaxRecord.MaintenanceOperationsTax + tractTaxRecord.InterestSinkingTax).ToString();
            model.DisplayOrderNumber = (1000 * tractTaxRecord.TaxYear + tractTaxRecord.Subjurisdiction.DisplayOrderNumber).ToString();
            model.EnterprisePropertyAccountId = tractTaxRecord.TractPropertyAccount.EnterprisePropertyAccountId ?? "";

            return model;
        }

        protected override TractTaxReactModel Handle(Request request)
        {
            if (!(request.BankruptcyTract is null))
            {
                return Convert(request.BankruptcyTract);
            }

            return Convert(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TractTaxReactModel>
        {
            public Request(BankruptcyTract bankruptcyTract)
            {
                BankruptcyTract = bankruptcyTract;
            }

            public Request(Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
            public BankruptcyTract BankruptcyTract { get; }
        }
    }
}