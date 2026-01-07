using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateTaxesInEnterprisePropertyAccount : RequestHandler<UpdateTaxesInEnterprisePropertyAccount.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateTaxesInEnterprisePropertyAccount(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        private Alert UpdateTaxes(List<PropertyAccountTaxRecordCreateUpdateModel> taxRecordModels, EnterprisePropertyAccount propertyAccount)
        {
            var currentDateTime = _mediator.CurrentDateTime();
            var currentUser = _mediator.CurrentUser();

            var taxRecordsUpdated = false;

            var jurisdiction = _mediator.GetJurisdiction(propertyAccount.JurisdictionKey);
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            foreach (var taxRecordModel in taxRecordModels.Where(x => x.IsNotTotal))
            {
                var taxYear = taxRecordModel.TaxYear.GetYear();
                var taxRecord = propertyAccount.TaxRecords.FirstOrDefault(x => x.SubjurisdictionKey == taxRecordModel.SubjurisdictionKey && x.TaxYear == taxYear);
                if (taxRecord is null)
                {
                    continue;
                }

                var taxRecordBaseTax = taxRecordModel.BaseTax.ToDecimal();
                if (taxRecordBaseTax <= 0) // 0 means delete, negative is invalid
                {
                    continue;
                }

                var delinquencyDate = taxRecordModel.DelinquencyDate.TryGetDate();
                if (taxRecord.BaseTax == taxRecordBaseTax
                    && taxRecord.PaidIndicator == taxRecordModel.SplitPayType
                    && taxRecord.CancelIndicator == taxRecordModel.UncollectibleType
                    && taxRecord.RollbackIndicator == taxRecordModel.RollbackIndicator
                    && taxRecord.DelinquencyDate == delinquencyDate)
                {
                    continue; // unchanged
                }

                var subjurisdiction = subjurisdictionCache.Get(taxRecord.SubjurisdictionKey);
                var propertyAccountHistory = new PropertyAccountHistory
                {
                    CreateDate = currentDateTime,
                    EventDate = currentDateTime,
                    TypeCode = PropertyAccountHistoryType.GeneralHistory.Description,
                    User = currentUser.LoginName,
                    Description = "Changed " + taxRecord.TaxYear + " " + subjurisdiction.ContractLongName + " " + taxRecord.TaxYear + " tax record "
                };
                var changedItemDescriptions = new List<string>();
                if (taxRecord.BaseTax != taxRecordBaseTax)
                {
                    changedItemDescriptions.Add("base tax from " + taxRecord.BaseTax + " to " + taxRecordBaseTax);
                    taxRecord.BaseTax = taxRecordBaseTax;
                }

                if (taxRecord.PaidIndicator != taxRecordModel.SplitPayType)
                {
                    var newPaidIndicatorType = PaidIndicatorType.GetFor(taxRecordModel.SplitPayType);
                    changedItemDescriptions.Add("paid indicator from " + PaidIndicatorType.GetFor(taxRecord.PaidIndicator).Description + " to " + newPaidIndicatorType.Description);
                    taxRecord.PaidIndicator = newPaidIndicatorType.Key;
                }

                if (taxRecord.CancelIndicator != taxRecordModel.UncollectibleType)
                {
                    var newCancelIndicatorType = CancelIndicatorType.GetFor(taxRecordModel.UncollectibleType);
                    changedItemDescriptions.Add("cancel indicator from " + CancelIndicatorType.GetFor(taxRecord.CancelIndicator).Description + " to " + newCancelIndicatorType.Description);
                    taxRecord.CancelIndicator = newCancelIndicatorType.Key;
                }

                if (taxRecord.RollbackIndicator != taxRecordModel.RollbackIndicator)
                {
                    var newRollbackIndicatorType = RollbackIndicatorType.GetFor(taxRecordModel.RollbackIndicator);
                    changedItemDescriptions.Add("rollback indicator from " + RollbackIndicatorType.GetFor(taxRecord.RollbackIndicator).Description + " to " + newRollbackIndicatorType.Description);
                    taxRecord.RollbackIndicator = newRollbackIndicatorType.Key;
                }

                // ReSharper disable once PossibleInvalidOperationException
                if (taxRecord.DelinquencyDate.HasValue != !string.IsNullOrEmpty(taxRecordModel.DelinquencyDate) ||
                    (taxRecord.DelinquencyDate.HasValue && !string.IsNullOrEmpty(taxRecordModel.DelinquencyDate)
                                                        && taxRecord.DelinquencyDate.Value.Date != delinquencyDate))
                {
                    changedItemDescriptions.Add("delinquency date from " + taxRecord.DelinquencyDate.DisplayAs_9_23_1976() + " to " + taxRecordModel.DelinquencyDate);
                    taxRecord.DelinquencyDate = taxRecordModel.DelinquencyDate.ToDateTime();
                }

                if (changedItemDescriptions.Count == 0)
                {
                    continue; // no apparent change
                }

                taxRecordsUpdated = true;

                propertyAccountHistory.Description += changedItemDescriptions.CombineAsEnglishSentence() + ".";
                propertyAccount.History.Add(propertyAccountHistory);
            }

            if (taxRecordsUpdated)
            {
                _ravenDbSaveService.Save(propertyAccount);
            }

            return Alert.Success("Tax records updated");
        }

        protected override Alert Handle(Request request)
        {
            return UpdateTaxes(request.Items, request.PropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(List<PropertyAccountTaxRecordCreateUpdateModel> items, EnterprisePropertyAccount propertyAccount)
            {
                Items = items;
                PropertyAccount = propertyAccount;
            }

            public List<PropertyAccountTaxRecordCreateUpdateModel> Items { get; }
            public EnterprisePropertyAccount PropertyAccount { get; }
        }
    }
}