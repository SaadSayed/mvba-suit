using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class SaveUpdatedSuitCaseTaxesAngular : RequestHandler<SaveUpdatedSuitCaseTaxesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveUpdatedSuitCaseTaxesAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Save(Case @case, IList<string> requestItemIds)
        {
            var combinedTaxNotification = _mediator.Send(new GetCombinedTaxInformationAngular.Request(@case)).Result;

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
            foreach (var existingPropertyAccount in @case.ActiveTracts.SelectMany(tract => TractPropertyAccountFilter.Active.GetFrom(tract)))
            {
                if (!propertyAccountIdToPropertyAccountLookup.TryGetValue(existingPropertyAccount.EnterprisePropertyAccountId ?? new EnterprisePropertyAccountId(existingPropertyAccount.Jurisdiction.Key, existingPropertyAccount.AccountNumber).ToString(), out var _))
                {
                    continue;
                }

                var result = _mediator.SaveToSqlServer(existingPropertyAccount);
                notification.Add(result.ToNotification());
            }

            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var newPlaintiffCount = 0;
            foreach (var id in requestItemIds)
            {
                if (!taxRecordIdToTaxRecordLookup.TryGetValue(id, out var combinedTaxRecord))
                {
                    continue;
                }

                if (combinedTaxRecord.EnterprisePropertyAccountId is null)
                {
                    // not linked, don't try to update taxes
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
                    var toCheck = @case.ActiveTracts.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x)).ToList();
                    var matches = toCheck
                        .Where(propertyAccount => propertyAccount.EnterprisePropertyAccountId == combinedTaxRecord.EnterprisePropertyAccountId ||
                                                  new EnterprisePropertyAccountId(propertyAccount.Jurisdiction.Key, propertyAccount.AccountNumber).ControlNumber == new EnterprisePropertyAccountId(combinedTaxRecord.JurisdictionKey, combinedTaxRecord.AccountNumber).ControlNumber)
                        .OrderByDescending(propertyAccount => propertyAccount.TractTaxRecords.Count)
                        .ToList();
                    if (matches.Any())
                    {
                        var tractPropertyAccount = matches.First();
                        var tractTaxRecord = new TractTaxRecord
                        {
                            BaseTax = combinedTaxRecord.UpdatedBaseTax,
                            DelinquencyDate = combinedTaxRecord.UpdatedDelinquencyDate,
                            Subjurisdiction = subjurisdiction,
                            TaxYear = combinedTaxRecord.TaxYear,
                            MaintenanceOperationsTax = combinedTaxRecord.UpdatedMaintenanceOperationsTax,
                            InterestSinkingTax = combinedTaxRecord.UpdatedInterestSinkingTax,
                            CancelIndicator = CancelIndicatorType.GetFor(combinedTaxRecord.CancelIndicator),
                            PaidIndicator = PaidIndicatorType.GetFor(combinedTaxRecord.PaidIndicator),
                        };
                        tractPropertyAccount.TractTaxRecords.Add(tractTaxRecord);
                        var result = _mediator.SaveToSqlServer(tractTaxRecord);
                        notification.Add(result.ToNotification());
                        result = _mediator.SaveToSqlServer(tractPropertyAccount);
                        notification.Add(result.ToNotification());
                        if (notification.IsValid)
                        {
                            newPlaintiffCount += _mediator.Send(new AddTractParties.Request(tractPropertyAccount.Tract, @case, @case.Parties.ToArray())).Result;
                        }
                    }
                }
                else
                {
                    var tractTaxRecord = _mediator.GetTractTaxRecord(int.Parse(parts[0]));
                    tractTaxRecord.BaseTax = combinedTaxRecord.UpdatedBaseTax;
                    tractTaxRecord.MaintenanceOperationsTax = combinedTaxRecord.UpdatedMaintenanceOperationsTax;
                    tractTaxRecord.InterestSinkingTax = combinedTaxRecord.UpdatedInterestSinkingTax;
                    tractTaxRecord.CancelIndicator = CancelIndicatorType.GetFor(combinedTaxRecord.CancelIndicator);
                    tractTaxRecord.PaidIndicator = PaidIndicatorType.GetFor(combinedTaxRecord.PaidIndicator);
                    tractTaxRecord.DelinquencyDate = combinedTaxRecord.UpdatedDelinquencyDate;

                    var tractPropertyAccount = _mediator.TryGetTractPropertyAccount(tractTaxRecord.TractPropertyAccount.Id);
                    var result = Alert.Empty();
                    if (tractTaxRecord.BaseTax == 0m && tractTaxRecord.MaintenanceOperationsTax == 0m && tractTaxRecord.InterestSinkingTax == 0m)
                    {
                        if (!(tractPropertyAccount is null))
                        {
                            var alert2 = _saveService.Delete<TractTaxRecord>(tractTaxRecord.Id);
                            tractPropertyAccount.TractTaxRecords.Remove(tractTaxRecord);
                            if (!alert2.IsSuccess())
                            {
                                return alert2;
                            }
                            result = _mediator.SaveToSqlServer(tractPropertyAccount);
                        }
                        else
                        {
                            var alert2 = _saveService.Delete<TractTaxRecord>(tractTaxRecord.Id);
                            if (!alert2.IsSuccess())
                            {
                                return alert2;
                            }
                        }
                    }
                    else
                    {
                        result = _mediator.SaveToSqlServer(tractTaxRecord);
                        notification.Add(result.ToNotification());
                    }

                    notification.Add(result.ToNotification());
                }
            }

            var alert = notification.ToAlert("Taxes updated successfully.");
            if (newPlaintiffCount > 0)
            {
                alert = PlaintiffsAddedToLockedCaseWarningMessage.Create(alert.Text, newPlaintiffCount);
            }

            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked
            return Save(@case, request.ItemIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("Tax Record")]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}