using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertEnterprisePropertyAccountToBankruptcyPropertyAccountReactModel : RequestHandler<ConvertEnterprisePropertyAccountToBankruptcyPropertyAccountReactModel.Request, BankruptcyPropertyAccountReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertEnterprisePropertyAccountToBankruptcyPropertyAccountReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyPropertyAccountReactModel Populate(BankruptcyPropertyAccountReactModel model, EnterprisePropertyAccount source)
        {
            model.EnterprisePropertyAccountId = source.EnterprisePropertyAccountId;
            model.AccountNumber = source.AccountNumber;
            model.GeoNumber = source.GeoNumber;
            var situsAddress = source.GetSitusAddress();
            model.SitusAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(situsAddress)).Result;
            var jurisdiction = _mediator.GetJurisdiction(source.JurisdictionKey);
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            model.Jurisdiction = new KeyAndDescriptionReactModel(jurisdiction);
            var propertyType = PropertyAccountType.GetFor(source.PropertyType).OrDefault();
            model.PropertyType = new KeyAndDescriptionReactModel(propertyType);

            var taxRecords = source.TaxRecords
                .Where(x => !(x.BaseTax == 0 && x.MaintenanceOperationsTax == 0 && x.InterestSinkingTax == 0) || PaidIndicatorType.GetFor(x.PaidIndicator) != PaidIndicatorType.Yes)
                .ToList();
            model.TaxRecords = taxRecords
                .Select(x => GetBankruptcyTaxRecordReactModel(subjurisdictionCache, x))
                .ToList();

            var yearTotals = new List<BankruptcyTaxRecordReactModel>();
            yearTotals.AddRange(taxRecords.GroupBy(x => x.TaxYear).Select(GetYearSubtotal));

            model.TaxRecords.AddRange(yearTotals);
            model.TaxRecords = model.TaxRecords.OrderBy(x => x.TaxYear).ThenBy(x => x.IsSubTotal).ToList();
            model.PropertyDescription = source.LegalDescription;
            model.ShowMOIS = jurisdiction.BaseTaxType == BaseTaxType.Mois;
            model.IsActive = model.IsTractActive;
            if (model.TaxRecords.Count > 0)
            {
                model.TaxRecords.Add(new BankruptcyTaxRecordReactModel
                {
                    BaseTax = taxRecords.Sum(y => y.BaseTax).ToString(),
                    MaintenanceOperationsTax = taxRecords.Sum(y => y.MaintenanceOperationsTax).ToString(),
                    InterestSinkingTax = taxRecords.Sum(y => y.InterestSinkingTax).ToString(),
                    IsTotal = true,
                });
            }

            return model;
        }

        // keep
        private BankruptcyPropertyAccountReactModel Convert(BankruptcyTract source, User user)
        {
            var model = new BankruptcyPropertyAccountReactModel
            {
                TractId = source.Id.ToString(),
                IsTractActive = !source.Inactive
            };

            return model;
        }

        private static BankruptcyTaxRecordReactModel GetYearSubtotal(IGrouping<int, TaxRecord> x)
        {
            return new BankruptcyTaxRecordReactModel
            {
                BaseTax = x.Sum(y => y.BaseTax).ToString(),
                MaintenanceOperationsTax = x.Sum(y => y.MaintenanceOperationsTax).ToString(),
                InterestSinkingTax = x.Sum(y => y.InterestSinkingTax).ToString(),
                TaxYear = x.Key.ToString(),
                IsSubTotal = true
            };
        }

        private static BankruptcyTaxRecordReactModel GetBankruptcyTaxRecordReactModel(SubjurisdictionCache subjurisdictionCache, TaxRecord x)
        {
            var subjurisdiction = subjurisdictionCache.TryGet(x.SubjurisdictionKey);
            var taxRecord = new BankruptcyTaxRecordReactModel
            {
                BaseTax = x.BaseTax.ToString(),
                InterestSinkingTax = x.InterestSinkingTax.ToString(),
                MaintenanceOperationsTax = x.MaintenanceOperationsTax.ToString(),
                TaxYear = x.TaxYear.ToString(),
                DelinquencyDate = x.DelinquencyDate.ToIso8601String(),
                Subjurisdiction = new KeyAndDescriptionReactModel(subjurisdiction)
            };
            return taxRecord;
        }

        protected override BankruptcyPropertyAccountReactModel Handle(Request request)
        {
            var model = Convert(request.BankruptcyTract, request.User);
            if (!(request.EnterprisePropertyAccount is null))
            {
                return Populate(model, request.EnterprisePropertyAccount);
            }

            return model;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPropertyAccountReactModel>
        {
            public Request([NotNull] BankruptcyTract bankruptcyTract, User user, EnterprisePropertyAccount source = null)
            {
                BankruptcyTract = bankruptcyTract;
                User = user;
                EnterprisePropertyAccount = source;
            }

            [NotNull]
            public BankruptcyTract BankruptcyTract { get; }
            [NotNull]
            public User User { get; }
            [CanBeNull]
            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
        }
    }
}