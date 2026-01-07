using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToTractTaxAngularModel : RequestHandler<ConvertToTractTaxAngularModel.Request, TractTaxAngularModel>
    {
        private static TractTaxAngularModel Convert(BankruptcyTract tract)
        {
            var model = tract.MapTo<TractTaxAngularModel>();
            model.Description = string.IsNullOrEmpty(tract.LegalDescription) ? tract.AccountNumber : $"{tract.AccountNumber}: {tract.LegalDescription}";
            foreach (var tractPropertyAccount in tract.BankruptcyPropertyAccounts)
            {
                model.PropertyAccounts.Add(Convert(tractPropertyAccount));
            }

            return model;
        }

        private static PropertyAccountTaxAngularModel Convert(BankruptcyPropertyAccount propertyAccount)
        {
            var model = propertyAccount.MapTo<PropertyAccountTaxAngularModel>();
            model.JurisdictionKey = propertyAccount.Jurisdiction.Key;
            model.JurisdictionDescription = $"{propertyAccount.Jurisdiction.ContractSortName} ({propertyAccount.Jurisdiction.JurisdictionCode})";
            model.EnterprisePropertyAccountId = propertyAccount.EnterprisePropertyAccountId;

            foreach (var tractTaxRecord in propertyAccount.BankruptcyTaxRecords.OrderBy(x => x.TaxYear).ThenBy(x => x.Subjurisdiction.DisplayOrderNumber))
            {
                model.TaxRecords.Add(Convert(tractTaxRecord));
            }

            return model;
        }

        private static TaxRecordTaxAngularModel Convert(BankruptcyTaxRecord taxRecord)
        {
            var model = taxRecord.MapTo<TaxRecordTaxAngularModel>();
            model.Id = taxRecord.Id + "|";
            model.SubjurisdictionName = taxRecord.Subjurisdiction.ContractSortName;
            model.SubjurisdictionKey = taxRecord.Subjurisdiction.Key;
            model.BaseTax = taxRecord.BankruptcyPropertyAccount.Jurisdiction.BaseTaxType == BaseTaxType.Total
                ? taxRecord.BaseTax
                : taxRecord.MaintenanceOperationsTax + taxRecord.InterestSinkingTax;
            model.RawBaseTax = taxRecord.BaseTax;
            model.DisplayOrderNumber = 1000 * taxRecord.TaxYear + taxRecord.Subjurisdiction.DisplayOrderNumber;
            model.EnterprisePropertyAccountId = taxRecord.BankruptcyPropertyAccount.EnterprisePropertyAccountId;

            return model;
        }

        private static TractTaxAngularModel Convert(Tract tract)
        {
            var model = tract.MapTo<TractTaxAngularModel>();
            model.Description = string.IsNullOrEmpty(tract.LegalDescription) ? tract.AccountNumber : $"{tract.AccountNumber}: {tract.LegalDescription}";
            foreach (var tractPropertyAccount in TractPropertyAccountFilter.Active.GetFrom(tract))
            {
                model.PropertyAccounts.Add(Convert(tractPropertyAccount));
            }

            return model;
        }

        private static PropertyAccountTaxAngularModel Convert(TractPropertyAccount tractPropertyAccount)
        {
            var model = tractPropertyAccount.MapTo<PropertyAccountTaxAngularModel>();
            model.JurisdictionKey = tractPropertyAccount.Jurisdiction.Key;
            model.EnterprisePropertyAccountId = tractPropertyAccount.EnterprisePropertyAccountId;

            var orderedTaxRecords = tractPropertyAccount.TractTaxRecords
                .OrderBy(x => x.TaxYear)
                .ThenBy(x => x.Subjurisdiction.DisplayOrderNumber);
            foreach (var tractTaxRecord in orderedTaxRecords)
            {
                model.TaxRecords.Add(Convert(tractTaxRecord));
            }

            return model;
        }

        private static TaxRecordTaxAngularModel Convert(TractTaxRecord tractTaxRecord)
        {
            var model = tractTaxRecord.MapTo<TaxRecordTaxAngularModel>();
            model.Id = tractTaxRecord.Id + "|";
            model.SubjurisdictionName = tractTaxRecord.Subjurisdiction.ContractSortName;
            model.SubjurisdictionKey = tractTaxRecord.Subjurisdiction.Key;
            model.RawBaseTax = tractTaxRecord.BaseTax;
            model.BaseTax = tractTaxRecord.TractPropertyAccount.Jurisdiction.BaseTaxType == BaseTaxType.Total
                ? tractTaxRecord.BaseTax
                : tractTaxRecord.MaintenanceOperationsTax + tractTaxRecord.InterestSinkingTax;
            model.DisplayOrderNumber = 1000 * tractTaxRecord.TaxYear + tractTaxRecord.Subjurisdiction.DisplayOrderNumber;
            model.EnterprisePropertyAccountId = tractTaxRecord.TractPropertyAccount.EnterprisePropertyAccountId;

            return model;
        }

        protected override TractTaxAngularModel Handle(Request request)
        {
            if (!(request.BankruptcyTract is null))
            {
                return Convert(request.BankruptcyTract);
            }

            return Convert(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TractTaxAngularModel>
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