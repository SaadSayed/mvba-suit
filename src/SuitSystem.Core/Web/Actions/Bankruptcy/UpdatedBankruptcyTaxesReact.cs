using System;
using System.Collections.Generic;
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
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class UpdatedBankruptcyTaxesReact : RequestHandler<UpdatedBankruptcyTaxesReact.Request, ReactResponseModel<CaseTaxDisplayReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdatedBankruptcyTaxesReact(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Save(BankruptcyCase bankruptcyCase, IList<string> requestItemIds)
        {
            var combinedTaxNotification = _mediator.Send(new GetCombinedTaxInformationReact.Request(bankruptcyCase)).Result;

            var taxRecordIdToTaxRecordLookup = combinedTaxNotification
                .SelectMany(x => x.PropertyAccounts)
                .SelectMany(x => x.TaxRecords)
                .GroupBy(x => x.Id)
                .Select(x => x.First())
                .ToDictionary(x => x.Id, x => x);

            var propertyAccountIdToPropertyAccountLookup = combinedTaxNotification
                .SelectMany(x => x.PropertyAccounts)
                .GroupBy(x => !string.IsNullOrEmpty(x.EnterprisePropertyAccountId) ? x.EnterprisePropertyAccountId : new EnterprisePropertyAccountId(x.Jurisdiction.Key, x.AccountNumber).ToString())
                .Select(x => x.First())
                .ToDictionary(x => !string.IsNullOrEmpty(x.EnterprisePropertyAccountId) ? x.EnterprisePropertyAccountId : new EnterprisePropertyAccountId(x.Jurisdiction.Key, x.AccountNumber).ToString(), x => x);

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
                    var subjurisdiction = subjurisdictionCache.Get(combinedTaxRecord.Subjurisdiction.Key);
                    // get the tract property account for this case/tract with the given Dataload Account Id
                    var tractPropertyAccount = new BankruptcyPropertyAccount();
                    foreach (var propertyAccount in bankruptcyCase.BankruptcyTracts.SelectMany(tract => tract.BankruptcyPropertyAccounts.Where(propertyAccount => (propertyAccount.EnterprisePropertyAccountId ?? new EnterprisePropertyAccountId(propertyAccount.Jurisdiction.Key, propertyAccount.AccountNumber).ToString()) == combinedTaxRecord.EnterprisePropertyAccountId).OrderByDescending(propertyAccount => propertyAccount.BankruptcyTaxRecords.Count)))
                    {
                        tractPropertyAccount = propertyAccount;
                        break;
                    }

                    var bankruptcyTaxRecord = new BankruptcyTaxRecord
                    {
                        BaseTax = combinedTaxRecord.UpdatedBaseTax.GetDecimal(),
                        DelinquencyDate = combinedTaxRecord.UpdatedDelinquencyDate.GetDate(),
                        Subjurisdiction = subjurisdiction,
                        TaxYear = combinedTaxRecord.TaxYear.GetYear(),
                        MaintenanceOperationsTax = combinedTaxRecord.UpdatedMaintenanceOperationsTax.GetDecimal(),
                        InterestSinkingTax = combinedTaxRecord.UpdatedInterestSinkingTax.GetDecimal(),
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

                    bankruptcyTaxRecord.BaseTax = combinedTaxRecord.UpdatedBaseTax.GetDecimal();
                    bankruptcyTaxRecord.MaintenanceOperationsTax = combinedTaxRecord.UpdatedMaintenanceOperationsTax.GetDecimal();
                    bankruptcyTaxRecord.InterestSinkingTax = combinedTaxRecord.UpdatedInterestSinkingTax.GetDecimal();
                    bankruptcyTaxRecord.CancelIndicator = CancelIndicatorType.GetFor(combinedTaxRecord.CancelIndicator);
                    bankruptcyTaxRecord.PaidIndicator = PaidIndicatorType.GetFor(combinedTaxRecord.PaidIndicator);
                    if (!string.IsNullOrEmpty(combinedTaxRecord.UpdatedDelinquencyDate))
                    {
                        bankruptcyTaxRecord.DelinquencyDate = combinedTaxRecord.UpdatedDelinquencyDate.GetDate();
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

        private ReactResponseModel<CaseTaxDisplayReactModel> Update(BankruptcyCase bankruptcyCase, IList<string> requestItemIds)
        {
            var saveResult = Save(bankruptcyCase, requestItemIds);
            if (!saveResult.IsSuccess())
            {
                return new ReactResponseModel<CaseTaxDisplayReactModel>(null, saveResult);
            }

            return _mediator.Send(new ShowChangedBankruptcyTaxesReact.Request(bankruptcyCase.Id.ToString())).Result;
        }

        protected override ReactResponseModel<CaseTaxDisplayReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CaseTaxDisplayReactModel>(null, alert);
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked
            return Update(bankruptcyCase, request.ItemIds);
        }

        [System.Diagnostics.DebuggerStepThrough, ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<CaseTaxDisplayReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; set; } = "";
            // ReSharper disable once CollectionNeverUpdated.Global
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}