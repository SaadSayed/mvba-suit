using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class AddTaxesToEnterprisePropertyAccount : RequestHandler<AddTaxesToEnterprisePropertyAccount.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public AddTaxesToEnterprisePropertyAccount(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        private Alert AddTaxes(List<PropertyAccountTaxRecordCreateUpdateModel> newItems, EnterprisePropertyAccount enterprisePropertyAccount)
        {
            var taxRecords = new List<TaxRecord>();
            foreach (var taxRecordModel in newItems.Where(x => x.IsNotTotal))
            {
                var baseTax = taxRecordModel.BaseTax.ToDecimal();
                if (baseTax <= 0) // 0 means delete, negative is invalid
                {
                    continue;
                }

                var taxYear = taxRecordModel.TaxYear.GetYear();
                var taxRecord = enterprisePropertyAccount.TaxRecords.FirstOrDefault(x => x.SubjurisdictionKey == taxRecordModel.SubjurisdictionKey && x.TaxYear == taxYear);
                if (!(taxRecord is null))
                {
                    continue;
                }

                taxRecord = new TaxRecord
                {
                    BaseTax = baseTax,
                    TaxYear = taxYear,
                    SubjurisdictionKey = taxRecordModel.SubjurisdictionKey,
                    PaidIndicator = PaidIndicatorType.GetFor(taxRecordModel.SplitPayType).Key,
                    CancelIndicator = CancelIndicatorType.GetFor(taxRecordModel.UncollectibleType).Key,
                    RollbackIndicator = RollbackIndicatorType.GetFor(taxRecordModel.RollbackIndicator).Key,
                    DelinquencyDate = taxRecordModel.DelinquencyDate.TryGetDate()
                };
                taxRecords.Add(taxRecord);
            }

            if (taxRecords.Any())
            {
                var currentDateTime = _mediator.CurrentDateTime();
                var currentUser = _mediator.CurrentUser();

                var jurisdiction = _mediator.GetJurisdiction(enterprisePropertyAccount.JurisdictionKey);
                var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
                subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

                foreach (var taxRecord in taxRecords)
                {
                    var subjurisdiction = subjurisdictionCache.Get(taxRecord.SubjurisdictionKey);
                    enterprisePropertyAccount.History.Add(new PropertyAccountHistory
                    {
                        CreateDate = currentDateTime,
                        EventDate = currentDateTime,
                        TypeCode = PropertyAccountHistoryType.GeneralHistory.Description,
                        User = currentUser.LoginName,
                        Description = "Added " + taxRecord.TaxYear + " " + subjurisdiction.ContractLongName + " tax record."
                    });
                    if (jurisdiction.BaseTaxType == BaseTaxType.Mois)
                    {
                        taxRecord.MaintenanceOperationsTax = taxRecord.BaseTax;
                    }

                    enterprisePropertyAccount.TaxRecords.Add(taxRecord);
                }

                _ravenDbSaveService.Save(enterprisePropertyAccount);
            }

            return Alert.Success("Tax records saved");
        }

        protected override Alert Handle(Request request)
        {
            var enterprisePropertyAccount = request.PropertyAccount;
            return AddTaxes(request.NewItems, enterprisePropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(List<PropertyAccountTaxRecordCreateUpdateModel> newItems, EnterprisePropertyAccount propertyAccount)
            {
                NewItems = newItems;
                PropertyAccount = propertyAccount;
            }

            public EnterprisePropertyAccount PropertyAccount { get; }
            public List<PropertyAccountTaxRecordCreateUpdateModel> NewItems { get; }
        }
    }
}