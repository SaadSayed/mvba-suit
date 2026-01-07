using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class SaveUpdatedBankruptcyTaxesAngular : RequestHandler<SaveUpdatedBankruptcyTaxesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [DebuggerStepThrough]
        public SaveUpdatedBankruptcyTaxesAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Save(BankruptcyCase bankruptcyCase, IList<string> requestItemIds)
        {
            var combinedTaxNotification = _mediator.Send(new GetCombinedTaxInformationAngular.Request(bankruptcyCase)).Result;

            var taxRecordIdToTaxRecordLookup = combinedTaxNotification
                .SelectMany(x => x.PropertyAccounts)
                .SelectMany(x => x.TaxRecords)
                .GroupBy(x => x.Id)
                .Select(x => x.First())
                .ToDictionary(x => x.Id, x => x);

            var propertyAccountIdToPropertyAccountLookup = combinedTaxNotification
                .SelectMany(x => x.PropertyAccounts)
                .GroupBy(x => x.EnterprisePropertyAccountId ?? new EnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber).ToString())
                .Select(x => x.First())
                .ToDictionary(x => x.EnterprisePropertyAccountId ?? new EnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber).ToString(), x => x);

            var notification = new Notification();
            foreach (var existingPropertyAccount in bankruptcyCase.ActiveTracts.SelectMany(x => x.BankruptcyPropertyAccounts))
            {
                if (!propertyAccountIdToPropertyAccountLookup.TryGetValue(existingPropertyAccount.EnterprisePropertyAccountId ?? new EnterprisePropertyAccountId(existingPropertyAccount.Jurisdiction.Key, existingPropertyAccount.AccountNumber).ToString(), out _))
                {
                    continue;
                }

                var result = _mediator.SaveToSqlServer(existingPropertyAccount);
                notification.Add(result.ToNotification());
            }

            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            foreach (var id in requestItemIds)
            {
                if (!taxRecordIdToTaxRecordLookup.TryGetValue(id, out var combinedTaxRecord))
                {
                    continue;
                }

                combinedTaxRecord.IsChecked = true;
                if (combinedTaxRecord.UpdatedBaseTax == combinedTaxRecord.RawBaseTax &&
                    combinedTaxRecord.UpdatedMaintenanceOperationsTax == combinedTaxRecord.MaintenanceOperationsTax &&
                    combinedTaxRecord.UpdatedInterestSinkingTax == combinedTaxRecord.InterestSinkingTax &&
                    combinedTaxRecord.DelinquencyDate == combinedTaxRecord.UpdatedDelinquencyDate)
                {
                    continue;
                }

                var parts = id.Split('|');

                if (string.IsNullOrEmpty(parts[0]))
                {
                    // new thing only in enterprise
                    var subjurisdiction = subjurisdictionCache.TryGet(combinedTaxRecord.SubjurisdictionKey);
                    // get the tract property account for this case/tract with the given Dataload Account Id
                    var tractPropertyAccount = new BankruptcyPropertyAccount();
                    foreach (var propertyAccount in bankruptcyCase.BankruptcyTracts.SelectMany(tract => tract.BankruptcyPropertyAccounts.Where(propertyAccount => (propertyAccount.EnterprisePropertyAccountId ?? new EnterprisePropertyAccountId(propertyAccount.Jurisdiction.Key, propertyAccount.AccountNumber).ToString()) == combinedTaxRecord.EnterprisePropertyAccountId).OrderByDescending(propertyAccount => propertyAccount.BankruptcyTaxRecords.Count)))
                    {
                        tractPropertyAccount = propertyAccount;
                        break;
                    }

                    Debug.Assert(!(combinedTaxRecord.UpdatedDelinquencyDate is null));
                    Debug.Assert(!(subjurisdiction is null));
                    var bankruptcyTaxRecord = new BankruptcyTaxRecord
                    {
                        BaseTax = combinedTaxRecord.UpdatedBaseTax,
                        DelinquencyDate = combinedTaxRecord.UpdatedDelinquencyDate.Value,
                        Subjurisdiction = subjurisdiction,
                        TaxYear = combinedTaxRecord.TaxYear,
                        MaintenanceOperationsTax = combinedTaxRecord.UpdatedMaintenanceOperationsTax,
                        InterestSinkingTax = combinedTaxRecord.UpdatedInterestSinkingTax,
                        CancelIndicator = CancelIndicatorType.GetFor(combinedTaxRecord.CancelIndicator),
                        PaidIndicator = PaidIndicatorType.GetFor(combinedTaxRecord.PaidIndicator),
                    };
                    tractPropertyAccount.BankruptcyTaxRecords.Add(bankruptcyTaxRecord);
                    var result = _mediator.SaveToSqlServer(bankruptcyTaxRecord);
                    notification.Add(result.ToNotification());
                    result = _mediator.SaveToSqlServer(tractPropertyAccount);
                    notification.Add(result.ToNotification());
                }
                else
                {
                    var (bankruptcyTaxRecord, bankruptcyTaxRecordAlert) = _mediator.TryGetBankruptcyTaxRecordOrAlert(parts[0]); // not checked
                    if (bankruptcyTaxRecord is null)
                    {
                        return bankruptcyTaxRecordAlert;
                    }
                    bankruptcyTaxRecord.BaseTax = combinedTaxRecord.UpdatedBaseTax;
                    bankruptcyTaxRecord.MaintenanceOperationsTax = combinedTaxRecord.UpdatedMaintenanceOperationsTax;
                    bankruptcyTaxRecord.InterestSinkingTax = combinedTaxRecord.UpdatedInterestSinkingTax;
                    bankruptcyTaxRecord.CancelIndicator = CancelIndicatorType.GetFor(combinedTaxRecord.CancelIndicator);
                    bankruptcyTaxRecord.PaidIndicator = PaidIndicatorType.GetFor(combinedTaxRecord.PaidIndicator);
                    if (combinedTaxRecord.UpdatedDelinquencyDate.HasValue)
                    {
                        bankruptcyTaxRecord.DelinquencyDate = combinedTaxRecord.UpdatedDelinquencyDate.Value;
                    }

                    var bankruptcyPropertyAccount = bankruptcyTaxRecord.BankruptcyPropertyAccount;
                    var result = Alert.Empty();
                    if (bankruptcyTaxRecord.BaseTax == 0m && bankruptcyTaxRecord.MaintenanceOperationsTax == 0m && bankruptcyTaxRecord.InterestSinkingTax == 0m)
                    {
                        if (!(bankruptcyPropertyAccount is null))
                        {
                            var alert = _saveService.Delete<BankruptcyTaxRecord>(bankruptcyTaxRecord.Id);
                            bankruptcyPropertyAccount.BankruptcyTaxRecords.Remove(bankruptcyTaxRecord);
                            if (!alert.IsSuccess())
                            {
                                return alert;
                            }
                            result = _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
                        }
                        else
                        {
                            var alert = _saveService.Delete<BankruptcyTaxRecord>(bankruptcyTaxRecord.Id);
                            if (!alert.IsSuccess())
                            {
                                return alert;
                            }
                        }
                    }
                    else
                    {
                        result = _mediator.SaveToSqlServer(bankruptcyTaxRecord);
                        notification.Add(result.ToNotification());
                    }

                    notification.Add(result.ToNotification());
                }
            }

            return notification.BuildAlert<BankruptcyCase>(Operation.Save);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked
            return Save(bankruptcyCase, request.ItemIds);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; set; } = "";
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}